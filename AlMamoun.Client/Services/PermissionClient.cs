using AlMamoun.Contracts.DTOs.Security;

namespace AlMamoun.Client.Services;

internal sealed class PermissionClient(AlMamounConnection api) : IPermissionService
{
    public Task<MyPermissions> GetMineAsync(CancellationToken ct = default) => api.GetAsync<MyPermissions>("api/permissions", ct);

    public Task<UserPermissions> GetAsync(Guid id, CancellationToken ct = default) => api.GetAsync<UserPermissions>($"api/permissions/{id}", ct);

    public Task SetAsync(Guid id, IReadOnlyList<PermissionItem> items, CancellationToken ct = default) =>
        api.PutAsync($"api/permissions/{id}", ct, items);
}
