using AlMamoun.Contracts.DTOs.Reports;

namespace AlMamoun.Client.Services;

internal sealed class ExchangeDifferenceClient(AlMamounConnection api) : IExchangeDifferenceService
{
    public Task<IReadOnlyList<ExchangeDifferenceRow>> GetAsync(ExchangeDifferenceFilter filter, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<ExchangeDifferenceRow>>("api/exchange-differences" + new Query().Add(filter), ct);

    public Task<SaveResult> CreateEntryAsync(ExchangeDifferenceEntryRequest request, CancellationToken ct = default) =>
        api.PostAsync<SaveResult>("api/exchange-differences/entry", ct, request);
}
