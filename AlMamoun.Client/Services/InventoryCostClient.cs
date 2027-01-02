using AlMamoun.Contracts.DTOs.Costing;

namespace AlMamoun.Client.Services;

internal sealed class InventoryCostClient(AlMamounConnection api) : IInventoryCostService
{
    public Task<InventoryValuation> GetValuationAsync(InventoryValuationFilter filter, CancellationToken ct = default) =>
        api.GetAsync<InventoryValuation>("api/inventory-costs/valuation" + new Query().Add(filter), ct);

    public Task<HistoricalCost> GetHistoricalCostAsync(Guid materialId, int days = 30, CancellationToken ct = default) =>
        api.GetAsync<HistoricalCost>($"api/inventory-costs/materials/{materialId}/historical-cost" + new Query().Add("days", days), ct);

    public Task<IReadOnlyList<StockIssueRow>> GetIssuesAsync(StockIssueFilter filter, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<StockIssueRow>>("api/inventory-costs/issues" + new Query().Add(filter), ct);

    public Task<RepriceIssuesResult> RepriceIssuesAsync(RepriceIssuesRequest request, CancellationToken ct = default) =>
        api.PostAsync<RepriceIssuesResult>("api/inventory-costs/issues/reprice", ct, request);
}
