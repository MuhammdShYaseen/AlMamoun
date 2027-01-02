using AlMamoun.Contracts.DTOs.Bills;

namespace AlMamoun.Client.Services;

internal sealed class AssemblyBillClient(AlMamounConnection api) : IAssemblyBillService
{
    public Task<PagedResult<AssemblyBillSummary>> GetListAsync(Guid? typeId = null, Guid? materialId = null, Guid? customerId = null,
        DateTime? from = null, DateTime? to = null, bool? isPosted = null, Guid? branchId = null, int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        api.GetAsync<PagedResult<AssemblyBillSummary>>("api/assembly-bills" + new Query().Add("typeId", typeId).Add("materialId", materialId)
            .Add("customerId", customerId).Add("from", from).Add("to", to).Add("isPosted", isPosted).Add("branchId", branchId).Add("page", page)
            .Add("pageSize", pageSize), ct);

    public Task<AssemblyBillResponse> GetAsync(Guid id, CancellationToken ct = default) =>
        api.GetAsync<AssemblyBillResponse>($"api/assembly-bills/{id}", ct);

    public Task<SaveResult> CreateAsync(AssemblyBillRequest request, CancellationToken ct = default) =>
        api.PostAsync<SaveResult>("api/assembly-bills", ct, request);

    public Task<SaveResult> UpdateAsync(Guid id, AssemblyBillRequest request, CancellationToken ct = default) =>
        api.PutAsync<SaveResult>($"api/assembly-bills/{id}", ct, request);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/assembly-bills/{id}", ct);

    public Task<SaveResult> PostAsync(Guid id, CancellationToken ct = default) => api.PostAsync<SaveResult>($"api/assembly-bills/{id}/post", ct);

    public Task<SaveResult> UnpostAsync(Guid id, CancellationToken ct = default) => api.PostAsync<SaveResult>($"api/assembly-bills/{id}/unpost", ct);

    public Task<SaveResult> GenerateEntriesAsync(Guid id, CancellationToken ct = default) =>
        api.PostAsync<SaveResult>($"api/assembly-bills/{id}/entries", ct);
}
