using AlMamoun.Contracts.DTOs.Stores;

namespace AlMamoun.Client.Services;

internal sealed class ExpiryDateClient(AlMamounConnection api) : IExpiryDateService
{
    public Task<IReadOnlyList<ExpirySuggestion>> SuggestAsync(Guid materialId, Guid storeId, decimal? quantity = null, DateTime? date = null, bool includeExpired = false, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<ExpirySuggestion>>("api/expiry-dates/suggest" + new Query().Add("materialId", materialId).Add("storeId", storeId)
            .Add("quantity", quantity).Add("date", date).Add("includeExpired", includeExpired), ct);

    public Task<IReadOnlyList<ExpiryRow>> GetListAsync(ExpiryFilter filter, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<ExpiryRow>>("api/expiry-dates" + new Query().Add(filter), ct);

    public Task<IReadOnlyList<ExpiryRow>> GetAlertsAsync(int? days = null, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<ExpiryRow>>("api/expiry-dates/alerts" + new Query().Add("days", days), ct);

    public Task<IReadOnlyList<ExpiryPeriodRow>> GetByPeriodAsync(ExpiryFilter filter, ExpiryPeriod period = ExpiryPeriod.Month, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<ExpiryPeriodRow>>("api/expiry-dates/by-period" + new Query().Add(filter).Add("period", period), ct);

    public Task<AssignExpiryResult> AssignMissingAsync(AssignExpiryRequest request, CancellationToken ct = default) =>
        api.PostAsync<AssignExpiryResult>("api/expiry-dates/assign-missing", ct, request);
}
