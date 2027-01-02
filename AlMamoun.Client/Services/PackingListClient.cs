using AlMamoun.Contracts.DTOs.Stores;

namespace AlMamoun.Client.Services;

internal sealed class PackingListClient(AlMamounConnection api) : IPackingListService
{
    public Task<PagedResult<PackingListSummary>> GetListAsync(Guid? billId = null, Guid? materialId = null, DateTime? from = null, DateTime? to = null,
        string? search = null, Guid? branchId = null, int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        api.GetAsync<PagedResult<PackingListSummary>>("api/packing-lists" + new Query().Add("billId", billId).Add("materialId", materialId).Add("from", from)
            .Add("to", to).Add("search", search).Add("branchId", branchId).Add("page", page).Add("pageSize", pageSize), ct);

    public Task<PackingListDetails> GetAsync(Guid id, CancellationToken ct = default) =>
        api.GetAsync<PackingListDetails>($"api/packing-lists/{id}", ct);

    public Task<Guid> CreateAsync(PackingListRequest request, CancellationToken ct = default) =>
        api.PostAsync<Guid>("api/packing-lists", ct, request);

    public Task UpdateAsync(Guid id, PackingListRequest request, CancellationToken ct = default) =>
        api.PutAsync($"api/packing-lists/{id}", ct, request);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/packing-lists/{id}", ct);
}
