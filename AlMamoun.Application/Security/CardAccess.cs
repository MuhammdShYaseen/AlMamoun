using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Accounting.CostCenters;
using AlMamoun.Domain.Customers;
using AlMamoun.Domain.Inventory.Materials;
using AlMamoun.Domain.Inventory.Stores;
using AlMamoun.Domain.Security;
using static AlMamoun.Kernel.Enums.PermissionOperation;

namespace AlMamoun.Application.Security;

/// <summary>
/// صلاحيات المستخدم الحالي على البطاقات: يصل إلى البطاقة إذا كانت سريتها لا تزيد على درجته في العملية.
/// مراكز الكلفة والمستودعات والمجموعات تأخذ أعلى سرية بينها وبين آبائها، والحسابات والزبائن والمواد سريتها وحدها.
/// وفوق ذلك يجب أن تظهر البطاقة في أحد فروعه، وألا تكون محجوبة عنه بعينها. هذان لا يورثان من الأب.
/// المصدر: prcCheckSecurity_browesSec و fnCost_HSecList و fnStore_HSecList و fnGroup_HSecList (و fnAccount_HSecList لا ترث)
/// و prcBranch_Optimize و prcItemSecurityExtended_Optimize.
/// </summary>
public sealed class CardAccess(
    UserAccess access,
    IRepository<CostCenter> costCenters,
    IRepository<Store> stores,
    IRepository<MaterialGroup> groups,
    IRepository<Account> accounts,
    IRepository<CardPermission> cardPermissions)
{
    private sealed record Node(Guid Id, Guid ParentId, int Security);

    /// <summary>أعلى سرية يصل إليها. انظر PermissionLevels.LimitOf.</summary>
    internal async Task<int> LimitAsync(PermissionSubject subject, PermissionOperation operation, CancellationToken ct) =>
        (await access.LoadAsync(ct)).LimitOf(subject, operation);

    /// <param name="parentId">أب البطاقة في الشجرات التي ترث السرية.</param>
    internal async Task EnsureAsync(PermissionSubject subject, PermissionOperation operation, int security, CancellationToken ct, Guid parentId = default)
    {
        var levels = await access.LoadAsync(ct);
        if (levels.HasAll)
            return;
        if (parentId != Guid.Empty)
            security = Math.Max(security, Inherited(await LoadAsync(subject, ct), parentId));
        if (security > levels.LimitOf(subject, operation))
            throw Denied(subject, operation);
    }

    /// <param name="newSecurity">السرية المطلوبة: لا يرفعها فوق درجته.</param>
    internal async Task EnsureAsync<T>(
        PermissionSubject subject, PermissionOperation operation, T card, CancellationToken ct, int newSecurity = 0, Guid parentId = default)
        where T : CardEntity, IGuardedCard
    {
        await EnsureAsync(subject, operation, Math.Max(card.Security, newSecurity), ct, parentId);
        await EnsureShownAsync(subject, card, ct);
    }

    private async Task EnsureShownAsync<T>(PermissionSubject subject, T card, CancellationToken ct) where T : CardEntity, IGuardedCard
    {
        var levels = await access.LoadAsync(ct);
        if (levels.Branches?.Shows(card.BranchMask) == false || (levels.CardUser is { } user && !await AllowedFor(user).ContainsAsync(card.Id, ct)))
            throw Denied(subject, Browse);
    }

    /// <summary>الزبون يتبع حسابه في الفروع والحجب. المصدر: vbCu.</summary>
    internal async Task EnsureAsync(PermissionOperation operation, Customer customer, CancellationToken ct, int newSecurity = 0)
    {
        await EnsureAsync(PermissionSubject.Customer, operation, Math.Max(customer.Security, newSecurity), ct);
        if (await accounts.GetByIdAsync(customer.AccountId, ct) is { } account)
            await EnsureShownAsync(PermissionSubject.Account, account, ct);
    }

    // ── ما يظهر من البطاقات ──────────────────────────────────────────────────

    /// <summary>بطاقات فروع المستخدم، دون فحص السرية: للأنماط والعملات وما شابهها.</summary>
    internal async Task<IQueryable<T>> InBranchesAsync<T>(IQueryable<T> query, CancellationToken ct) where T : class, IBranchCard =>
        InBranches(query, await access.LoadAsync(ct));

    private static IQueryable<T> InBranches<T>(IQueryable<T> query, PermissionLevels levels) where T : class, IBranchCard
    {
        if (levels.Branches is not { } reach)
            return query;
        var mask = reach.ReadMask;
        return query.Where(c => c.BranchMask == 0 || (c.BranchMask & mask) != 0);
    }

    /// <summary>بطاقات فروع المستخدم التي ليست محجوبة عنه.</summary>
    private IQueryable<T> Shown<T>(IQueryable<T> query, PermissionLevels levels) where T : CardEntity, IGuardedCard
    {
        query = InBranches(query, levels);
        if (levels.CardUser is not { } user)
            return query;
        var allowed = AllowedFor(user);
        return query.Where(c => allowed.Contains(c.Id));
    }

    /// <summary>البطاقة التي لا سطر لها محجوبة. المصدر: vtisx.</summary>
    private IQueryable<Guid> AllowedFor(int userNumber)
    {
        var (mask, bit) = CardPermission.PlaceOf(userNumber);
        var rows = cardPermissions.Query();
        return (mask switch
        {
            1 => rows.Where(p => (p.Mask1 & bit) != 0),
            2 => rows.Where(p => (p.Mask2 & bit) != 0),
            3 => rows.Where(p => (p.Mask3 & bit) != 0),
            _ => rows.Where(p => (p.Mask4 & bit) != 0)
        }).Select(p => p.ObjectId);
    }

    internal async Task<IQueryable<Account>> AccountsAsync(IQueryable<Account> query, CancellationToken ct, PermissionOperation operation = Browse)
    {
        var levels = await access.LoadAsync(ct);
        if (levels.HasAll)
            return query;
        var limit = levels.LimitOf(PermissionSubject.Account, operation);
        return Shown(query.Where(a => a.Security <= limit), levels);
    }

    internal async Task<IQueryable<Customer>> CustomersAsync(IQueryable<Customer> query, CancellationToken ct, PermissionOperation operation = Browse)
    {
        var levels = await access.LoadAsync(ct);
        if (levels.HasAll)
            return query;
        var limit = levels.LimitOf(PermissionSubject.Customer, operation);
        query = query.Where(c => c.Security <= limit);
        if (levels is { Branches: null, CardUser: null })
            return query;
        var shown = Shown(accounts.Query(), levels).Select(a => a.Id);
        return query.Where(c => c.AccountId == Guid.Empty || shown.Contains(c.AccountId));
    }

    /// <summary>بطاقة جديدة لم يُحدَّد فرعها تأخذ فرعاً يراها فيه من أدخلها.</summary>
    internal async Task PlaceAsync(IBranchCard card, CancellationToken ct)
    {
        if (card.BranchMask == 0 && (await access.LoadAsync(ct)).Branches?.DefaultOfCards is { } branch)
            card.SetBranches(branch.Mask);
    }

    /// <param name="typeName">نمط المستند، إذا كان للصلاحية نمط.</param>
    internal static DomainException Denied(PermissionSubject subject, PermissionOperation operation, string typeName = "") =>
        new("Forbidden", Messages.PermissionDenied, typeName.Length > 0 ? $"{subject.ToText()} - {typeName}" : subject.ToText(), PermissionNames.Of(subject, operation));

    /// <summary>هل يصل إلى بطاقة في شجرة ترث السرية؟</summary>
    internal async Task<Func<Guid, bool>> TreeAsync(PermissionSubject subject, PermissionOperation operation, CancellationToken ct)
    {
        var levels = await access.LoadAsync(ct);
        if (levels.HasAll)
            return _ => true;
        var limit = levels.LimitOf(subject, operation);
        var nodes = await LoadAsync(subject, ct);
        if (levels is { Branches: null, CardUser: null })
            return id => Inherited(nodes, id) <= limit;
        var shown = (await (subject switch
        {
            PermissionSubject.CostCenter => Shown(costCenters.Query(), levels).Select(c => c.Id),
            PermissionSubject.Store => Shown(stores.Query(), levels).Select(s => s.Id),
            _ => Shown(groups.Query(), levels).Select(g => g.Id)
        }).ToListAsync(ct)).ToHashSet();
        // ما ليس بطاقة، مثل قلم بلا مركز، لا يُحجب
        return id => Inherited(nodes, id) <= limit && (shown.Contains(id) || !nodes.ContainsKey(id));
    }

    /// <summary>المواد التي يصل إليها. المادة في مجموعة لا يستعرضها لا تظهر له. المصدر: prcCallQnt.</summary>
    internal async Task<IQueryable<Material>> MaterialsAsync(IQueryable<Material> query, PermissionOperation operation, CancellationToken ct)
    {
        var levels = await access.LoadAsync(ct);
        if (levels.HasAll)
            return query;
        var limit = levels.LimitOf(PermissionSubject.Material, operation);
        query = Shown(query.Where(m => m.Security <= limit), levels);
        var hidden = await HiddenGroupsAsync(levels, ct);
        return hidden.Count == 0 ? query : query.Where(m => !hidden.Contains(m.GroupId));
    }

    internal async Task EnsureMaterialAsync(Material material, PermissionOperation operation, CancellationToken ct)
    {
        await EnsureAsync(PermissionSubject.Material, operation, material, ct);
        var levels = await access.LoadAsync(ct);
        if (!levels.HasAll && (await HiddenGroupsAsync(levels, ct)).Contains(material.GroupId))
            throw Denied(PermissionSubject.MaterialGroup, Browse);
    }

    private async Task<List<Guid>> HiddenGroupsAsync(PermissionLevels levels, CancellationToken ct)
    {
        var limit = levels.LimitOf(PermissionSubject.MaterialGroup, Browse);
        var nodes = await LoadAsync(PermissionSubject.MaterialGroup, ct);
        return [.. nodes.Keys.Where(id => Inherited(nodes, id) > limit)];
    }

    /// <summary>أعلى سرية من البطاقة إلى الجذر. ما تكرر في الطريق يوقف الصعود.</summary>
    private static int Inherited(Dictionary<Guid, Node> nodes, Guid id)
    {
        var (highest, seen) = (0, new HashSet<Guid>());
        while (nodes.TryGetValue(id, out var node) && seen.Add(id))
            (highest, id) = (Math.Max(highest, node.Security), node.ParentId);
        return highest;
    }

    private async Task<Dictionary<Guid, Node>> LoadAsync(PermissionSubject subject, CancellationToken ct) => (await (subject switch
    {
        PermissionSubject.CostCenter => costCenters.Query().Select(c => new Node(c.Id, c.ParentId, c.Security)),
        PermissionSubject.Store => stores.Query().Select(s => new Node(s.Id, s.ParentId, s.Security)),
        PermissionSubject.MaterialGroup => groups.Query().Select(g => new Node(g.Id, g.ParentId, g.Security)),
        _ => throw new ArgumentOutOfRangeException(nameof(subject), subject, null)
    }).ToListAsync(ct)).ToDictionary(n => n.Id);
}
