using AlMamoun.Contracts.DTOs.Messaging;

namespace AlMamoun.Client.Services;

internal sealed class MessageClient(AlMamounConnection api) : IMessageService
{
    public Task<IReadOnlyList<MessageUser>> GetUsersAsync(CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<MessageUser>>("api/messages/users", ct);

    public Task<PagedResult<MessageRow>> GetInboxAsync(bool useView = true, int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        api.GetAsync<PagedResult<MessageRow>>("api/messages/inbox" + new Query().Add("useView", useView).Add("page", page).Add("pageSize", pageSize), ct);

    public Task<PagedResult<MessageRow>> GetDeletedAsync(int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        api.GetAsync<PagedResult<MessageRow>>("api/messages/deleted" + new Query().Add("page", page).Add("pageSize", pageSize), ct);

    public Task<PagedResult<SentMessageRow>> GetSentAsync(int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        api.GetAsync<PagedResult<SentMessageRow>>("api/messages/sent" + new Query().Add("page", page).Add("pageSize", pageSize), ct);

    public Task<MessageDetails> GetAsync(Guid id, CancellationToken ct = default) => api.GetAsync<MessageDetails>($"api/messages/{id}", ct);

    public Task<int> GetUnreadCountAsync(CancellationToken ct = default) => api.GetAsync<int>("api/messages/unread-count", ct);

    public Task<Guid> SendAsync(MessageSendRequest request, CancellationToken ct = default) => api.PostAsync<Guid>("api/messages", ct, request);

    public Task<Guid> ReplyAsync(Guid id, MessageReplyRequest request, CancellationToken ct = default) =>
        api.PostAsync<Guid>($"api/messages/{id}/reply", ct, request);

    public Task<Guid> ForwardAsync(Guid id, MessageForwardRequest request, CancellationToken ct = default) =>
        api.PostAsync<Guid>($"api/messages/{id}/forward", ct, request);

    public Task UpdateAsync(Guid id, MessageUpdateRequest request, CancellationToken ct = default) => api.PutAsync($"api/messages/{id}", ct, request);

    public Task SetSentFlagAsync(Guid id, int flag, CancellationToken ct = default) =>
        api.PutAsync($"api/messages/sent/{id}/flag" + new Query().Add("flag", flag), ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/messages/{id}", ct);

    public Task RestoreAsync(Guid id, CancellationToken ct = default) => api.PostAsync($"api/messages/{id}/restore", ct);

    public Task<int> EmptyDeletedAsync(CancellationToken ct = default) => api.DeleteAsync<int>("api/messages/deleted", ct);

    public Task<MessageViewSettings> GetViewAsync(CancellationToken ct = default) => api.GetAsync<MessageViewSettings>("api/messages/view", ct);

    public Task SetViewAsync(MessageViewSettings settings, CancellationToken ct = default) => api.PutAsync("api/messages/view", ct, settings);

    public Task<PagedResult<OldMessageRow>> GetOldAsync(bool? isRead = null, int? priority = null, int? type = null, int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        api.GetAsync<PagedResult<OldMessageRow>>("api/messages/old" + new Query().Add("isRead", isRead).Add("priority", priority).Add("type", type)
            .Add("page", page).Add("pageSize", pageSize), ct);
}
