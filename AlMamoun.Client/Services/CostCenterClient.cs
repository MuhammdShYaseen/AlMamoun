using AlMamoun.Contracts.DTOs.CostCenters;

namespace AlMamoun.Client.Services;

internal sealed class CostCenterClient(AlMamounConnection api) : ICostCenterService
{
    public Task<IReadOnlyList<CostCenterResponse>> GetAllAsync(CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<CostCenterResponse>>("api/cost-centers", ct);

    public Task<CostCenterDetails> GetAsync(Guid id, CancellationToken ct = default) => api.GetAsync<CostCenterDetails>($"api/cost-centers/{id}", ct);

    public Task<Guid> CreateAsync(CostCenterRequest request, CancellationToken ct = default) => api.PostAsync<Guid>("api/cost-centers", ct, request);

    public Task UpdateAsync(Guid id, CostCenterRequest request, CancellationToken ct = default) =>
        api.PutAsync($"api/cost-centers/{id}", ct, request);

    public Task MoveAsync(Guid id, Guid newParentId, CancellationToken ct = default) =>
        api.PostAsync($"api/cost-centers/{id}/move" + new Query().Add("newParentId", newParentId), ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/cost-centers/{id}", ct);
}
