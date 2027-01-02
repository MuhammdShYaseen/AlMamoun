using AlMamoun.Contracts.DTOs.Security;

namespace AlMamoun.Client.Services;

internal sealed class UserClient(AlMamounConnection api) : IUserService
{
    public Task<IReadOnlyList<UserResponse>> GetAllAsync(UserFilter filter, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<UserResponse>>("api/users" + new Query().Add(filter), ct);

    public Task<UserDetails> GetAsync(Guid id, CancellationToken ct = default) => api.GetAsync<UserDetails>($"api/users/{id}", ct);

    public Task<Guid> CreateAsync(UserRequest request, CancellationToken ct = default) => api.PostAsync<Guid>("api/users", ct, request);

    public Task UpdateAsync(Guid id, UserRequest request, CancellationToken ct = default) => api.PutAsync($"api/users/{id}", ct, request);

    public Task SetPasswordAsync(Guid id, SetPasswordRequest request, CancellationToken ct = default) =>
        api.PutAsync($"api/users/{id}/password", ct, request);

    public Task StopAsync(Guid id, CancellationToken ct = default) => api.PostAsync($"api/users/{id}/stop", ct);

    public Task ResumeAsync(Guid id, CancellationToken ct = default) => api.PostAsync($"api/users/{id}/resume", ct);

    public Task CopyAsync(Guid id, CopyUserRequest request, CancellationToken ct = default) => api.PostAsync($"api/users/{id}/copy", ct, request);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/users/{id}", ct);
}
