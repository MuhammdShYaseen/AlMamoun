using AlMamoun.Contracts.DTOs.Settings;

namespace AlMamoun.Client.Services;

internal sealed class TypeGroupClient(AlMamounConnection api) : ITypeGroupService
{
    public Task<IReadOnlyList<TypeGroupResponse>> GetAllAsync(CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<TypeGroupResponse>>("api/type-groups", ct);

    public Task<TypeGroupResponse> GetAsync(Guid id, CancellationToken ct = default) => api.GetAsync<TypeGroupResponse>($"api/type-groups/{id}", ct);

    public Task<Guid> CreateAsync(TypeGroupRequest request, CancellationToken ct = default) => api.PostAsync<Guid>("api/type-groups", ct, request);

    public Task UpdateAsync(Guid id, TypeGroupRequest request, CancellationToken ct = default) => api.PutAsync($"api/type-groups/{id}", ct, request);

    public Task MoveAsync(Guid id, Guid newParentId, CancellationToken ct = default) =>
        api.PostAsync($"api/type-groups/{id}/move" + new Query().Add("newParentId", newParentId), ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/type-groups/{id}", ct);
}
