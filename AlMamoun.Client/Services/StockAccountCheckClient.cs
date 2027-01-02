using AlMamoun.Contracts.DTOs.Reports;

namespace AlMamoun.Client.Services;

internal sealed class StockAccountCheckClient(AlMamounConnection api) : IStockAccountCheckService
{
    public Task<StockAccountCheck> CheckAsync(StockAccountCheckFilter filter, CancellationToken ct = default) =>
        api.GetAsync<StockAccountCheck>("api/stock-account-check" + new Query().Add(filter), ct);
}
