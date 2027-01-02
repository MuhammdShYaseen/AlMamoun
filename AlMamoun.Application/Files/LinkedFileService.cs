using AlMamoun.Contracts.DTOs.Files;
using AlMamoun.Domain.Branches;
using AlMamoun.Domain.Settings;

namespace AlMamoun.Application.Files;

/// <summary>
/// الملفات المرتبطة. المصدر: prcDatabase_Collection و prcGetMultiFiles و prcWithDrawCardToMainFileS و prcBranch_createDatabase.
/// رقم القاعدة على السيرفر يتغير إذا استُعيدت، فالملف يُعرف باسم قاعدته، ورقمه المحفوظ مفتاح فقط.
/// </summary>
public sealed class LinkedFileService(
    IRepository<LinkedFile> files,
    IRepository<DatabaseGroupItem> groupItems,
    IRepository<Branch> branches,
    IFileDatabases databases,
    IUnitOfWork unitOfWork) : ILinkedFileService, ILinkedFileReader
{
    public async Task<IReadOnlyList<FileDatabaseResponse>> GetDatabasesAsync(CancellationToken ct = default)
    {
        var linked = (await files.Query().Select(f => f.DbName).ToListAsync(ct)).ToHashSet(StringComparer.OrdinalIgnoreCase);
        return [.. (await databases.GetListAsync(ct)).Select(d => new FileDatabaseResponse(d.Name, d.Title, d.Version, OptionReader.ToDate(d.PeriodStart),
            OptionReader.ToDate(d.PeriodEnd), d.State, IsCurrent(d.Name), linked.Contains(d.Name), d.MergedFrom.Length > 0))];
    }

    public async Task<IReadOnlyList<LinkedFileResponse>> GetListAsync(CancellationToken ct = default)
    {
        var found = (await databases.GetListAsync(ct)).ToDictionary(d => d.Name, StringComparer.OrdinalIgnoreCase);
        return [.. (await files.Query().AsNoTracking().OrderBy(f => f.Number).ToListAsync(ct)).Select(f => ToResponse(f, found.GetValueOrDefault(f.DbName)))];
    }

    public Task<LinkedFileResponse> LinkAsync(LinkedFileRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var name = request.DatabaseName ?? "";
            var database = await databases.FindAsync(name, ct)
                ?? throw new DomainException("DatabaseNotFound", Messages.FileDatabaseNotFound, name);
            if (database.State == LinkedFileState.Incompatible)
                throw new DomainException("DatabaseIncompatible", Messages.FileDatabaseIncompatible, database.Name);
            if (database.MergedFrom.Length > 0)
                throw new DomainException("DatabaseIsMerged", Messages.FileDatabaseIsMerged, database.Name);
            var all = await files.Query().ToListAsync(ct);
            if (all.Exists(f => Same(f.DbName, database.Name)))
                throw new DomainException("DatabaseLinked", Messages.FileDatabaseLinked, database.Name);

            var file = new LinkedFile();
            // رقم قاعدة أخرى قبل استعادتها قد يصير رقم هذه، والرقم مفتاح لا يتكرر
            var id = all.Exists(f => f.DatabaseId == database.Id) ? all.Max(f => f.DatabaseId) + 1 : database.Id;
            file.Update(request.Number ?? all.Select(f => f.Number).DefaultIfEmpty().Max() + 1, id, database.Name, OptionReader.ToDate(database.PeriodStart),
                OptionReader.ToDate(database.PeriodEnd), request.Name ?? (database.Title.Length > 0 ? database.Title : database.Name), request.LatinName);
            await files.AddAsync(file, ct);
            return ToResponse(file, database);
        }, ct);

    public Task UpdateAsync(int id, LinkedFileRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            (await GetAsync(id, ct)).Update(number: request.Number, fileName: request.Name, fileLatinName: request.LatinName);
            return true;
        }, ct);

    public Task UnlinkAsync(int id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var file = await GetAsync(id, ct);
            if (await groupItems.Query().AnyAsync(i => i.DatabaseId == id, ct))
                throw new DomainException("InUse", Messages.LinkedFileInGroup, file.FileName);
            files.Remove(file);
            return true;
        }, ct);

    public async Task<IReadOnlyList<LinkedCardResponse>> GetMissingCardsAsync(int id, LinkedCardKind kind, CancellationToken ct = default) =>
        await databases.GetMissingCardsAsync(await SourceAsync(id, ct), kind, ct);

    public async Task<TransferCardsResult> TransferCardsAsync(int id, TransferCardsRequest request, CancellationToken ct = default) =>
        await databases.TransferCardsAsync(await SourceAsync(id, ct), request, ct);

    public async Task<IReadOnlyList<LinkedTypeResponse>> GetTypesAsync(int id, CancellationToken ct = default) =>
        await databases.GetTypesAsync(await SourceAsync(id, ct), ct);

    public async Task OpenAsync(string databaseName, CancellationToken ct = default)
    {
        if (IsCurrent(databaseName))
            return;
        var database = await databases.FindAsync(databaseName, ct);
        var allowed = database is not null && (IsCurrent(database.MergedFrom)
            || (await files.Query().Select(f => f.DbName).ToListAsync(ct)).Exists(f => Same(f, databaseName)));
        if (!allowed)
            throw new DomainException("NotFound", Messages.FileDatabaseNotLinked, databaseName);
        if (database!.State != LinkedFileState.Ready)
            throw new DomainException("DatabaseNotReady", Messages.FileDatabaseNotReady, database.Name);
        databases.Switch(database.Name);
    }

    public async Task<BranchFileResult> CreateBranchFileAsync(BranchFileRequest request, CancellationToken ct = default)
    {
        DatabaseNames.EnsureValid(request.DatabaseName);
        var branch = await branches.GetRequiredAsync(request.BranchId, ct);
        var all = await branches.Query().AsNoTracking().ToListAsync(ct);
        // الفروع لا تعمل قبل الفرع الثاني، والفرع الرئيسي لا مستندات له
        if (Branch.DefaultOf(all) is not { } main)
            throw new DomainException("SingleBranch", Messages.BranchFileNeedsBranches);
        branch.EnsureNotMain(all);
        return await databases.CreateForBranchAsync(request.DatabaseName, branch.Id, branch.Mask, main.Id == branch.Id, ct);
    }

    private async Task<LinkedFile> GetAsync(int id, CancellationToken ct) =>
        await files.Query().FirstOrDefaultAsync(f => f.DatabaseId == id, ct) ?? throw RepositoryExtensions.NotFound<LinkedFile>();

    /// <summary>قاعدة ملف مرتبط، بعد التأكد من أنها ما زالت صالحة للقراءة.</summary>
    private async Task<string> SourceAsync(int id, CancellationToken ct)
    {
        var file = await GetAsync(id, ct);
        var database = await databases.FindAsync(file.DbName, ct)
            ?? throw new DomainException("DatabaseNotFound", Messages.FileDatabaseNotFound, file.DbName);
        return database.State != LinkedFileState.Incompatible ? database.Name
            : throw new DomainException("DatabaseIncompatible", Messages.FileDatabaseIncompatible, database.Name);
    }

    private LinkedFileResponse ToResponse(LinkedFile f, FileDatabase? database) => new(
        f.DatabaseId, f.Number, f.DbName, f.FileName, f.FileLatinName, OptionReader.ToDate(database?.PeriodStart) ?? DateOf(f.StartDate),
        OptionReader.ToDate(database?.PeriodEnd) ?? DateOf(f.EndDate), database?.State ?? LinkedFileState.Missing, IsCurrent(f.DbName));

    private static DateTime? DateOf(DateTime date) => date == Entity.NoDate ? null : date;

    private bool IsCurrent(string name) => Same(name, databases.Current);

    internal static bool Same(string a, string b) => a.Equals(b, StringComparison.OrdinalIgnoreCase);
}
