using AlMamoun.Application.Costing;
using AlMamoun.Contracts.DTOs.Costing;
using AlMamoun.Contracts.DTOs.Reports;

namespace AlMamoun.Application.Reports;

/// <summary>أسعار المواد في يوم، للتقارير. تُحسب من كل حركات المادة المرحّلة.</summary>
public sealed class StockPrices(InventoryCostService inventory)
{
    /// <summary>سعر الوحدة الأولى من مادة في مستودع. المستودع لا أثر له إلا مع perStore.</summary>
    internal async Task<Func<Guid, Guid, decimal>> LoadAsync(StockReportFilter f, InventoryPriceMethod method, DateTime date, CancellationToken ct, bool perStore = false)
    {
        var prices = (await inventory.ValueAsync(new InventoryValuationFilter
        {
            To = date, Method = method, MaterialId = NullIfEmpty(f.MaterialId), GroupId = NullIfEmpty(f.GroupId), ConditionId = NullIfEmpty(f.ConditionId),
            CurrencyId = NullIfEmpty(f.CurrencyId), ByStore = perStore, CostPerStore = perStore, IncludeEmpty = true
        }, ct)).Rows.ToDictionary(r => (r.MaterialId, r.StoreId ?? Guid.Empty), r => r.Price);
        return (materialId, storeId) => prices.GetValueOrDefault((materialId, perStore ? storeId : Guid.Empty));
    }

    private static Guid? NullIfEmpty(Guid? id) => id == Guid.Empty ? null : id;
}
