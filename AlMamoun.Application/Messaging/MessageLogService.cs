using AlMamoun.Application.Security;
using AlMamoun.Contracts.DTOs.Messaging;
using AlMamoun.Domain.Messaging;
using AlMamoun.Domain.Security;

namespace AlMamoun.Application.Messaging;

/// <summary>سجل الرسائل وما حذفه المستخدمون. المصدر: prcGetMessagesLogDetails و prcGetDeleteMessagesDetails.</summary>
public sealed class MessageLogService(
    IRepository<MessageLog> logs,
    IRepository<SentMessage> sent,
    IRepository<ReceivedMessage> received,
    IRepository<User> users,
    UserCards cards,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : IMessageLogService
{
    public async Task<PagedResult<MessageLogRow>> GetListAsync(MessageLogFilter filter, int page = 1, int pageSize = 100, CancellationToken ct = default)
    {
        var query = Select(await ScopeAsync(filter.UserId, ct), filter.From, filter.To);
        if (filter.Actions is { Count: > 0 } actions)
            query = query.Where(l => actions.Contains(l.Action));
        // إفراغ المحذوفات والسجل لا رسالة له، فلا يظهر عند البحث بعنوان. وما أُفرغت رسالته لا يظهر، كالأصل
        var subject = filter.Subject?.Trim() ?? "";
        query = query.Where(l => (subject == "" && (l.Action == MessageAction.EmptyDeleted || l.Action == MessageAction.ClearLog))
            || (l.Action != MessageAction.EmptyDeleted && l.Action != MessageAction.ClearLog
                && received.Query().Any(r => r.Id == l.MessageId && (l.Action == MessageAction.Send || r.ReceiverId == l.UserId)
                    && sent.Query().Any(s => s.Id == r.ParentId && (l.Action != MessageAction.Send || s.SenderUserId == l.UserId) && s.Subject.Contains(subject)))));
        var found = await query.AsNoTracking().OrderByDescending(l => l.ActionTime).ThenBy(l => l.Id).ToPagedAsync(page, pageSize, ct);

        var ids = found.Items.Select(l => l.MessageId).Distinct().ToList();
        var subjects = await (from r in received.Query() join s in sent.Query() on r.ParentId equals s.Id where ids.Contains(r.Id) select new { r.Id, s.Subject })
            .ToDictionaryAsync(x => x.Id, x => x.Subject, ct);
        var names = await MessageNames.LoadAsync(users, found.Items.Select(l => l.UserId), ct);
        return new PagedResult<MessageLogRow>([.. found.Items.Select(l => new MessageLogRow(l.Id, l.ActionTime, l.UserId, names.GetValueOrDefault(l.UserId, ""),
            l.Action, l.Action.ToText(), subjects.GetValueOrDefault(l.MessageId, ""), l.Notes))], found.TotalCount, found.Page, found.PageSize);
    }

    public async Task<PagedResult<MessageDeletionRow>> GetDeletionsAsync(
        DateTime? from = null, DateTime? to = null, Guid? userId = null, int page = 1, int pageSize = 100, CancellationToken ct = default)
    {
        var only = await ScopeAsync(userId, ct);
        var (first, next) = (from?.Date, to?.Date.AddDays(1));
        var found = await (
            from r in received.Query()
            join s in sent.Query() on r.ParentId equals s.Id
            where r.IsDeleted && (only == null || r.ReceiverId == only) && (first == null || r.DeleteTime >= first) && (next == null || r.DeleteTime < next)
            orderby r.DeleteTime descending, r.Id
            select new { s.Subject, r.ReceiverId, r.DeleteTime }).ToPagedAsync(page, pageSize, ct);
        var names = await MessageNames.LoadAsync(users, found.Items.Select(x => x.ReceiverId), ct);
        return new PagedResult<MessageDeletionRow>(
            [.. found.Items.Select(x => new MessageDeletionRow(x.Subject, x.ReceiverId, names.GetValueOrDefault(x.ReceiverId, ""), x.DeleteTime))],
            found.TotalCount, found.Page, found.PageSize);
    }

    public Task<int> ClearAsync(MessageLogClearRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            if (request.From.Date > request.To.Date)
                throw new DomainException("Period", Messages.PeriodEndBeforeStart);
            var old = await Select(await ScopeAsync(request.UserId, ct), request.From, request.To).ToListAsync(ct);
            if (old.Count == 0)
                return 0;
            logs.RemoveRange(old);
            await logs.AddAsync(new MessageLog(currentUser.UserId, MessageAction.ClearLog, notes: $"{request.From:yyyy-MM-dd} - {request.To:yyyy-MM-dd}: {old.Count}"), ct);
            return old.Count;
        }, ct);

    private IQueryable<MessageLog> Select(Guid? userId, DateTime? from, DateTime? to)
    {
        var query = logs.Query();
        if (userId is { } id)
            query = query.Where(l => l.UserId == id);
        if (from?.Date is { } first)
            query = query.Where(l => l.ActionTime >= first);
        if (to?.Date.AddDays(1) is { } next)
            query = query.Where(l => l.ActionTime < next);
        return query;
    }

    /// <summary>المستخدم المطلوب، أو null للجميع. غير المدير لا يرى غير نفسه.</summary>
    private async Task<Guid?> ScopeAsync(Guid? requested, CancellationToken ct)
    {
        var wanted = requested == Guid.Empty ? null : requested;
        if (wanted == currentUser.UserId || await cards.IsAdminAsync(currentUser.UserId, ct))
            return wanted;
        return wanted is null ? currentUser.UserId : throw new DomainException("Forbidden", Messages.MessagesOfOthers);
    }
}
