using AlMamoun.Contracts.DTOs.Reports;

namespace AlMamoun.Client.Services;

internal sealed class StockReportClient(AlMamounConnection api) : IStockReportService
{
    public Task<StockInventory> GetInventoryAsync(StockInventoryFilter filter, CancellationToken ct = default) =>
        api.GetAsync<StockInventory>("api/stock-reports/inventory" + new Query().Add(filter), ct);

    public Task<StockMovementReport> GetMovementAsync(StockMovementFilter filter, CancellationToken ct = default) =>
        api.GetAsync<StockMovementReport>("api/stock-reports/movement" + new Query().Add(filter), ct);

    public Task<IReadOnlyList<StockLimitsRow>> GetLimitsAsync(StockLimitsFilter filter, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<StockLimitsRow>>("api/stock-reports/limits" + new Query().Add(filter), ct);

    public Task<IReadOnlyList<IdleMaterialRow>> GetIdleAsync(IdleMaterialsFilter filter, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<IdleMaterialRow>>("api/stock-reports/idle" + new Query().Add(filter), ct);

    public Task<NegativeStockReport> GetNegativeAsync(StockReportFilter filter, CancellationToken ct = default) =>
        api.GetAsync<NegativeStockReport>("api/stock-reports/negative" + new Query().Add(filter), ct);

    public Task<StockValueReport> GetValueAsync(StockValueFilter filter, CancellationToken ct = default) =>
        api.GetAsync<StockValueReport>("api/stock-reports/value" + new Query().Add(filter), ct);
}
