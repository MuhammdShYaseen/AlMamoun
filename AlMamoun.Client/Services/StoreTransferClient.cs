using AlMamoun.Contracts.DTOs.Stores;

namespace AlMamoun.Client.Services;

internal sealed class StoreTransferClient(AlMamounConnection api) : IStoreTransferService
{
    public Task<PagedResult<StoreTransferSummary>> GetListAsync(Guid? typeId = null, Guid? storeId = null, Guid? materialId = null,
        DateTime? from = null, DateTime? to = null, bool? isPosted = null, Guid? branchId = null, int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        api.GetAsync<PagedResult<StoreTransferSummary>>("api/store-transfers" + new Query().Add("typeId", typeId).Add("storeId", storeId)
            .Add("materialId", materialId).Add("from", from).Add("to", to).Add("isPosted", isPosted).Add("branchId", branchId).Add("page", page)
            .Add("pageSize", pageSize), ct);

    public Task<StoreTransferResponse> GetAsync(Guid id, CancellationToken ct = default) =>
        api.GetAsync<StoreTransferResponse>($"api/store-transfers/{id}", ct);

    public Task<SaveResult> CreateAsync(StoreTransferRequest request, CancellationToken ct = default) =>
        api.PostAsync<SaveResult>("api/store-transfers", ct, request);

    public Task<SaveResult> UpdateAsync(Guid id, StoreTransferRequest request, CancellationToken ct = default) =>
        api.PutAsync<SaveResult>($"api/store-transfers/{id}", ct, request);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/store-transfers/{id}", ct);

    public Task<SaveResult> PostAsync(Guid id, CancellationToken ct = default) => api.PostAsync<SaveResult>($"api/store-transfers/{id}/post", ct);

    public Task<SaveResult> UnpostAsync(Guid id, CancellationToken ct = default) => api.PostAsync<SaveResult>($"api/store-transfers/{id}/unpost", ct);

    public Task<SaveResult> GenerateEntryAsync(Guid id, CancellationToken ct = default) =>
        api.PostAsync<SaveResult>($"api/store-transfers/{id}/entry", ct);
}
