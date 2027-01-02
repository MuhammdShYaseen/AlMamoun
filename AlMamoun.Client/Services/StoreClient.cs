using AlMamoun.Contracts.DTOs.Stores;

namespace AlMamoun.Client.Services;

internal sealed class StoreClient(AlMamounConnection api) : IStoreService
{
    public Task<IReadOnlyList<StoreResponse>> GetAllAsync(CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<StoreResponse>>("api/stores", ct);

    public Task<StoreDetails> GetAsync(Guid id, CancellationToken ct = default) => api.GetAsync<StoreDetails>($"api/stores/{id}", ct);

    public Task<Guid> CreateAsync(StoreRequest request, CancellationToken ct = default) => api.PostAsync<Guid>("api/stores", ct, request);

    public Task UpdateAsync(Guid id, StoreRequest request, CancellationToken ct = default) => api.PutAsync($"api/stores/{id}", ct, request);

    public Task MoveAsync(Guid id, Guid newParentId, CancellationToken ct = default) =>
        api.PostAsync($"api/stores/{id}/move" + new Query().Add("newParentId", newParentId), ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/stores/{id}", ct);
}
