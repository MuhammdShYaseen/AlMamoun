using AlMamoun.Contracts.DTOs.Security;

namespace AlMamoun.Client.Services;

internal sealed class UserLimitClient(AlMamounConnection api) : IUserLimitService
{
    public Task<IReadOnlyList<EffectiveLimit>> GetMineAsync(CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<EffectiveLimit>>("api/user-limits", ct);

    public Task<UserLimits> GetAsync(Guid id, CancellationToken ct = default) => api.GetAsync<UserLimits>($"api/user-limits/{id}", ct);

    public Task SetAsync(Guid id, UserLimitsRequest request, CancellationToken ct = default) => api.PutAsync($"api/user-limits/{id}", ct, request);
}
