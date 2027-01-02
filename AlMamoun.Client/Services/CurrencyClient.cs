using AlMamoun.Contracts.DTOs.Currencies;

namespace AlMamoun.Client.Services;

internal sealed class CurrencyClient(AlMamounConnection api) : ICurrencyService
{
    public Task<IReadOnlyList<CurrencyResponse>> GetAllAsync(CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<CurrencyResponse>>("api/currencies", ct);

    public Task<Guid> CreateAsync(CurrencyRequest request, CancellationToken ct = default) => api.PostAsync<Guid>("api/currencies", ct, request);

    public Task UpdateAsync(Guid id, CurrencyRequest request, CancellationToken ct = default) => api.PutAsync($"api/currencies/{id}", ct, request);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/currencies/{id}", ct);

    public Task<IReadOnlyList<CurrencyRateResponse>> GetRatesAsync(Guid currencyId, DateTime? from = null, DateTime? to = null, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<CurrencyRateResponse>>($"api/currencies/{currencyId}/rates" + new Query().Add("from", from).Add("to", to), ct);

    public Task<decimal> GetRateAsync(Guid currencyId, DateTime? date = null, CancellationToken ct = default) =>
        api.GetAsync<decimal>($"api/currencies/{currencyId}/rate" + new Query().Add("date", date), ct);

    public Task SetRateAsync(Guid currencyId, DateTime date, decimal rate, bool overwrite = false, CancellationToken ct = default) =>
        api.PostAsync($"api/currencies/{currencyId}/rates" + new Query().Add("date", date).Add("rate", rate).Add("overwrite", overwrite), ct);

    public Task DeleteRateAsync(Guid currencyId, Guid rateId, CancellationToken ct = default) =>
        api.DeleteAsync($"api/currencies/{currencyId}/rates/{rateId}", ct);

    public Task<int> GenerateRatesAsync(GenerateRatesRequest request, CancellationToken ct = default) =>
        api.PostAsync<int>("api/currencies/rates/generate", ct, request);
}
