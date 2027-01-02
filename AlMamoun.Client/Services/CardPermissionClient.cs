using AlMamoun.Contracts.DTOs.Security;

namespace AlMamoun.Client.Services;

internal sealed class CardPermissionClient(AlMamounConnection api) : ICardPermissionService
{
    public Task<PagedResult<CardPermissionResponse>> GetAsync(
        Guid userId, BranchCardKind kind, bool? allowed = null, int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        api.GetAsync<PagedResult<CardPermissionResponse>>($"api/card-permissions/{userId}" + new Query().Add("kind", kind).Add("allowed", allowed)
            .Add("page", page).Add("pageSize", pageSize), ct);

    public Task SetAsync(Guid userId, CardPermissionsRequest request, CancellationToken ct = default) =>
        api.PutAsync($"api/card-permissions/{userId}", ct, request);
}
