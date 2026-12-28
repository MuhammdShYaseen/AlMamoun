using AlMamoun.Contracts.DTOs.Files;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Settings;

namespace AlMamoun.Application.Files;

/// <summary>
/// مجموعات الملفات ودمجها. المصدر: prcDBCPrepMultiFilesProcs و prcDBCFinalizeMultiFiles و prcMultiFiles.
/// الأصل يشغّل كل تقرير على كل ملف ثم يجمع، أو يبني views فوق الملفات. وهنا قاعدة واحدة، فتعمل عليها كل التقارير دون أن يعرف أي منها بالدمج.
/// </summary>
public sealed class FileGroupService(
    IRepository<DatabaseGroup> groups,
    IRepository<DatabaseGroupItem> items,
    IRepository<DatabaseGroupExcludedEntry> excluded,
    IRepository<LinkedFile> files,
    IRepository<ContraTypeCard> contraCards,
    IRepository<ContraTypeItem> contraItems,
    IFileDatabases databases,
    IUnitOfWork unitOfWork) : IFileGroupService
{
    public async Task<IReadOnlyList<FileGroupResponse>> GetAllAsync(CancellationToken ct = default)
    {
        var all = await groups.Query().AsNoTracking().OrderBy(g => g.Name).ToListAsync(ct);
        var files = (await LoadItemsAsync(all.ConvertAll(g => g.Id), ct)).ToLookup(i => i.GroupId, i => i.Item);
        return all.ConvertAll(g => new FileGroupResponse(g.Id, g.Name, g.LatinName, g.Description, g.LatinDescription, [.. files[g.Id]]));
    }

    public async Task<FileGroupResponse> GetAsync(Guid id, CancellationToken ct = default)
    {
        var g = await groups.GetRequiredAsync(id, ct);
        return new FileGroupResponse(g.Id, g.Name, g.LatinName, g.Description, g.LatinDescription, (await LoadItemsAsync([id], ct)).ConvertAll(i => i.Item));
    }

    private async Task<List<(Guid GroupId, FileGroupItemDto Item)>> LoadItemsAsync(List<Guid> groupIds, CancellationToken ct)
    {
        var rows = await items.Query().AsNoTracking().Where(i => groupIds.Contains(i.DatabaseGroupId)).OrderBy(i => i.Order).ToListAsync(ct);
        var ids = rows.ConvertAll(r => r.Id);
        var entries = (await excluded.Query().AsNoTracking().Where(e => ids.Contains(e.ParentId)).ToListAsync(ct)).ToLookup(e => e.ParentId, e => e.JournalEntryId);
        return rows.ConvertAll(r => (r.DatabaseGroupId, new FileGroupItemDto
            { LinkedFileId = r.DatabaseId, ExcludeFirstPeriodBills = r.ExcludeFirstPeriodBills, ExcludedEntryIds = [.. entries[r.Id]] }));
    }

    public Task<Guid> CreateAsync(FileGroupRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var group = new DatabaseGroup(request.Name ?? "");
            await groups.AddAsync(group, ct);
            await ApplyAsync(group, request, ct);
            return group.Id;
        }, ct);

    public Task UpdateAsync(Guid id, FileGroupRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await ApplyAsync(await groups.GetRequiredAsync(id, ct), request, ct);
            return true;
        }, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var group = await groups.GetRequiredAsync(id, ct);
            await ClearItemsAsync(id, ct);
            groups.Remove(group);
            return true;
        }, ct);

    private async Task ApplyAsync(DatabaseGroup group, FileGroupRequest r, CancellationToken ct)
    {
        group.Update(r.Name, r.LatinName, r.Description, r.LatinDescription);
        if (r.Files is null)
            return;
        var ids = r.Files.Select(f => f.LinkedFileId).Distinct().ToList();
        if (ids.Count < r.Files.Count)
            throw new DomainException("Duplicate", Messages.FileGroupDuplicate);
        if (await files.Query().CountAsync(f => ids.Contains(f.DatabaseId), ct) < ids.Count)
            throw RepositoryExtensions.NotFound<LinkedFile>();

        await ClearItemsAsync(group.Id, ct);
        foreach (var (file, index) in r.Files.Select((f, i) => (f, i)))
        {
            var item = new DatabaseGroupItem(group.Id, file.LinkedFileId);
            var entries = file.ExcludedEntryIds.Where(e => e != Guid.Empty).Distinct().ToList();
            item.Update(index + 1, entries.Count > 0, file.ExcludeFirstPeriodBills);
            await items.AddAsync(item, ct);
            foreach (var entryId in entries)
            {
                var row = new DatabaseGroupExcludedEntry(item.Id);
                row.Update(entryId);
                await excluded.AddAsync(row, ct);
            }
        }
    }

    private async Task ClearItemsAsync(Guid groupId, CancellationToken ct)
    {
        var old = await items.Query().Where(i => i.DatabaseGroupId == groupId).ToListAsync(ct);
        var ids = old.ConvertAll(i => i.Id);
        excluded.RemoveRange(await excluded.Query().Where(e => ids.Contains(e.ParentId)).ToListAsync(ct));
        items.RemoveRange(old);
    }

    // ── الدمج ────────────────────────────────────────────────────────────────

    public async Task<MergeFilesResult> MergeAsync(Guid id, MergeFilesRequest request, CancellationToken ct = default)
    {
        DatabaseNames.EnsureValid(request.DatabaseName);
        var plan = await PlanAsync((await GetAsync(id, ct)).Files, request, ct);
        var report = await databases.MergeAsync(plan, ct);

        var warnings = report.WithoutOpenings.Select(f => new DomainWarning("OpeningsUnknown", id, Messages.MergeOpeningsUnknown, f)).ToList();
        if (report.LostSettlements > 0)
            warnings.Add(new DomainWarning("SettlementsLost", id, Messages.MergeSettlementsLost, report.LostSettlements));
        return new MergeFilesResult(plan.Target, plan.Start, plan.End, report.Files, report.Excluded, warnings);
    }

    private async Task<MergePlan> PlanAsync(IReadOnlyList<FileGroupItemDto> chosen, MergeFilesRequest request, CancellationToken ct)
    {
        var ids = chosen.Select(c => c.LinkedFileId).ToList();
        var names = await files.Query().Where(f => ids.Contains(f.DatabaseId)).ToDictionaryAsync(f => f.DatabaseId, f => f.DbName, ct);
        var options = chosen.ToDictionary(c => names[c.LinkedFileId], StringComparer.OrdinalIgnoreCase);
        options.TryAdd(databases.Current, new FileGroupItemDto { LinkedFileId = 0 });
        if (options.Count < 2)
            throw new DomainException("MergeFiles", Messages.MergeNeedsFiles);

        var found = (await databases.GetListAsync(ct)).ToDictionary(d => d.Name, StringComparer.OrdinalIgnoreCase);
        if (found.TryGetValue(request.DatabaseName, out var old) && !(request.Replace && LinkedFileService.Same(old.MergedFrom, databases.Current)))
            throw new DomainException("DatabaseExists", Messages.DatabaseExists, old.Name);

        var periods = new List<FilePeriod>();
        foreach (var name in options.Keys)
        {
            if (!found.TryGetValue(name, out var database))
                throw new DomainException("DatabaseNotFound", Messages.FileDatabaseNotFound, name);
            if (database.State == LinkedFileState.Incompatible)
                throw new DomainException("DatabaseIncompatible", Messages.FileDatabaseIncompatible, name);
            if (OptionReader.ToDate(database.PeriodStart) is not { } start || OptionReader.ToDate(database.PeriodEnd) is not { } end)
                throw new DomainException("FilePeriod", Messages.FilePeriodMissing, name);
            periods.Add(new FilePeriod(database.Name, start, end));
        }

        var continuations = MergedPeriods.ContinuationsOf(periods);
        var sources = periods.OrderByDescending(p => p.Start).Select(p => new MergeSource(p.Name, continuations.Contains(p.Name),
            found[p.Name].State == LinkedFileState.Ready, options[p.Name].ExcludeFirstPeriodBills, [.. options[p.Name].ExcludedEntryIds])).ToList();
        var current = sources.Find(s => LinkedFileService.Same(s.Name, databases.Current))!;
        return new MergePlan(request.DatabaseName, request.Replace, periods.Min(p => p.Start), periods.Max(p => p.End), current,
            [.. sources.Where(s => s != current)], await TypesAsync(request.ContraTypeCardId, ct));
    }

    private async Task<Dictionary<Guid, Guid>> TypesAsync(Guid? cardId, CancellationToken ct)
    {
        if (cardId is not { } id || id == Guid.Empty)
            return [];
        await contraCards.GetRequiredAsync(id, ct);
        return await contraItems.Query().Where(i => i.ParentId == id).ToDictionaryAsync(i => i.TypeId, i => i.ContraTypeId, ct);
    }
}
