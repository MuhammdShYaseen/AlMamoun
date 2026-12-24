using AlMamoun.Contracts.DTOs.Materials;
using AlMamoun.Domain.Accounting.Budgets;
using AlMamoun.Domain.Inventory.Materials;
using AlMamoun.Domain.Inventory.Stores;

namespace AlMamoun.Application.Materials;

/// <summary>أهداف مبيعات المواد حسب المستودع والفترة.</summary>
public sealed class MaterialTargetService(
    IRepository<MaterialTarget> targets,
    IRepository<Material> materials,
    IRepository<Store> stores,
    IRepository<BudgetPeriod> periods,
    MaterialSelector selector,
    CardScope scope,
    IUnitOfWork unitOfWork) : IMaterialTargetService
{
    // المصدر: repMaterialsTargets
    public async Task<IReadOnlyList<MaterialTargetResponse>> GetListAsync(
        Guid? periodId = null, Guid? storeId = null, Guid? materialId = null, Guid? groupId = null, CancellationToken ct = default)
    {
        var selected = await selector.SelectAsync(new MaterialFilter { GroupId = groupId }, ct);
        var storeIds = storeId is { } id ? await scope.OfStoreAsync(id, ct) : null;
        var query = targets.Query().AsNoTracking()
            .Where(t => (periodId == null || t.PeriodId == periodId) && (materialId == null || t.MaterialId == materialId));
        if (storeIds is not null)
            query = query.Where(t => storeIds.Contains(t.StoreId));
        var rows = await (
            from t in query
            join m in selected on t.MaterialId equals m.Id
            join s in stores.Query() on t.StoreId equals s.Id
            join p in periods.Query() on t.PeriodId equals p.Id
            orderby p.StartDate, s.Code, m.Code
            select new
            {
                Target = t, m.Code, m.Name, m.LatinName, StoreName = s.Name, StoreLatinName = s.LatinName,
                PeriodName = p.Name, PeriodLatinName = p.LatinName, p.StartDate, p.EndDate
            }).ToListAsync(ct);
        return [.. rows.Select(r => new MaterialTargetResponse(r.Target.MaterialId, r.Code, LocalName.Of(r.Name, r.LatinName),
            r.Target.StoreId, LocalName.Of(r.StoreName, r.StoreLatinName), r.Target.PeriodId, LocalName.Of(r.PeriodName, r.PeriodLatinName),
            r.StartDate, r.EndDate, r.Target.TargetQuantity, r.Target.SalesPrice, r.Target.TargetPrice))];
    }

    public Task SetAsync(IReadOnlyList<MaterialTargetRequest> requested, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var materialIds = requested.Select(r => r.MaterialId).Distinct().ToList();
            await materials.LoadRequiredAsync(materialIds, ct);
            await periods.LoadRequiredAsync(requested.Select(r => r.PeriodId), ct);
            foreach (var store in (await stores.LoadRequiredAsync(requested.Select(r => r.StoreId), ct)).Values)
                store.EnsureHoldsMaterials();

            var current = await targets.Query().Where(t => materialIds.Contains(t.MaterialId)).ToListAsync(ct);
            foreach (var r in requested)
            {
                var target = current.Find(t => t.MaterialId == r.MaterialId && t.StoreId == r.StoreId && t.PeriodId == r.PeriodId);
                if (r is { TargetQuantity: 0, TargetPrice: 0 })
                {
                    if (target is not null)
                    {
                        targets.Remove(target);
                        current.Remove(target);
                    }
                    continue;
                }
                if (target is null)
                {
                    target = new MaterialTarget(r.MaterialId, r.StoreId, r.PeriodId);
                    await targets.AddAsync(target, ct);
                    current.Add(target);
                }
                target.Update(r.TargetQuantity, r.SalesPrice, r.TargetPrice);
            }
            return true;
        }, ct);
}
