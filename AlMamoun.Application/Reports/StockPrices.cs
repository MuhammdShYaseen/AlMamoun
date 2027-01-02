using AlMamoun.Application.Costing;
using AlMamoun.Contracts.DTOs.Costing;
using AlMamoun.Contracts.DTOs.Reports;

namespace AlMamoun.Application.Reports;

/// <summary>أسعار المواد في يوم، للتقارير. تُحسب من كل حركات المادة المرحّلة.</summary>
public sealed class StockPrices(InventoryCostService inventory)
{
    /// <summary>سعر الوحدة الأولى من مادة في مستودع. المستودع لا أثر له إلا مع perStore.</summary>
    internal async Task<Func<Guid, Guid, decimal>> LoadAsync(StockReportFilter f, InventoryPriceMethod method, DateTime date, CancellationToken ct, bool perStore = false) =>
        ToPrices(await inventory.ValueAsync(FilterOf(f, method, date, perStore), ct), perStore);

    /// <summary>الأسعار في يومين، أولهما الأسبق.</summary>
    internal async Task<(Func<Guid, Guid, decimal> Opening, Func<Guid, Guid, decimal> Closing)> LoadAsync(
        StockReportFilter f, InventoryPriceMethod method, DateTime opening, DateTime closing, CancellationToken ct, bool perStore = false)
    {
        var filter = FilterOf(f, method, closing, perStore);
        var movements = await inventory.MovementsAsync(filter, closing, ct);
        return (ToPrices(await inventory.ValueAsync(filter with { To = opening }, ct, movements), perStore), ToPrices(await inventory.ValueAsync(filter, ct, movements), perStore));
    }

    private static InventoryValuationFilter FilterOf(StockReportFilter f, InventoryPriceMethod method, DateTime date, bool perStore) => new()
    {
        To = date, Method = method, MaterialId = NullIfEmpty(f.MaterialId), GroupId = NullIfEmpty(f.GroupId), ConditionId = NullIfEmpty(f.ConditionId),
        CurrencyId = NullIfEmpty(f.CurrencyId), ByStore = perStore, CostPerStore = perStore, IncludeEmpty = true
    };

    private static Func<Guid, Guid, decimal> ToPrices(InventoryValuation valuation, bool perStore)
    {
        var prices = valuation.Rows.ToDictionary(r => (r.MaterialId, r.StoreId ?? Guid.Empty), r => r.Price);
        return (materialId, storeId) => prices.GetValueOrDefault((materialId, perStore ? storeId : Guid.Empty));
    }

    private static Guid? NullIfEmpty(Guid? id) => id == Guid.Empty ? null : id;
}
