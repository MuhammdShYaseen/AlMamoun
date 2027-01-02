using AlMamoun.Contracts.DTOs.Maintenance;

namespace AlMamoun.Client.Services;

internal sealed class RegenerationClient(AlMamounConnection api) : IRegenerationService
{
    public Task<StockRebuildResult> CheckStockAsync(bool resetsUnmovedPrices = false, CancellationToken ct = default) =>
        api.GetAsync<StockRebuildResult>("api/regeneration/stock" + new Query().Add("resetsUnmovedPrices", resetsUnmovedPrices), ct);

    public Task<StockRebuildResult> RebuildStockAsync(bool resetsUnmovedPrices = false, CancellationToken ct = default) =>
        api.PostAsync<StockRebuildResult>("api/regeneration/stock" + new Query().Add("resetsUnmovedPrices", resetsUnmovedPrices), ct);

    public Task<RegenerationResult> RegenerateBillEntriesAsync(DocumentSelection request, CancellationToken ct = default) =>
        api.PostAsync<RegenerationResult>("api/regeneration/bill-entries", ct, request);

    public Task<RegenerationResult> RegenerateVoucherEntriesAsync(DocumentSelection request, CancellationToken ct = default) =>
        api.PostAsync<RegenerationResult>("api/regeneration/voucher-entries", ct, request);

    public Task<RegenerationResult> RegenerateChequeEntriesAsync(DocumentSelection request, CancellationToken ct = default) =>
        api.PostAsync<RegenerationResult>("api/regeneration/cheque-entries", ct, request);

    public Task<BillRepricingResult> RepriceBillsAsync(BillRepricingRequest request, CancellationToken ct = default) =>
        api.PostAsync<BillRepricingResult>("api/regeneration/bill-prices", ct, request);
}
