using AlMamoun.Contracts.DTOs.Security;
using AlMamoun.Domain.Accounting.JournalEntries;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Cheques;
using AlMamoun.Domain.Security;

namespace AlMamoun.Application.Security;

/// <summary>عرض سجل العمليات وإفراغه. المصدر: fnGetCardRecLog و prcGetLogView.</summary>
public sealed class UserLogService(
    IRepository<UserLog> logs,
    IRepository<User> users,
    IRepository<BillType> billTypes,
    IRepository<JournalEntryType> voucherTypes,
    IRepository<ChequeType> chequeTypes,
    OperationLog log,
    DocumentAccess access,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : IUserLogService, IScreenLog
{
    public async Task<PagedResult<UserLogRow>> GetListAsync(UserLogFilter filter, int page = 1, int pageSize = 100, CancellationToken ct = default)
    {
        var query = await AllowedAsync(ct);
        query = Select(query, filter.From, filter.To, filter.UserId, filter.Operations, filter.Events);
        if (filter.TypeIds is { Count: > 0 } typeIds)
            query = query.Where(l => typeIds.Contains(l.SubId));
        if (filter.Number is { } number)
            query = query.Where(l => l.RecordNumber == number);
        var found = await query.AsNoTracking().OrderByDescending(l => l.LogTime).ThenBy(l => l.Id).ToPagedAsync(page, pageSize, ct);
        return new PagedResult<UserLogRow>(await ToRowsAsync(found.Items, ct), found.TotalCount, found.Page, found.PageSize);
    }

    public async Task<IReadOnlyList<UserLogRow>> GetHistoryAsync(Guid recordId, CancellationToken ct = default)
    {
        var allowed = await AllowedAsync(ct);
        var rows = await allowed.AsNoTracking().Where(l => l.RecordId == recordId).ToListAsync(ct);
        // تعديل القيد اليدوي يغيّر معرّفه ويبقي رقمه
        const int entry = (int)UserLogOperation.JournalEntry;
        foreach (var (number, branchId) in rows.Where(l => l.Operation == entry).Select(l => (l.RecordNumber, l.BranchId)).Distinct().ToList())
            rows.AddRange(await allowed.AsNoTracking().Where(l => l.Operation == entry && l.RecordNumber == number && l.BranchId == branchId && l.RecordId != recordId
                && l.SubId == Guid.Empty).ToListAsync(ct));
        // ما قبل آخر إضافة يخص سجلاً أقدم أخذ هذا مكانه
        if (rows.Where(l => l.Event == UserLogEvent.Add).Select(l => (DateTime?)l.LogTime).Max() is { } added)
            rows.RemoveAll(l => l.LogTime < added);
        if (rows.Count == 0)
            return [];
        var first = rows.Min(l => l.LogTime);
        rows.AddRange(await allowed.AsNoTracking().Where(l => l.ReportId == UserLog.LogScreen && l.LogTime >= first).ToListAsync(ct));
        return await ToRowsAsync(rows.OrderBy(l => l.LogTime), ct);
    }

    public Task<int> ClearAsync(UserLogClearRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await access.EnsureAsync(PermissionSubject.UserLog, PermissionOperation.Delete, 1, ct);
            if (request.From.Date > request.To.Date)
                throw new DomainException("Period", Messages.PeriodEndBeforeStart);
            var old = await Select(logs.Query(), request.From, request.To, request.UserId, request.Operations, request.Events).ToListAsync(ct);
            if (old.Count == 0)
                return 0;
            logs.RemoveRange(old);
            await log.RecordLogAsync(UserLogEvent.LogClear, ct, $"{request.From:yyyy-MM-dd} - {request.To:yyyy-MM-dd}: {old.Count}");
            return old.Count;
        }, ct);

    public async Task RecordScreenAsync(PermissionSubject screen, PermissionOperation operation, Guid recordId, string path, CancellationToken ct = default)
    {
        UserLogEvent? happened = operation switch
        {
            PermissionOperation.Enter => UserLogEvent.Add,
            PermissionOperation.Modify => UserLogEvent.Modify,
            PermissionOperation.Delete => UserLogEvent.Delete,
            _ => null
        };
        if (happened is { } what && await log.IsOnAsync(ct))
            await unitOfWork.ExecuteAsync(async () =>
            {
                await log.RecordScreenAsync((int)screen, what, recordId, path, ct);
                return true;
            }, ct);
    }

    /// <summary>السجل كله، أو عمليات المستخدم وحدها، حسب صلاحيته.</summary>
    private async Task<IQueryable<UserLog>> AllowedAsync(CancellationToken ct)
    {
        if (await access.LimitAsync(PermissionSubject.UserLog, PermissionOperation.Browse, ct) > 0)
            return logs.Query();
        await access.EnsureAsync(PermissionSubject.OwnLog, PermissionOperation.Browse, 1, ct);
        var userId = currentUser.UserId;
        return logs.Query().Where(l => l.UserId == userId);
    }

    private static IQueryable<UserLog> Select(
        IQueryable<UserLog> query, DateTime? from, DateTime? to, Guid? userId, IReadOnlyList<UserLogOperation>? operations, IReadOnlyList<UserLogEvent>? events)
    {
        if (from?.Date is { } first)
            query = query.Where(l => l.LogTime >= first);
        if (to?.Date.AddDays(1) is { } next)
            query = query.Where(l => l.LogTime < next);
        if (userId is { } id)
            query = query.Where(l => l.UserId == id);
        if (operations is { Count: > 0 })
        {
            var wanted = operations.Select(o => (int)o).ToList();
            query = query.Where(l => wanted.Contains(l.Operation));
        }
        if (events is { Count: > 0 })
        {
            // أحداث السجل نفسه مخزّنة بأرقام تشبه غيرها، فتُميَّز بشاشته
            var stored = events.Select(e => new UserLog(Guid.Empty, "", UserLogOperation.Screen, e)).ToList();
            var ofLog = stored.Where(l => l.ReportId == UserLog.LogScreen).Select(l => l.OperationType).ToList();
            var others = stored.Where(l => l.ReportId != UserLog.LogScreen).Select(l => l.OperationType).ToList();
            query = query.Where(l => l.ReportId == UserLog.LogScreen ? ofLog.Contains(l.OperationType) : others.Contains(l.OperationType));
        }
        return query;
    }

    private async Task<List<UserLogRow>> ToRowsAsync(IEnumerable<UserLog> rows, CancellationToken ct)
    {
        var names = await users.Query().Select(u => new { u.Id, u.LoginName }).ToDictionaryAsync(u => u.Id, u => u.LoginName, ct);
        var types = (await billTypes.Query().Select(t => new { t.Id, t.Name, t.LatinName }).ToListAsync(ct))
            .Concat(await voucherTypes.Query().Select(t => new { t.Id, t.Name, t.LatinName }).ToListAsync(ct))
            .Concat(await chequeTypes.Query().Select(t => new { t.Id, t.Name, t.LatinName }).ToListAsync(ct))
            .DistinctBy(t => t.Id).ToDictionary(t => t.Id, t => LocalName.Of(t.Name, t.LatinName));
        return [.. rows.Select(l =>
        {
            var operation = (UserLogOperation)l.Operation;
            return new UserLogRow(l.Id, l.LogTime, l.UserId, names.GetValueOrDefault(l.UserId, ""), l.Computer, operation, NameOf(operation, l.ReportId), l.Event,
                Enum.IsDefined(l.Event) ? l.Event.ToText() : "", l.RecordId, l.RecordNumber, l.SubId, types.GetValueOrDefault(l.SubId, ""), l.BranchId, l.Notes);
        })];
    }

    /// <summary>أرقام بعض العمليات والشاشات في الأصل غير معروفة، فتظهر برقمها.</summary>
    private static string NameOf(UserLogOperation operation, decimal screen) => operation != UserLogOperation.Screen
        ? Enum.IsDefined(operation) ? operation.ToText() : string.Format(Messages.LogOperationUnknown, (int)operation)
        : screen switch
        {
            UserLog.LogScreen => PermissionSubject.UserLog.ToText(),
            UserLog.SessionScreen => Messages.LogSession,
            <= int.MaxValue when Enum.IsDefined((PermissionSubject)(int)screen) => ((PermissionSubject)(int)screen).ToText(),
            _ => string.Format(Messages.LogOperationUnknown, screen)
        };
}
