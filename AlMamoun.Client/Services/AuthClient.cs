using AlMamoun.Contracts.DTOs.Security;

namespace AlMamoun.Client.Services;

internal sealed class AuthClient(AlMamounConnection api) : IAuthService
{
    public Task<SessionResponse> GetSessionAsync(CancellationToken ct = default) => api.GetAsync<SessionResponse>("api/auth", ct);

    public Task<SignedInUser> CreateFirstAdminAsync(FirstAdminRequest request, CancellationToken ct = default) =>
        api.PostAsync<SignedInUser>("api/auth/first-admin", ct, request);

    public Task<SignedInUser> LoginAsync(LoginRequest request, CancellationToken ct = default) =>
        api.PostAsync<SignedInUser>("api/auth/login", ct, request);

    public Task LogoutAsync(CancellationToken ct = default) => api.PostAsync("api/auth/logout", ct);

    public Task ChangePasswordAsync(ChangePasswordRequest request, CancellationToken ct = default) => api.PostAsync("api/auth/password", ct, request);
}
