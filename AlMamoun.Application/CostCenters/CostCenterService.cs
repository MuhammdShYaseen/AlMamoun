using AlMamoun.Domain.Accounting.CostCenters;

namespace AlMamoun.Application.CostCenters;

/// <summary>شجرة مراكز الكلفة.</summary>
public sealed class CostCenterService(IRepository<CostCenter> costCenters, IUsageChecker usage, IUnitOfWork unitOfWork)
{
    public async Task<IReadOnlyList<CostCenterResponse>> GetAllAsync(CancellationToken ct = default) =>
        await costCenters.Query().AsNoTracking().OrderBy(c => c.Code)
            .Select(c => new CostCenterResponse(c.Id, c.Code, c.Name, c.LatinName, c.ParentId, c.Type, c.Debit, c.Credit))
            .ToListAsync(ct);

    public Task<Guid> CreateAsync(CostCenterRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await costCenters.EnsureCodeIsFreeAsync(request.Code, Guid.Empty, ct);
            var center = new CostCenter(request.Code ?? "", request.Name ?? "");
            center.Update(number: await costCenters.Query().NextNumberAsync(c => c.Number, ct), security: 1);
            Apply(center, request);
            if (request.ParentId is { } parentId)
                await MoveAsync(center, parentId, ct);
            await costCenters.AddAsync(center, ct);
            return center.Id;
        }, ct);

    public Task UpdateAsync(Guid id, CostCenterRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await costCenters.EnsureCodeIsFreeAsync(request.Code, id, ct);
            Apply(await costCenters.GetRequiredAsync(id, ct), request);
            return true;
        }, ct);

    /// <summary>ينقل المركز مع أبنائه وأرصدته. Guid.Empty تجعله جذراً.</summary>
    public Task MoveAsync(Guid id, Guid newParentId, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await MoveAsync(await costCenters.GetRequiredAsync(id, ct), newParentId, ct);
            return true;
        }, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var center = await costCenters.GetRequiredAsync(id, ct);
            center.EnsureCanDelete(await costCenters.Query().AnyAsync(c => c.ParentId == id, ct),
                await usage.IsUsedAsync<CostCenter>(id, ct));
            costCenters.Remove(center);
            return true;
        }, ct);

    private async Task MoveAsync(CostCenter center, Guid newParentId, CancellationToken ct)
    {
        var all = await costCenters.Query().ToDictionaryAsync(c => c.Id, ct);
        new CostCenterTree(all.GetValueOrDefault).Move(center, newParentId);
    }

    private static void Apply(CostCenter center, CostCenterRequest request) =>
        center.Update(code: request.Code, name: request.Name, latinName: request.LatinName, notes: request.Notes, type: request.Type);
}
