using AlMamoun.Contracts.DTOs.Materials;

namespace AlMamoun.Client.Services;

internal sealed class AlternativeMaterialClient(AlMamounConnection api) : IAlternativeMaterialService
{
    public Task<IReadOnlyList<AlternativeMaterialsResponse>> GetAllAsync(CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<AlternativeMaterialsResponse>>("api/alternative-materials", ct);

    public Task<AlternativeMaterialsDetails> GetAsync(Guid id, CancellationToken ct = default) =>
        api.GetAsync<AlternativeMaterialsDetails>($"api/alternative-materials/{id}", ct);

    public Task<IReadOnlyList<AlternativeMaterialResponse>> GetAlternativesAsync(Guid materialId, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<AlternativeMaterialResponse>>($"api/alternative-materials/of-material/{materialId}", ct);

    public Task<Guid> CreateAsync(AlternativeMaterialsRequest request, CancellationToken ct = default) =>
        api.PostAsync<Guid>("api/alternative-materials", ct, request);

    public Task UpdateAsync(Guid id, AlternativeMaterialsRequest request, CancellationToken ct = default) =>
        api.PutAsync($"api/alternative-materials/{id}", ct, request);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/alternative-materials/{id}", ct);
}
