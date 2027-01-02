using AlMamoun.Contracts.DTOs.Materials;

namespace AlMamoun.Client.Services;

internal sealed class MaterialPriceClient(AlMamounConnection api) : IMaterialPriceService
{
    public Task<IReadOnlyList<MaterialPriceChange>> UpdateAsync(MaterialPriceUpdateRequest request, CancellationToken ct = default) =>
        api.PostAsync<IReadOnlyList<MaterialPriceChange>>("api/material-prices/update", ct, request);

    public Task<IReadOnlyList<MaterialPriceHistoryRow>> GetHistoryAsync(Guid materialId, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<MaterialPriceHistoryRow>>("api/material-prices/history" + new Query().Add("materialId", materialId), ct);

    public Task<int> RecordHistoryAsync(DateTime? date = null, CancellationToken ct = default) =>
        api.PostAsync<int>("api/material-prices/history" + new Query().Add("date", date), ct);

    public Task DeleteHistoryAsync(DateTime date, CancellationToken ct = default) =>
        api.DeleteAsync("api/material-prices/history" + new Query().Add("date", date), ct);
}
