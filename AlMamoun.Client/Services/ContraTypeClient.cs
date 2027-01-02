using AlMamoun.Contracts.DTOs.Files;

namespace AlMamoun.Client.Services;

internal sealed class ContraTypeClient(AlMamounConnection api) : IContraTypeService
{
    public Task<IReadOnlyList<ContraTypeCardResponse>> GetAllAsync(CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<ContraTypeCardResponse>>("api/contra-types", ct);

    public Task<ContraTypeCardResponse> GetAsync(Guid id, CancellationToken ct = default) =>
        api.GetAsync<ContraTypeCardResponse>($"api/contra-types/{id}", ct);

    public Task<Guid> CreateAsync(ContraTypeCardRequest request, CancellationToken ct = default) =>
        api.PostAsync<Guid>("api/contra-types", ct, request);

    public Task UpdateAsync(Guid id, ContraTypeCardRequest request, CancellationToken ct = default) =>
        api.PutAsync($"api/contra-types/{id}", ct, request);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/contra-types/{id}", ct);
}
