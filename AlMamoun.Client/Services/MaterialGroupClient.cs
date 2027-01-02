using AlMamoun.Contracts.DTOs.Materials;

namespace AlMamoun.Client.Services;

internal sealed class MaterialGroupClient(AlMamounConnection api) : IMaterialGroupService
{
    public Task<IReadOnlyList<MaterialGroupResponse>> GetAllAsync(CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<MaterialGroupResponse>>("api/material-groups", ct);

    public Task<MaterialGroupDetails> GetAsync(Guid id, CancellationToken ct = default) =>
        api.GetAsync<MaterialGroupDetails>($"api/material-groups/{id}", ct);

    public Task<Guid> CreateAsync(MaterialGroupRequest request, CancellationToken ct = default) =>
        api.PostAsync<Guid>("api/material-groups", ct, request);

    public Task UpdateAsync(Guid id, MaterialGroupRequest request, CancellationToken ct = default) =>
        api.PutAsync($"api/material-groups/{id}", ct, request);

    public Task MoveAsync(Guid id, Guid newParentId, CancellationToken ct = default) =>
        api.PostAsync($"api/material-groups/{id}/move" + new Query().Add("newParentId", newParentId), ct);

    public Task<int> ApplyAccountsAsync(Guid id, bool toMaterials = true, bool toGroups = false, CancellationToken ct = default) =>
        api.PostAsync<int>($"api/material-groups/{id}/apply-accounts" + new Query().Add("toMaterials", toMaterials).Add("toGroups", toGroups), ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/material-groups/{id}", ct);
}
