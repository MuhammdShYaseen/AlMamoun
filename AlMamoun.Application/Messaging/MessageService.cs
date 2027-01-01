using AlMamoun.Contracts.DTOs.Messaging;
using AlMamoun.Domain.Messaging;
using AlMamoun.Domain.Security;

namespace AlMamoun.Application.Messaging;

/// <summary>المراسلات بين المستخدمين. المصدر: prcGetReceivedMessages و vwReceivedUserMessageDetails و prcListUserMessage.</summary>
public sealed class MessageService(
    IRepository<SentMessage> sent,
    IRepository<ReceivedMessage> received,
    IRepository<MessageLog> logs,
    IRepository<MessageView> views,
    IRepository<Message> oldMessages,
    IRepository<MessageRecipient> oldRecipients,
    IRepository<User> users,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : IMessageService
{
    // ── القراءة ──────────────────────────────────────────────────────────────

    public async Task<IReadOnlyList<MessageUser>> GetUsersAsync(CancellationToken ct = default) =>
        [.. (await users.Query().AsNoTracking().Where(u => u.Type == User.UserType).OrderBy(u => u.LoginName).ToListAsync(ct))
            .Select(u => new MessageUser(u.Id, u.LoginName))];

    public async Task<PagedResult<MessageRow>> GetInboxAsync(bool useView = true, int page = 1, int pageSize = 100, CancellationToken ct = default)
    {
        var userId = currentUser.UserId;
        var view = useView ? await views.Query().AsNoTracking().FirstOrDefaultAsync(v => v.UserId == userId, ct) : null;
        var query = Mine(userId).Where(m => !m.Received.IsDeleted);
        if (view is not null)
            query = Apply(query, view);
        return await ToPageAsync(Sort(query, view?.Order ?? (MessageSort.SendTime, true)), page, pageSize, ct);
    }

    public Task<PagedResult<MessageRow>> GetDeletedAsync(int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        ToPageAsync(Mine(currentUser.UserId).Where(m => m.Received.IsDeleted).OrderByDescending(m => m.Received.DeleteTime).ThenBy(m => m.Received.Id), page, pageSize, ct);

    public async Task<PagedResult<SentMessageRow>> GetSentAsync(int page = 1, int pageSize = 100, CancellationToken ct = default)
    {
        var userId = currentUser.UserId;
        var found = await sent.Query().AsNoTracking().Where(s => s.SenderUserId == userId).OrderByDescending(s => s.SendTime).ThenBy(s => s.Id).ToPagedAsync(page, pageSize, ct);
        var ids = found.Items.Select(s => s.Id).ToList();
        var copies = (await received.Query().AsNoTracking().Where(r => ids.Contains(r.ParentId)).ToListAsync(ct)).ToLookup(r => r.ParentId);
        var names = await NamesAsync(copies.SelectMany(g => g).Select(r => r.ReceiverId), ct);
        return new PagedResult<SentMessageRow>([.. found.Items.Select(s => new SentMessageRow(s.Id, s.Subject, s.Body, s.SendTime, s.ContentType, s.Priority, s.Flag,
            [.. copies[s.Id].Select(r => new MessageReceiver(r.ReceiverId, names.GetValueOrDefault(r.ReceiverId, ""), r.IsRead, r.IsReplied, r.IsForwarded,
                r.IsCompleted, DateOf(r.CompletionTime, r.IsCompleted))).OrderBy(r => r.Name)]))], found.TotalCount, found.Page, found.PageSize);
    }

    public async Task<MessageDetails> GetAsync(Guid id, CancellationToken ct = default)
    {
        var (copy, message) = await FindAsync(id, ct);
        var receiverIds = await received.Query().Where(r => r.ParentId == message.Id).Select(r => r.ReceiverId).ToListAsync(ct);
        var names = await NamesAsync([.. receiverIds, message.SenderUserId], ct);
        return new MessageDetails(ToRow(copy, message, names), message.Body,
            [.. receiverIds.Distinct().Select(r => new MessageUser(r, names.GetValueOrDefault(r, ""))).OrderBy(r => r.Name)],
            DateOf(copy.ReplyTime, copy.IsReplied), DateOf(copy.ForwardTime, copy.IsForwarded), DateOf(copy.CompletionTime, copy.IsCompleted));
    }

    public Task<int> GetUnreadCountAsync(CancellationToken ct = default)
    {
        var userId = currentUser.UserId;
        return received.Query().CountAsync(r => r.ReceiverId == userId && !r.IsRead && !r.IsDeleted, ct);
    }

    public async Task<PagedResult<OldMessageRow>> GetOldAsync(
        bool? isRead = null, int? priority = null, int? type = null, int page = 1, int pageSize = 100, CancellationToken ct = default)
    {
        var userId = currentUser.UserId;
        var found = await (
            from r in oldRecipients.Query().AsNoTracking()
            join m in oldMessages.Query().AsNoTracking() on r.MsgId equals m.Id
            where r.ReceiverId == userId && (isRead == null || (r.ReadStatus != 0) == isRead)
                && (priority == null || m.Priority == priority) && (type == null || m.Type == type)
            orderby m.SendDate descending, r.Id
            select new { Recipient = r, Message = m }).ToPagedAsync(page, pageSize, ct);
        var names = await NamesAsync(found.Items.Select(x => x.Message.Sender), ct);
        return new PagedResult<OldMessageRow>([.. found.Items.Select(x => new OldMessageRow(x.Recipient.Id, x.Message.Sender, names.GetValueOrDefault(x.Message.Sender, ""),
            x.Message.Title, x.Message.Body, x.Message.SendDate, x.Message.Priority, x.Message.Type, x.Recipient.ReadStatus != 0))], found.TotalCount, found.Page, found.PageSize);
    }

    private sealed class Pair
    {
        public required ReceivedMessage Received { get; init; }
        public required SentMessage Sent { get; init; }
    }

    private IQueryable<Pair> Mine(Guid userId) =>
        from r in received.Query().AsNoTracking()
        join s in sent.Query().AsNoTracking() on r.ParentId equals s.Id
        where r.ReceiverId == userId
        select new Pair { Received = r, Sent = s };

    private static IQueryable<Pair> Apply(IQueryable<Pair> query, MessageView view)
    {
        if (view.SenderUserId is var senderId && senderId != Guid.Empty)
            query = query.Where(m => m.Sent.SenderUserId == senderId);
        if (view.Days < MessageView.NoLimit)
        {
            var first = DateTime.Today.AddDays(-view.Days);
            query = query.Where(m => m.Sent.SendTime >= first);
        }
        if (IsLimited(view.Flags) && MessageView.ValuesOf(view.Flags, 1) is var flags)
            query = query.Where(m => flags.Contains(m.Received.Flag));
        if (IsLimited(view.SenderFlags) && MessageView.ValuesOf(view.SenderFlags, 1) is var senderFlags)
            query = query.Where(m => senderFlags.Contains(m.Sent.Flag));
        if (IsLimited(view.Priorities))
        {
            var priorities = MessageView.ValuesOf(view.Priorities, 1).Select(p => (MessagePriority)p).ToList();
            query = query.Where(m => priorities.Contains(m.Sent.Priority));
        }
        if (view.Kinds != MessageView.All)
        {
            var kinds = MessageView.ValuesOf(view.Kinds, 0);
            var simple = kinds.Where(k => k < (int)MessageKind.Task).Select(k => (MessageKind)k).ToList();
            var (done, open) = (kinds.Contains((int)MessageKindChoice.CompletedTask), kinds.Contains((int)MessageKindChoice.OpenTask));
            query = query.Where(m => simple.Contains(m.Sent.ContentType)
                || (m.Sent.ContentType >= MessageKind.Task && (m.Received.IsCompleted ? done : open)));
        }
        if (view.ReadStates != MessageView.All)
        {
            var states = MessageView.ValuesOf(view.ReadStates, 0);
            var (unread, read) = (states.Contains(0), states.Contains(1));
            query = query.Where(m => m.Received.IsRead ? read : unread);
        }
        if (view.Responses != MessageView.All)
        {
            var responses = MessageView.ValuesOf(view.Responses, 0);
            var (none, replied, forwarded) = (responses.Contains(0), responses.Contains(1), responses.Contains(2));
            query = query.Where(m => m.Received.IsReplied ? replied : m.Received.IsForwarded ? forwarded : none);
        }
        return query;

        static bool IsLimited(int mask) => mask is not (0 or MessageView.All);
    }

    private IQueryable<Pair> Sort(IQueryable<Pair> query, (MessageSort By, bool Descending) order)
    {
        var sorted = order.By switch
        {
            MessageSort.Subject => By(m => m.Sent.Subject),
            MessageSort.Sender => By(m => users.Query().Where(u => u.Id == m.Sent.SenderUserId).Select(u => u.LoginName).FirstOrDefault()),
            MessageSort.Priority => By(m => m.Sent.Priority),
            MessageSort.Kind => By(m => m.Sent.ContentType),
            MessageSort.ReadStatus => By(m => m.Received.IsRead),
            _ => By(m => m.Sent.SendTime)
        };
        return sorted.ThenByDescending(m => m.Sent.SendTime).ThenBy(m => m.Received.Id);

        IOrderedQueryable<Pair> By<TKey>(System.Linq.Expressions.Expression<Func<Pair, TKey>> key) =>
            order.Descending ? query.OrderByDescending(key) : query.OrderBy(key);
    }

    private async Task<PagedResult<MessageRow>> ToPageAsync(IQueryable<Pair> query, int page, int pageSize, CancellationToken ct)
    {
        var found = await query.ToPagedAsync(page, pageSize, ct);
        var names = await NamesAsync(found.Items.Select(m => m.Sent.SenderUserId), ct);
        return new PagedResult<MessageRow>([.. found.Items.Select(m => ToRow(m.Received, m.Sent, names))], found.TotalCount, found.Page, found.PageSize);
    }

    private static MessageRow ToRow(ReceivedMessage r, SentMessage s, Dictionary<Guid, string> names) => new(
        r.Id, s.SenderUserId, names.GetValueOrDefault(s.SenderUserId, ""), s.Subject, s.SendTime, s.ContentType, s.Priority, s.Flag, r.Flag,
        r.IsRead, r.IsReplied, r.IsForwarded, r.IsCompleted, DateOf(r.DeleteTime, r.IsDeleted));

    private static DateTime? DateOf(DateTime time, bool happened) => happened ? time : null;

    private Task<Dictionary<Guid, string>> NamesAsync(IEnumerable<Guid> ids, CancellationToken ct) => MessageNames.LoadAsync(users, ids, ct);

    // ── الإرسال ──────────────────────────────────────────────────────────────

    public Task<Guid> SendAsync(MessageSendRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(() => SendAsync(new SentMessage(currentUser.UserId, request.Subject, request.Body, request.Kind, request.Priority, request.Flag),
            request.ReceiverIds, ct), ct);

    public Task<Guid> ReplyAsync(Guid id, MessageReplyRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var (copy, original) = await FindAsync(id, ct);
            List<Guid> receivers = [original.SenderUserId];
            if (request.ToAll)
                receivers.AddRange((await received.Query().Where(r => r.ParentId == original.Id).Select(r => r.ReceiverId).ToListAsync(ct)).Where(r => r != currentUser.UserId));
            copy.MarkReplied(DateTime.Now);
            await LogAsync(MessageAction.Reply, id, ct);
            return await SendAsync(new SentMessage(currentUser.UserId, request.Subject ?? Prefixed(Messages.MessageReplySubject, original.Subject), request.Body,
                request.Kind, request.Priority), receivers, ct);
        }, ct);

    public Task<Guid> ForwardAsync(Guid id, MessageForwardRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var (copy, original) = await FindAsync(id, ct);
            copy.MarkForwarded(DateTime.Now);
            await LogAsync(MessageAction.Forward, id, ct);
            var body = string.IsNullOrWhiteSpace(request.Body) ? original.Body : $"{request.Body}\r\n\r\n{original.Body}";
            var kind = Enum.IsDefined(original.ContentType) ? original.ContentType : original.IsTask ? MessageKind.Task : MessageKind.Message;
            var priority = Enum.IsDefined(original.Priority) ? original.Priority : MessagePriority.Normal;
            return await SendAsync(new SentMessage(currentUser.UserId, request.Subject ?? Prefixed(Messages.MessageForwardSubject, original.Subject), body, kind, priority),
                request.ReceiverIds, ct);
        }, ct);

    private async Task<Guid> SendAsync(SentMessage message, IEnumerable<Guid> receiverIds, CancellationToken ct)
    {
        var wanted = receiverIds.ToHashSet();
        if (wanted.Count == 0)
            throw new DomainException("MessageReceivers", Messages.MessageReceiversRequired);
        if ((await users.LoadRequiredAsync(wanted, ct)).Values.Any(u => u.Type != User.UserType))
            throw RepositoryExtensions.NotFound<User>();
        await sent.AddAsync(message, ct);
        foreach (var receiverId in wanted)
        {
            var copy = new ReceivedMessage(message, receiverId);
            await received.AddAsync(copy, ct);
            await LogAsync(MessageAction.Send, copy.Id, ct);
        }
        return message.Id;
    }

    /// <summary>لا تتكرر البادئة في الرد على الرد.</summary>
    private static string Prefixed(string format, string subject)
    {
        var text = subject.StartsWith(string.Format(format, "").Trim(), StringComparison.CurrentCultureIgnoreCase) ? subject : string.Format(format, subject);
        return text.Length <= SentMessage.SubjectLength ? text : text[..SentMessage.SubjectLength];
    }

    // ── العمليات على الوارد ──────────────────────────────────────────────────

    public Task UpdateAsync(Guid id, MessageUpdateRequest request, CancellationToken ct = default) =>
        ChangeAsync(id, async (copy, message) =>
        {
            if (request.IsRead is { } isRead)
                copy.MarkRead(isRead);
            if (request.Flag is { } flag)
                copy.SetFlag(flag);
            if (request.IsCompleted is { } isCompleted && copy.Complete(message, isCompleted, DateTime.Now))
                await LogAsync(MessageAction.Complete, id, ct);
        }, ct);

    public Task SetSentFlagAsync(Guid id, int flag, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var message = await sent.GetRequiredAsync(id, ct);
            if (message.SenderUserId != currentUser.UserId)
                throw RepositoryExtensions.NotFound<SentMessage>();
            message.SetFlag(flag);
            return true;
        }, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        ChangeAsync(id, async (copy, _) =>
        {
            if (copy.Delete(DateTime.Now))
                await LogAsync(MessageAction.Delete, id, ct);
        }, ct);

    public Task RestoreAsync(Guid id, CancellationToken ct = default) =>
        ChangeAsync(id, async (copy, _) =>
        {
            if (copy.Restore())
                await LogAsync(MessageAction.Restore, id, ct);
        }, ct);

    public Task<int> EmptyDeletedAsync(CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var userId = currentUser.UserId;
            var old = await received.Query().Where(r => r.ReceiverId == userId && r.IsDeleted).ToListAsync(ct);
            if (old.Count == 0)
                return 0;
            received.RemoveRange(old);
            await LogAsync(MessageAction.EmptyDeleted, Guid.Empty, ct);
            return old.Count;
        }, ct);

    private Task ChangeAsync(Guid id, Func<ReceivedMessage, SentMessage, Task> change, CancellationToken ct) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var (copy, message) = await FindAsync(id, ct);
            await change(copy, message);
            return true;
        }, ct);

    /// <summary>رسالة غيره كأنها غير موجودة.</summary>
    private async Task<(ReceivedMessage Copy, SentMessage Message)> FindAsync(Guid id, CancellationToken ct)
    {
        var copy = await received.GetRequiredAsync(id, ct);
        if (copy.ReceiverId != currentUser.UserId)
            throw RepositoryExtensions.NotFound<ReceivedMessage>();
        return (copy, await sent.GetRequiredAsync(copy.ParentId, ct));
    }

    private Task LogAsync(MessageAction action, Guid messageId, CancellationToken ct) => logs.AddAsync(new MessageLog(currentUser.UserId, action, messageId), ct);

    // ── إعداد العرض ──────────────────────────────────────────────────────────

    public async Task<MessageViewSettings> GetViewAsync(CancellationToken ct = default)
    {
        var userId = currentUser.UserId;
        if (await views.Query().AsNoTracking().FirstOrDefaultAsync(v => v.UserId == userId, ct) is not { } view)
            return new MessageViewSettings();
        var states = MessageView.ValuesOf(view.ReadStates, 0);
        return new MessageViewSettings
        {
            SenderId = view.SenderUserId == Guid.Empty ? null : view.SenderUserId,
            Days = view.Days >= MessageView.NoLimit ? null : view.Days,
            Kinds = ListOf<MessageKindChoice>(view.Kinds, 0, false), Priorities = ListOf<MessagePriority>(view.Priorities, 1, true),
            Flags = FlagsOf(view.Flags), SenderFlags = FlagsOf(view.SenderFlags), Responses = ListOf<MessageResponse>(view.Responses, 0, false),
            IsRead = states.Contains(0) == states.Contains(1) ? null : states.Contains(1), SortBy = view.Order.By, Descending = view.Order.Descending
        };

        static List<int>? FlagsOf(int mask) => mask is 0 or MessageView.All ? null : MessageView.ValuesOf(mask, 1);
        static List<T>? ListOf<T>(int mask, int first, bool zeroIsAll) where T : struct, Enum => mask == MessageView.All || (mask == 0 && zeroIsAll) ? null
            : [.. MessageView.ValuesOf(mask, first).Select(v => (T)(object)v).Where(Enum.IsDefined)];
    }

    public Task SetViewAsync(MessageViewSettings s, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var userId = currentUser.UserId;
            if (s.SenderId is { } senderId && senderId != Guid.Empty)
                await users.GetRequiredAsync(senderId, ct);
            if (await views.Query().FirstOrDefaultAsync(v => v.UserId == userId, ct) is not { } view)
                await views.AddAsync(view = new MessageView(userId), ct);
            view.Choose(s.SenderId, s.Days, s.Flags, s.SenderFlags, s.Kinds, s.Priorities, s.IsRead, s.Responses);
            view.Sort(s.SortBy, s.Descending);
            return true;
        }, ct);
}

internal static class MessageNames
{
    public static Task<Dictionary<Guid, string>> LoadAsync(IRepository<User> users, IEnumerable<Guid> ids, CancellationToken ct)
    {
        var wanted = ids.Distinct().ToList();
        return users.Query().Where(u => wanted.Contains(u.Id)).Select(u => new { u.Id, u.LoginName }).ToDictionaryAsync(u => u.Id, u => u.LoginName, ct);
    }
}
