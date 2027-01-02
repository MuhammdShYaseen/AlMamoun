using AlMamoun.Contracts.DTOs.Stores;

namespace AlMamoun.Client.Services;

internal sealed class StockCountClient(AlMamounConnection api) : IStockCountService
{
    public Task<IReadOnlyList<StockSheetRow>> GetSheetAsync(Guid storeId, DateTime? date = null, Guid? materialId = null, Guid? groupId = null, Guid? conditionId = null, bool includeEmpty = false, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<StockSheetRow>>("api/stock-counts/sheet" + new Query().Add("storeId", storeId).Add("date", date).Add("materialId", materialId)
            .Add("groupId", groupId).Add("conditionId", conditionId).Add("includeEmpty", includeEmpty), ct);

    public Task<PagedResult<StockCountSummary>> GetListAsync(DateTime? from = null, DateTime? to = null, int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        api.GetAsync<PagedResult<StockCountSummary>>("api/stock-counts" + new Query().Add("from", from).Add("to", to).Add("page", page)
            .Add("pageSize", pageSize), ct);

    public Task<StockCountDetails> GetAsync(Guid id, CancellationToken ct = default) => api.GetAsync<StockCountDetails>($"api/stock-counts/{id}", ct);

    public Task<Guid> CreateAsync(StockCountRequest request, CancellationToken ct = default) => api.PostAsync<Guid>("api/stock-counts", ct, request);

    public Task UpdateAsync(Guid id, StockCountRequest request, CancellationToken ct = default) =>
        api.PutAsync($"api/stock-counts/{id}", ct, request);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/stock-counts/{id}", ct);

    public Task<StockAdjustmentResult> AdjustAsync(Guid id, Guid storeId, CancellationToken ct = default) =>
        api.PostAsync<StockAdjustmentResult>($"api/stock-counts/{id}/adjustment" + new Query().Add("storeId", storeId), ct);

    public Task CancelAdjustmentAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/stock-counts/{id}/adjustment", ct);

    public Task<IReadOnlyList<StockAdjustmentSettingsResponse>> GetSettingsAsync(CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<StockAdjustmentSettingsResponse>>("api/stock-counts/settings", ct);

    public Task SaveSettingsAsync(Guid storeId, StockAdjustmentSettingsRequest request, CancellationToken ct = default) =>
        api.PutAsync($"api/stock-counts/settings/{storeId}", ct, request);

    public Task DeleteSettingsAsync(Guid storeId, CancellationToken ct = default) => api.DeleteAsync($"api/stock-counts/settings/{storeId}", ct);
}
