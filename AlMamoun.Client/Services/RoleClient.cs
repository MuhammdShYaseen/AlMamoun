using AlMamoun.Contracts.DTOs.Security;

namespace AlMamoun.Client.Services;

internal sealed class RoleClient(AlMamounConnection api) : IRoleService
{
    public Task<IReadOnlyList<RoleResponse>> GetAllAsync(CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<RoleResponse>>("api/roles", ct);

    public Task<RoleDetails> GetAsync(Guid id, CancellationToken ct = default) => api.GetAsync<RoleDetails>($"api/roles/{id}", ct);

    public Task<Guid> CreateAsync(RoleRequest request, CancellationToken ct = default) => api.PostAsync<Guid>("api/roles", ct, request);

    public Task UpdateAsync(Guid id, RoleRequest request, CancellationToken ct = default) => api.PutAsync($"api/roles/{id}", ct, request);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/roles/{id}", ct);
}
