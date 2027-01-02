using AlMamoun.Contracts.DTOs.Cheques;

namespace AlMamoun.Client.Services;

internal sealed class ChequeClient(AlMamounConnection api) : IChequeService
{
    public Task<ChequeResponse> GetAsync(Guid id, CancellationToken ct = default) => api.GetAsync<ChequeResponse>($"api/cheques/{id}", ct);

    public Task<PagedResult<ChequeSummary>> GetListAsync(
        ChequeDirection? direction = null, ChequeState? state = null, Guid? accountId = null, DateTime? dueFrom = null,
        DateTime? dueTo = null, Guid? branchId = null, Guid? typeId = null, Guid? billId = null, string? search = null, int page = 1, int pageSize = 100,
        CancellationToken ct = default) =>
        api.GetAsync<PagedResult<ChequeSummary>>("api/cheques" + new Query().Add("direction", direction).Add("state", state).Add("accountId", accountId)
            .Add("dueFrom", dueFrom).Add("dueTo", dueTo).Add("branchId", branchId).Add("typeId", typeId).Add("billId", billId).Add("search", search)
            .Add("page", page).Add("pageSize", pageSize), ct);

    public Task<SaveResult> CreateAsync(ChequeRequest request, CancellationToken ct = default) =>
        api.PostAsync<SaveResult>("api/cheques", ct, request);

    public Task<SaveResult> UpdateAsync(Guid id, ChequeUpdateRequest request, CancellationToken ct = default) =>
        api.PutAsync<SaveResult>($"api/cheques/{id}", ct, request);

    public Task<SaveResult> ExecuteAsync(Guid id, ChequeOperationRequest request, CancellationToken ct = default) =>
        api.PostAsync<SaveResult>($"api/cheques/{id}/operations", ct, request);

    public Task CancelLastOperationAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/cheques/{id}/operations/last", ct);

    public Task<SaveResult> GenerateOperationEntryAsync(Guid id, int number, ChequeOperationEntryRequest request, CancellationToken ct = default) =>
        api.PostAsync<SaveResult>($"api/cheques/{id}/operations/{Query.Escape(number)}/entry", ct, request);

    public Task DeleteOperationEntryAsync(Guid id, int number, CancellationToken ct = default) =>
        api.DeleteAsync($"api/cheques/{id}/operations/{Query.Escape(number)}/entry", ct);

    public Task<int> SetSecurityAsync(ChequeSecurityRequest request, CancellationToken ct = default) =>
        api.PutAsync<int>("api/cheques/security", ct, request);

    public Task<SaveResult> GenerateEntryAsync(Guid id, CancellationToken ct = default) => api.PostAsync<SaveResult>($"api/cheques/{id}/entry", ct);

    public Task DeleteEntryAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/cheques/{id}/entry", ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/cheques/{id}", ct);
}
