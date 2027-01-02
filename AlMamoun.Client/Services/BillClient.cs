using AlMamoun.Contracts.DTOs.Security;
using AlMamoun.Contracts.DTOs.Bills;

namespace AlMamoun.Client.Services;

internal sealed class BillClient(AlMamounConnection api) : IBillService
{
    public Task<BillResponse> GetAsync(Guid id, CancellationToken ct = default) => api.GetAsync<BillResponse>($"api/bills/{id}", ct);

    public Task<PagedResult<BillSummary>> GetListAsync(
        Guid? billTypeId = null, Guid? customerId = null, DateTime? from = null, DateTime? to = null, bool? isPosted = null,
        Guid? branchId = null, int? number = null, string? notes = null, Guid? conditionId = null, bool? isRelated = null, int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        api.GetAsync<PagedResult<BillSummary>>("api/bills" + new Query().Add("billTypeId", billTypeId).Add("customerId", customerId).Add("from", from)
            .Add("to", to).Add("isPosted", isPosted).Add("branchId", branchId).Add("number", number).Add("notes", notes).Add("conditionId", conditionId)
            .Add("isRelated", isRelated).Add("page", page).Add("pageSize", pageSize), ct);

    public Task<SaveResult> CreateAsync(BillRequest request, CancellationToken ct = default) => api.PostAsync<SaveResult>("api/bills", ct, request);

    public Task<SaveResult> UpdateAsync(Guid id, BillRequest request, CancellationToken ct = default) =>
        api.PutAsync<SaveResult>($"api/bills/{id}", ct, request);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/bills/{id}", ct);

    public Task<SaveResult> PostAsync(Guid id, CancellationToken ct = default) => api.PostAsync<SaveResult>($"api/bills/{id}/post", ct);

    public Task<SaveResult> UnpostAsync(Guid id, CancellationToken ct = default) => api.PostAsync<SaveResult>($"api/bills/{id}/unpost", ct);

    public Task<SaveResult> GenerateEntryAsync(Guid id, CancellationToken ct = default) => api.PostAsync<SaveResult>($"api/bills/{id}/entry", ct);

    public Task DeleteEntryAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/bills/{id}/entry", ct);

    public Task UpdateNotesAsync(Guid id, BillNotesRequest request, CancellationToken ct = default) =>
        api.PutAsync($"api/bills/{id}/notes", ct, request);

    public Task<IReadOnlyList<BillSummary>> GetRelatedAsync(Guid id, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<BillSummary>>($"api/bills/{id}/related", ct);

    public Task RelateAsync(Guid id, Guid relatedId, CancellationToken ct = default) => api.PostAsync($"api/bills/{id}/related/{relatedId}", ct);

    public Task UnrelateAsync(Guid id, Guid relatedId, CancellationToken ct = default) => api.DeleteAsync($"api/bills/{id}/related/{relatedId}", ct);

    public Task<int> SetSecurityAsync(DocumentSecurityRequest request, CancellationToken ct = default) =>
        api.PutAsync<int>("api/bills/security", ct, request);
}
