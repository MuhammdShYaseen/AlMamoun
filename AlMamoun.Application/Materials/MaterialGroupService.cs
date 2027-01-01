using AlMamoun.Application.Security;
using AlMamoun.Contracts.DTOs.Materials;
using AlMamoun.Domain.Inventory.Materials;

namespace AlMamoun.Application.Materials;

/// <summary>شجرة مجموعات المواد، والمجموعات التجميعية.</summary>
public sealed class MaterialGroupService(
    IRepository<MaterialGroup> groups,
    IRepository<MaterialGroupItem> groupItems,
    IRepository<Material> materials,
    MaterialAccountsEditor accounts,
    MaterialSelector selector,
    CardAccess access,
    IUsageChecker usage,
    OperationLog log,
    IUnitOfWork unitOfWork) : IMaterialGroupService
{
    public async Task<IReadOnlyList<MaterialGroupResponse>> GetAllAsync(CancellationToken ct = default)
    {
        var canSee = await access.TreeAsync(PermissionSubject.MaterialGroup, PermissionOperation.Browse, ct);
        return (await groups.Query().AsNoTracking().OrderBy(g => g.Code)
            .Select(g => new MaterialGroupResponse(g.Id, g.Code, g.Name, g.LatinName, g.ParentId, g.Kind, g.Vat))
            .ToListAsync(ct)).FindAll(g => canSee(g.Id));
    }

    public async Task<MaterialGroupDetails> GetAsync(Guid id, CancellationToken ct = default)
    {
        var g = await groups.GetRequiredAsync(id, ct);
        await EnsureAsync(PermissionOperation.Browse, g, ct);
        var items = await (
            from i in groupItems.Query().AsNoTracking()
            join m in materials.Query() on i.MaterialId equals m.Id
            where i.GroupId == id
            orderby m.Code
            select new { m.Id, m.Code, m.Name, m.LatinName }).ToListAsync(ct);
        return new MaterialGroupDetails(g.Id, g.Number, g.Code, g.Name, g.LatinName, g.ParentId, g.Kind, g.Vat, g.Notes, g.Security,
            [.. items.Select(m => new MaterialMatch(m.Id, m.Code, LocalName.Of(m.Name, m.LatinName), null))], await accounts.GetAsync(id, ct));
    }

    public Task<Guid> CreateAsync(MaterialGroupRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(() => AddAsync(request, ct), ct);

    /// <summary>يعمل داخل IUnitOfWork.ExecuteAsync.</summary>
    internal async Task<Guid> AddAsync(MaterialGroupRequest request, CancellationToken ct, Guid? id = null)
    {
        await EnsureAsync(PermissionOperation.Enter, request.Security ?? 1, request.ParentId ?? Guid.Empty, ct);
        await groups.EnsureCodeIsFreeAsync(request.Code, Guid.Empty, ct);
        var group = new MaterialGroup(request.Code ?? "", request.Name ?? "");
        group.KeepImportedId(id);
        group.Update(number: await groups.Query().NextNumberAsync(g => g.Number, ct), security: 1);
        Apply(group, request);
        if (request.ParentId is { } parentId)
            await MoveAsync(group, parentId, ct);
        await access.PlaceAsync(group, ct);
        await groups.AddAsync(group, ct);
        await log.RecordAsync(UserLogOperation.MaterialGroup, group, UserLogEvent.Add, ct);
        await SetItemsAsync(group, request.MaterialIds, ct);
        await accounts.SetAsync(MaterialAccountsOwner.MaterialGroup, group.Id, request.Accounts, ct);
        return group.Id;
    }

    public Task UpdateAsync(Guid id, MaterialGroupRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await groups.EnsureCodeIsFreeAsync(request.Code, id, ct);
            var group = await groups.GetRequiredAsync(id, ct);
            await EnsureAsync(PermissionOperation.Modify, group, ct, request.Security ?? 0);
            await log.RecordAsync(UserLogOperation.MaterialGroup, group, UserLogEvent.Modify, ct);
            if (request.Kind is { } kind && kind != group.Kind)
                group.EnsureCanChangeKind(kind, await HoldsCardsAsync(id, ct));
            Apply(group, request);
            await SetItemsAsync(group, request.MaterialIds, ct);
            await accounts.SetAsync(MaterialAccountsOwner.MaterialGroup, id, request.Accounts, ct);
            return true;
        }, ct);

    public Task MoveAsync(Guid id, Guid newParentId, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var group = await groups.GetRequiredAsync(id, ct);
            await EnsureAsync(PermissionOperation.Modify, group, ct);
            await log.RecordAsync(UserLogOperation.MaterialGroup, group, UserLogEvent.Modify, ct);
            await MoveAsync(group, newParentId, ct);
            return true;
        }, ct);

    // المصدر: prcUpdateProductsAccounts و prcUpdateGroupsAccounts
    public Task<int> ApplyAccountsAsync(Guid id, bool toMaterials = true, bool toGroups = false, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var group = await groups.GetRequiredAsync(id, ct);
            await EnsureAsync(PermissionOperation.Browse, group, ct);
            // ما لا يحق له تعديله يُتجاوز، كما في كل تعديل بالجملة
            var canModify = await access.TreeAsync(PermissionSubject.MaterialGroup, PermissionOperation.Modify, ct);
            var materialIds = toMaterials
                ? await (await access.MaterialsAsync(await selector.SelectAsync(new MaterialFilter { GroupId = id }, ct), PermissionOperation.Modify, ct)).Select(m => m.Id).ToListAsync(ct)
                : [];
            var groupIds = toGroups ? (await selector.GroupsUnderAsync(id, ct)).Where(g => g != id && canModify(g)).ToList() : [];
            await accounts.CopyAsync(id, MaterialAccountsOwner.Material, materialIds, ct);
            await accounts.CopyAsync(id, MaterialAccountsOwner.MaterialGroup, groupIds, ct);
            return materialIds.Count + groupIds.Count;
        }, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var group = await groups.GetRequiredAsync(id, ct);
            await EnsureAsync(PermissionOperation.Delete, group, ct);
            if (await groups.Query().AnyAsync(g => g.ParentId == id, ct)
                || await usage.IsUsedAsync<MaterialGroup>(id, ct, typeof(MaterialGroupItem)))
                throw new DomainException("InUse", Messages.CardInUse, group);
            groupItems.RemoveRange(await groupItems.Query().Where(i => i.GroupId == id).ToListAsync(ct));
            await accounts.DeleteAsync([id], ct);
            await log.RecordAsync(UserLogOperation.MaterialGroup, group, UserLogEvent.Delete, ct);
            groups.Remove(group);
            return true;
        }, ct);

    private Task EnsureAsync(PermissionOperation operation, MaterialGroup card, CancellationToken ct, int newSecurity = 0) =>
        access.EnsureAsync(PermissionSubject.MaterialGroup, operation, card, ct, newSecurity, card.ParentId);

    private Task EnsureAsync(PermissionOperation operation, int security, Guid parentId, CancellationToken ct) =>
        access.EnsureAsync(PermissionSubject.MaterialGroup, operation, security, ct, parentId);

    private async Task<bool> HoldsCardsAsync(Guid id, CancellationToken ct) =>
        await groups.Query().AnyAsync(g => g.ParentId == id, ct) || await materials.Query().AnyAsync(m => m.GroupId == id, ct);

    private async Task MoveAsync(MaterialGroup group, Guid newParentId, CancellationToken ct)
    {
        group.MoveTo(newParentId, await groups.LoadParentsAsync(g => new CardParent(g.Id, g.ParentId), ct));
        if (newParentId != Guid.Empty)
            (await groups.GetRequiredAsync(newParentId, ct)).EnsureHoldsCards();
    }

    /// <param name="requested">null تُبقي المواد الحالية.</param>
    private async Task SetItemsAsync(MaterialGroup group, IReadOnlyList<Guid>? requested, CancellationToken ct)
    {
        if (group.Kind == MaterialGroupKind.Normal)
        {
            if (requested is { Count: > 0 })
                throw new DomainException("CompositeItems", Messages.CompositeItemsNotAllowed, group);
            requested = [];
        }
        if (requested is null)
            return;

        var wanted = requested.Distinct().ToList();
        await materials.LoadRequiredAsync(wanted, ct);
        var current = await groupItems.Query().Where(i => i.GroupId == group.Id).ToListAsync(ct);
        groupItems.RemoveRange(current.Where(i => !wanted.Contains(i.MaterialId)));
        await groupItems.AddRangeAsync(
            wanted.Where(id => current.All(i => i.MaterialId != id)).Select(id => new MaterialGroupItem(group.Id, id)), ct);
    }

    private static void Apply(MaterialGroup group, MaterialGroupRequest request) =>
        group.Update(code: request.Code, name: request.Name, latinName: request.LatinName, notes: request.Notes,
            vat: request.VatRatio, kind: request.Kind, security: request.Security);
}
