using AlMamoun.Contracts.DTOs.Stores;

namespace AlMamoun.Client.Services;

internal sealed class StoreTransferTypeClient(AlMamounConnection api) : IStoreTransferTypeService
{
    public Task<IReadOnlyList<StoreTransferTypeResponse>> GetAllAsync(CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<StoreTransferTypeResponse>>("api/store-transfer-types", ct);

    public Task<StoreTransferTypeDetails> GetAsync(Guid id, CancellationToken ct = default) =>
        api.GetAsync<StoreTransferTypeDetails>($"api/store-transfer-types/{id}", ct);

    public Task<Guid> CreateAsync(StoreTransferTypeRequest request, CancellationToken ct = default) =>
        api.PostAsync<Guid>("api/store-transfer-types", ct, request);

    public Task UpdateAsync(Guid id, StoreTransferTypeRequest request, CancellationToken ct = default) =>
        api.PutAsync($"api/store-transfer-types/{id}", ct, request);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/store-transfer-types/{id}", ct);
}
