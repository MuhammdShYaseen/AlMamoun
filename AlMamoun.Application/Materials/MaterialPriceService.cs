using AlMamoun.Application.Currencies;
using AlMamoun.Application.Security;
using AlMamoun.Contracts.DTOs.Materials;
using AlMamoun.Domain.Inventory.Materials;

namespace AlMamoun.Application.Materials;

/// <summary>تعديل أسعار المواد بالجملة، وسجل أسعارها.</summary>
public sealed class MaterialPriceService(
    IRepository<Material> materials,
    IRepository<MaterialPriceHistory> history,
    MaterialSelector selector,
    OperationLog log,
    CardAccess access,
    CurrencyService currencies,
    IUnitOfWork unitOfWork) : IMaterialPriceService
{
    // المصدر: repUpdateMatPrice و rep_UpdateMatPrice و UpdateMatPriceCount
    public Task<IReadOnlyList<MaterialPriceChange>> UpdateAsync(MaterialPriceUpdateRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync<IReadOnlyList<MaterialPriceChange>>(async () =>
        {
            var isAmount = request.Operation is PriceUpdateOperation.Add or PriceUpdateOperation.Set or PriceUpdateOperation.Replace;
            var rate = isAmount && request.CurrencyId is { } currencyId
                ? (await currencies.ResolveAsync(currencyId, null, DateTime.Today, ct)).Rate
                : 1;
            var formula = new MaterialPriceFormula(request.Target, request.TargetUnit, request.Source ?? request.Target,
                request.SourceUnit ?? request.TargetUnit, request.ConvertUnits, request.Operation, request.Value * rate, request.NewValue * rate);

            // ما لا يحق له تعديله يُتجاوز. المصدر: rep_UpdateMatPrice
            var query = await access.MaterialsAsync(await selector.SelectAsync(request.Filter, ct), PermissionOperation.Modify, ct);
            if (request.Preview)
                query = query.AsNoTracking();
            var changes = new List<MaterialPriceChange>();
            foreach (var material in await query.OrderBy(m => m.Code).ToListAsync(ct))
            {
                var unit = formula.TargetUnitOf(material);
                var old = material.GetPrice(request.Target, unit);
                if (formula.Calculate(material) is not { } price || price == old)
                    continue;
                // حتى في المعاينة، لتظهر أخطاء السعر قبل الحفظ
                material.SetPrice(request.Target, unit, price);
                if (!request.Preview)
                    await log.RecordAsync(UserLogOperation.Material, material, UserLogEvent.Modify, ct);
                changes.Add(new MaterialPriceChange(material.Id, material.Code, LocalName.Of(material.Name, material.LatinName), unit, old, price));
            }
            return changes;
        }, ct);

    public async Task<IReadOnlyList<MaterialPriceHistoryRow>> GetHistoryAsync(Guid materialId, CancellationToken ct = default)
    {
        await access.EnsureMaterialAsync(await materials.GetRequiredAsync(materialId, ct), PermissionOperation.Browse, ct);
        return await history.Query().AsNoTracking().Where(h => h.MaterialId == materialId).OrderByDescending(h => h.Date)
            .Select(h => new MaterialPriceHistoryRow(h.Date,
                new MaterialPrices(h.Whole, h.Half, h.Export, h.Vendor, h.Retail, h.EndUser),
                new MaterialPrices(h.Whole2, h.Half2, h.Export2, h.Vendor2, h.Retail2, h.EndUser2),
                new MaterialPrices(h.Whole3, h.Half3, h.Export3, h.Vendor3, h.Retail3, h.EndUser3)))
            .ToListAsync(ct);
    }

    // المصدر: fnStock_getBalance و repCheckStock يقرآن أسعار كل المواد من أحدث تاريخ مسجّل، فيجب أن يشمل التاريخ كل المواد
    public Task<int> RecordHistoryAsync(DateTime? date = null, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var day = (date ?? DateTime.Today).Date;
            await DeleteAsync(day, ct);
            // المفتاح هو المادة والتاريخ، فالحذف قبل الإضافة
            await unitOfWork.SaveChangesAsync(ct);
            var all = await materials.Query().AsNoTracking().ToListAsync(ct);
            await history.AddRangeAsync(all.Select(m => new MaterialPriceHistory(m, day)), ct);
            return all.Count;
        }, ct);

    public Task DeleteHistoryAsync(DateTime date, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await DeleteAsync(date.Date, ct);
            return true;
        }, ct);

    private async Task DeleteAsync(DateTime day, CancellationToken ct)
    {
        var next = day.AddDays(1);
        history.RemoveRange(await history.Query().Where(h => h.Date >= day && h.Date < next).ToListAsync(ct));
    }
}
