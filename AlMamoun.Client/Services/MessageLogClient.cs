using AlMamoun.Contracts.DTOs.Messaging;

namespace AlMamoun.Client.Services;

internal sealed class MessageLogClient(AlMamounConnection api) : IMessageLogService
{
    public Task<PagedResult<MessageLogRow>> GetListAsync(MessageLogFilter filter, int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        api.GetAsync<PagedResult<MessageLogRow>>("api/message-logs" + new Query().Add(filter).Add("page", page).Add("pageSize", pageSize), ct);

    public Task<PagedResult<MessageDeletionRow>> GetDeletionsAsync(
        DateTime? from = null, DateTime? to = null, Guid? userId = null, int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        api.GetAsync<PagedResult<MessageDeletionRow>>("api/message-logs/deletions" + new Query().Add("from", from).Add("to", to).Add("userId", userId)
            .Add("page", page).Add("pageSize", pageSize), ct);

    public Task<int> ClearAsync(MessageLogClearRequest request, CancellationToken ct = default) =>
        api.PostAsync<int>("api/message-logs/clear", ct, request);
}
