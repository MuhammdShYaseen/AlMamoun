using AlMamoun.Contracts.DTOs.Materials;
using AlMamoun.Domain.Inventory.Materials;

namespace AlMamoun.Application.Materials;

/// <summary>شجرة مجموعات المواد.</summary>
public sealed class MaterialGroupService(IRepository<MaterialGroup> groups, IUsageChecker usage, IUnitOfWork unitOfWork) : IMaterialGroupService
{
    public async Task<IReadOnlyList<MaterialGroupResponse>> GetAllAsync(CancellationToken ct = default) =>
        await groups.Query().AsNoTracking().OrderBy(g => g.Code)
            .Select(g => new MaterialGroupResponse(g.Id, g.Code, g.Name, g.LatinName, g.ParentId, g.Vat))
            .ToListAsync(ct);

    public Task<Guid> CreateAsync(MaterialGroupRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await groups.EnsureCodeIsFreeAsync(request.Code, Guid.Empty, ct);
            var group = new MaterialGroup(request.Code ?? "", request.Name ?? "");
            group.Update(number: await groups.Query().NextNumberAsync(g => g.Number, ct), security: 1);
            Apply(group, request);
            if (request.ParentId is { } parentId)
                await MoveAsync(group, parentId, ct);
            await groups.AddAsync(group, ct);
            return group.Id;
        }, ct);

    public Task UpdateAsync(Guid id, MaterialGroupRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await groups.EnsureCodeIsFreeAsync(request.Code, id, ct);
            Apply(await groups.GetRequiredAsync(id, ct), request);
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
            await usage.EnsureNotUsedAsync(group, ct);
            if (await groups.Query().AnyAsync(g => g.ParentId == id, ct))
                throw new DomainException("InUse", Messages.CardInUse, group);
            groups.Remove(group);
            return true;
        }, ct);

    private async Task MoveAsync(MaterialGroup group, Guid newParentId, CancellationToken ct) =>
        group.MoveTo(newParentId, await groups.LoadParentsAsync(g => new CardParent(g.Id, g.ParentId), ct));

    private static void Apply(MaterialGroup group, MaterialGroupRequest request) =>
        group.Update(code: request.Code, name: request.Name, latinName: request.LatinName, notes: request.Notes, vat: request.VatRatio);
}
