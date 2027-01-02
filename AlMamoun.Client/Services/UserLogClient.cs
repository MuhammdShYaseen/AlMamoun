using AlMamoun.Contracts.DTOs.Security;

namespace AlMamoun.Client.Services;

internal sealed class UserLogClient(AlMamounConnection api) : IUserLogService
{
    public Task<PagedResult<UserLogRow>> GetListAsync(UserLogFilter filter, int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        api.GetAsync<PagedResult<UserLogRow>>("api/user-logs" + new Query().Add(filter).Add("page", page).Add("pageSize", pageSize), ct);

    public Task<IReadOnlyList<UserLogRow>> GetHistoryAsync(Guid recordId, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<UserLogRow>>($"api/user-logs/records/{recordId}", ct);

    public Task<int> ClearAsync(UserLogClearRequest request, CancellationToken ct = default) =>
        api.PostAsync<int>("api/user-logs/clear", ct, request);
}
