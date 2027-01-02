using AlMamoun.Contracts.DTOs.Accounts;

namespace AlMamoun.Client.Services;

internal sealed class AccountReconciliationClient(AlMamounConnection api) : IAccountReconciliationService
{
    public Task<IReadOnlyList<ReconciliationResponse>> GetListAsync(ReconciliationFilter filter, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<ReconciliationResponse>>("api/account-reconciliations" + new Query().Add(filter), ct);

    public Task<ReconciliationResponse> GetAsync(Guid id, CancellationToken ct = default) =>
        api.GetAsync<ReconciliationResponse>($"api/account-reconciliations/{id}", ct);

    public Task<IReadOnlyList<ReconciliationStatusRow>> GetStatusAsync(ReconciliationStatusFilter filter, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<ReconciliationStatusRow>>("api/account-reconciliations/status" + new Query().Add(filter), ct);

    public Task<Guid> CreateAsync(ReconciliationRequest request, CancellationToken ct = default) =>
        api.PostAsync<Guid>("api/account-reconciliations", ct, request);

    public Task UpdateAsync(Guid id, ReconciliationUpdateRequest request, CancellationToken ct = default) =>
        api.PutAsync($"api/account-reconciliations/{id}", ct, request);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/account-reconciliations/{id}", ct);
}
