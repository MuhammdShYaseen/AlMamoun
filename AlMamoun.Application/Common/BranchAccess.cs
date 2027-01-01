using AlMamoun.Application.Security;
using AlMamoun.Domain.Branches;
using AlMamoun.Domain.Settings;

namespace AlMamoun.Application.Common;

/// <summary>فرع المستند، والبطاقات المسموحة فيه.</summary>
public sealed class BranchAccess(IRepository<Branch> branches, IRepository<Option> options, UserAccess access)
{
    /// <summary>فرع المستند: المطلوب، ثم البديل، ثم الفرع الافتراضي. المستخدم يكتب في فروعه وحدها. ويعيد Guid.Empty إذا كان في الملف أقل من فرعين.</summary>
    /// <param name="fallback">فرع المستند الحالي، أو الفرع الافتراضي للنمط.</param>
    internal async Task<Guid> ResolveAsync(Guid? requested, Guid fallback, CancellationToken ct)
    {
        var id = requested ?? fallback;
        var reach = (await access.LoadAsync(ct)).Branches;
        if (id == Guid.Empty)
            return reach is null
                ? Branch.DefaultOf(await LoadAsync(ct))?.Id ?? Guid.Empty
                : reach.Default?.Id ?? throw CardAccess.Denied(PermissionSubject.Branch, PermissionOperation.Modify);
        await EnsureUsableAsync(id, ct);
        reach?.EnsureCanWrite(id);
        return id;
    }

    /// <summary>الفرع موجود وليس رئيسياً. ما لم يُرسل وما أُرسل فارغاً يُتجاوز.</summary>
    internal async Task EnsureUsableAsync(Guid? id, CancellationToken ct)
    {
        if (id is null || id == Guid.Empty)
            return;
        var all = await LoadAsync(ct);
        (all.Find(b => b.Id == id) ?? throw RepositoryExtensions.NotFound<Branch>()).EnsureNotMain(all);
    }

    /// <summary>المستند لا يقبل إلا البطاقات التي تظهر في فرعه، إذا كانت الفروع مفعّلة. المصدر: prcCheckDB_ce_br_ac.</summary>
    internal async Task EnsureCardsAllowedAsync(Guid branchId, IEnumerable<IBranchCard> cards, CancellationToken ct)
    {
        if (branchId == Guid.Empty || !await options.IsOnAsync(OptionNames.BranchesAreEnabled, ct))
            return;
        if (await branches.GetByIdAsync(branchId, ct) is { } branch && cards.FirstOrDefault(c => !branch.Includes(c)) is { } card)
            throw new DomainException("BranchCard", Messages.BranchCardNotAllowed, card, branch);
    }

    /// <summary>البطاقات التي تظهر في الفرع. كلها إذا لم تكن الفروع مفعّلة.</summary>
    internal async Task<List<T>> WhereAllowedAsync<T>(Guid branchId, List<T> cards, CancellationToken ct) where T : IBranchCard =>
        branchId == Guid.Empty || !await options.IsOnAsync(OptionNames.BranchesAreEnabled, ct) || await branches.GetByIdAsync(branchId, ct) is not { } branch
            ? cards
            : cards.FindAll(c => branch.Includes(c));

    private Task<List<Branch>> LoadAsync(CancellationToken ct) => branches.Query().AsNoTracking().ToListAsync(ct);
}
