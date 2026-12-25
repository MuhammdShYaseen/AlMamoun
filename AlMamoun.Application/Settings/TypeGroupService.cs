using AlMamoun.Contracts.DTOs.Settings;
using AlMamoun.Domain.Accounting.JournalEntries;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Cheques;
using AlMamoun.Domain.Settings;

namespace AlMamoun.Application.Settings;

/// <summary>مجموعات الأنماط في القوائم. المصدر: repTypesTree و fnGetTypesGroupSorted.</summary>
public sealed class TypeGroupService(
    IRepository<TypeGroup> groups,
    IRepository<TypeGroupItem> items,
    IRepository<BillType> billTypes,
    IRepository<JournalEntryType> voucherTypes,
    IRepository<ChequeType> chequeTypes,
    IUnitOfWork unitOfWork) : ITypeGroupService
{
    private sealed record TypeRow(Guid Id, string Name, string LatinName, int SortNumber);

    public async Task<IReadOnlyList<TypeGroupResponse>> GetAllAsync(CancellationToken ct = default) =>
        await ReadAsync(groups.Query().OrderBy(g => g.Code), ct);

    public async Task<TypeGroupResponse> GetAsync(Guid id, CancellationToken ct = default) =>
        (await ReadAsync(groups.Query().Where(g => g.Id == id), ct)).FirstOrDefault() ?? throw RepositoryExtensions.NotFound<TypeGroup>();

    public Task<Guid> CreateAsync(TypeGroupRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await groups.EnsureCodeIsFreeAsync(request.Code, Guid.Empty, ct);
            var group = new TypeGroup(request.Code ?? "", request.Name ?? "");
            group.Update(number: await groups.Query().NextNumberAsync(g => g.Number, ct), security: 1);
            Apply(group, request);
            if (request.ParentId is { } parentId)
                await MoveAsync(group, parentId, ct);
            await groups.AddAsync(group, ct);
            await SetTypesAsync(group.Id, request.TypeIds, ct);
            return group.Id;
        }, ct);

    public Task UpdateAsync(Guid id, TypeGroupRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await groups.EnsureCodeIsFreeAsync(request.Code, id, ct);
            Apply(await groups.GetRequiredAsync(id, ct), request);
            await SetTypesAsync(id, request.TypeIds, ct);
            return true;
        }, ct);

    public Task MoveAsync(Guid id, Guid newParentId, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await MoveAsync(await groups.GetRequiredAsync(id, ct), newParentId, ct);
            return true;
        }, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var group = await groups.GetRequiredAsync(id, ct);
            if (await groups.Query().AnyAsync(g => g.ParentId == id, ct))
                throw new DomainException("InUse", Messages.CardInUse, group);
            await SetTypesAsync(id, [], ct);
            groups.Remove(group);
            return true;
        }, ct);

    private async Task<List<TypeGroupResponse>> ReadAsync(IQueryable<TypeGroup> query, CancellationToken ct)
    {
        var found = await query.AsNoTracking().ToListAsync(ct);
        var groupIds = found.ConvertAll(g => g.Id);
        var links = await items.Query().AsNoTracking().Where(i => groupIds.Contains(i.GroupId)).ToListAsync(ct);
        var types = await LoadTypesAsync([.. links.Select(i => i.MemberId).Distinct()], ct);
        // النمط الذي حُذف ليس في types، فلا يظهر
        return found.ConvertAll(g => new TypeGroupResponse(g.Id, g.Number, g.Code, g.Name, g.LatinName, g.ParentId, g.Kind, g.Security,
            [.. types.Where(t => links.Any(i => i.GroupId == g.Id && i.MemberId == t.Row.Id))
                .Select(t => new TypeGroupItemResponse(t.Row.Id, t.Kind, LocalName.Of(t.Row.Name, t.Row.LatinName)))]));
    }

    /// <summary>الأنماط المطلوبة: الفواتير ثم السندات ثم الأوراق المالية، وكل منها بترتيبه في القوائم.</summary>
    private async Task<List<(TypeGroupItemKind Kind, TypeRow Row)>> LoadTypesAsync(List<Guid> ids, CancellationToken ct)
    {
        var bills = await billTypes.Query().Where(t => ids.Contains(t.Id)).Select(t => new TypeRow(t.Id, t.Name, t.LatinName, t.SortNumber)).ToListAsync(ct);
        var vouchers = await voucherTypes.Query().Where(t => ids.Contains(t.Id)).Select(t => new TypeRow(t.Id, t.Name, t.LatinName, t.SortNumber)).ToListAsync(ct);
        var cheques = await chequeTypes.Query().Where(t => ids.Contains(t.Id)).Select(t => new TypeRow(t.Id, t.Name, t.LatinName, t.SortNumber)).ToListAsync(ct);
        return
        [
            .. bills.OrderBy(t => t.SortNumber).Select(t => (TypeGroupItemKind.BillType, t)),
            .. vouchers.OrderBy(t => t.SortNumber).Select(t => (TypeGroupItemKind.VoucherType, t)),
            .. cheques.OrderBy(t => t.SortNumber).Select(t => (TypeGroupItemKind.ChequeType, t))
        ];
    }

    private async Task MoveAsync(TypeGroup group, Guid newParentId, CancellationToken ct) =>
        group.MoveTo(newParentId, await groups.LoadParentsAsync(g => new CardParent(g.Id, g.ParentId), ct));

    /// <param name="requested">null تُبقي الأنماط الحالية.</param>
    private async Task SetTypesAsync(Guid groupId, IReadOnlyList<Guid>? requested, CancellationToken ct)
    {
        if (requested is null)
            return;
        var wanted = requested.Distinct().ToList();
        var types = await LoadTypesAsync(wanted, ct);
        if (types.Count != wanted.Count)
            throw new DomainException("NotFound", Messages.TypeNotFound);
        var current = await items.Query().Where(i => i.GroupId == groupId).ToListAsync(ct);
        items.RemoveRange(current.Where(i => !types.Any(t => t.Row.Id == i.MemberId && t.Kind == i.Kind)));
        await items.AddRangeAsync(types.Where(t => !current.Any(i => i.MemberId == t.Row.Id && i.Kind == t.Kind))
            .Select(t => new TypeGroupItem(groupId, t.Row.Id, t.Kind)), ct);
    }

    private static void Apply(TypeGroup group, TypeGroupRequest r) =>
        group.Update(code: r.Code, name: r.Name, latinName: r.LatinName, security: r.Security);
}
