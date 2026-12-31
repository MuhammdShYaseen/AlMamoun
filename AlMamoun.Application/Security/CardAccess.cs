using AlMamoun.Domain.Accounting.CostCenters;
using AlMamoun.Domain.Inventory.Materials;
using AlMamoun.Domain.Inventory.Stores;
using AlMamoun.Domain.Security;
using static AlMamoun.Kernel.Enums.PermissionOperation;

namespace AlMamoun.Application.Security;

/// <summary>
/// صلاحيات المستخدم الحالي على البطاقات: يصل إلى البطاقة إذا كانت سريتها لا تزيد على درجته في العملية.
/// مراكز الكلفة والمستودعات والمجموعات تأخذ أعلى سرية بينها وبين آبائها، والحسابات والزبائن والمواد سريتها وحدها.
/// المصدر: prcCheckSecurity_browesSec و fnCost_HSecList و fnStore_HSecList و fnGroup_HSecList (و fnAccount_HSecList لا ترث).
/// </summary>
public sealed class CardAccess(
    UserAccess access, IRepository<CostCenter> costCenters, IRepository<Store> stores, IRepository<MaterialGroup> groups)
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
        return id => Inherited(nodes, id) <= limit;
    }

    /// <summary>المواد التي يصل إليها. المادة في مجموعة لا يستعرضها لا تظهر له. المصدر: prcCallQnt.</summary>
    internal async Task<IQueryable<Material>> MaterialsAsync(IQueryable<Material> query, PermissionOperation operation, CancellationToken ct)
    {
        var levels = await access.LoadAsync(ct);
        if (levels.HasAll)
            return query;
        var limit = levels.LimitOf(PermissionSubject.Material, operation);
        query = query.Where(m => m.Security <= limit);
        var hidden = await HiddenGroupsAsync(levels, ct);
        return hidden.Count == 0 ? query : query.Where(m => !hidden.Contains(m.GroupId));
    }

    internal async Task EnsureMaterialAsync(Material material, PermissionOperation operation, CancellationToken ct)
    {
        await EnsureAsync(PermissionSubject.Material, operation, material.Security, ct);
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
