using AlMamoun.Contracts.DTOs.Payments;

namespace AlMamoun.Client.Services;

internal sealed class DueBillClient(AlMamounConnection api) : IDueBillService
{
    public Task<IReadOnlyList<DueBillRow>> GetListAsync(DueBillFilter filter, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<DueBillRow>>("api/due-bills" + new Query().Add(filter), ct);

    public Task<IReadOnlyList<DueBillGroup>> GetSummaryAsync(DueBillFilter filter, DueBillGrouping groupBy, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<DueBillGroup>>("api/due-bills/summary" + new Query().Add(filter).Add("groupBy", groupBy), ct);

    public Task<IReadOnlyList<DueBillRow>> GetAlertsAsync(CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<DueBillRow>>("api/due-bills/alerts", ct);

    public Task<IReadOnlyList<DueAlertResponse>> GetAlertSettingsAsync(bool ofOrders = false, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<DueAlertResponse>>("api/due-bills/alerts/settings" + new Query().Add("ofOrders", ofOrders), ct);

    public Task SetAlertAsync(Guid billTypeId, DueAlertRequest request, CancellationToken ct = default) =>
        api.PutAsync($"api/due-bills/alerts/settings/{billTypeId}", ct, request);

    public Task<SaveResult> CreateOpeningAsync(OpeningDueRequest request, CancellationToken ct = default) =>
        api.PostAsync<SaveResult>("api/due-bills/opening", ct, request);

    public Task<SaveResult> UpdateOpeningAsync(Guid id, OpeningDueRequest request, CancellationToken ct = default) =>
        api.PutAsync<SaveResult>($"api/due-bills/opening/{id}", ct, request);

    public Task DeleteOpeningAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/due-bills/opening/{id}", ct);
}
