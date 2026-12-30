using AlMamoun.Contracts.DTOs.Reports;
using AlMamoun.Domain.Accounting.JournalEntries;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Security;

namespace AlMamoun.Application.Reports;

/// <summary>علامات المراجعة على أسطر التقارير. المصدر: repSaveRepCheck.</summary>
public sealed class ReportCheckService(
    IRepository<ReportCheck> checks,
    IRepository<JournalEntry> entries,
    IRepository<Bill> bills,
    IRepository<User> users,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : IReportCheckService
{
    private const int Chunk = 1000;

    public async Task<IReadOnlyList<ReportCheckResponse>> GetListAsync(ReportCheckFilter f, CancellationToken ct = default)
    {
        var query = checks.Query().AsNoTracking().Where(c => (f.Report == null || c.Report == f.Report) && (f.UserId == null || c.UserId == f.UserId));
        if (f.From?.Date is { } from)
            query = query.Where(c => c.CheckDate >= from);
        if (f.To is { } to)
        {
            var end = EntryLines.NextDay(to);
            query = query.Where(c => c.CheckDate < end);
        }
        var nameOf = await users.Query().Select(u => new { u.Id, u.LoginName }).ToDictionaryAsync(u => u.Id, u => u.LoginName, ct);
        return (await query.OrderByDescending(c => c.CheckDate).ToListAsync(ct))
            .ConvertAll(c => new ReportCheckResponse(c.Report, c.ObjectId, c.UserId, nameOf.GetValueOrDefault(c.UserId, ""), c.CheckDate));
    }

    public Task SetAsync(ReportCheckRequest r, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            foreach (var ids in r.Ids.Distinct().Chunk(Chunk))
            {
                if (r.IsChecked)
                    await EnsureExistAsync(r.Report, ids, ct);
                var current = await checks.Query().Where(c => c.Report == r.Report && ids.Contains(c.ObjectId)).ToListAsync(ct);
                checks.RemoveRange(current.Where(c => c.CanBeRemovedBy(currentUser.UserId) || (r.IsChecked && r.ReplacesOthers)));
                if (r.IsChecked)
                    await checks.AddRangeAsync(ids.Select(id => new ReportCheck(r.Report, id, currentUser.UserId, DateTime.Now)), ct);
            }
            return true;
        }, ct);

    /// <summary>العلامة على ما في التقرير فقط: معرّف القيد لا يصلح لدفتر الأستاذ مثلاً.</summary>
    private async Task EnsureExistAsync(CheckedReport report, Guid[] ids, CancellationToken ct)
    {
        var found = await (report switch
        {
            CheckedReport.AccountLedger => entries.Query().SelectMany(e => e.Lines).CountAsync(l => ids.Contains(l.Id), ct),
            CheckedReport.Journal => entries.Query().CountAsync(e => ids.Contains(e.Id), ct),
            CheckedReport.MaterialMoves => bills.Query().SelectMany(b => b.Items).CountAsync(i => ids.Contains(i.Id), ct),
            _ => bills.Query().CountAsync(b => ids.Contains(b.Id), ct)
        });
        if (found < ids.Length)
            throw report is CheckedReport.AccountLedger or CheckedReport.Journal ? RepositoryExtensions.NotFound<JournalEntry>() : RepositoryExtensions.NotFound<Bill>();
    }
}

/// <summary>علامات تقرير واحد كما يراها المستخدم الحالي.</summary>
internal sealed class ReportMarks(IReadOnlyDictionary<Guid, CheckMark> marks, bool? isChecked)
{
    public CheckMark? Of(Guid id) => marks.GetValueOrDefault(id);

    public bool IsWanted(Guid id) => isChecked is null || isChecked == marks.ContainsKey(id);
}

/// <summary>يقرأ العلامات للتقارير. المصدر: شرطا ItemChecked وCheckForUsers في prcGeneralLedger و repJournal و repMatMove و RepDayBill_Bu و prcOrderDailyMove.</summary>
public sealed class ReportChecks(IRepository<ReportCheck> checks, IRepository<User> users, ICurrentUser currentUser)
{
    internal async Task<ReportMarks> LoadAsync(CheckedReport report, bool? isChecked, bool allUsers, CancellationToken ct)
    {
        var userId = currentUser.UserId;
        var found = await checks.Query().AsNoTracking().Where(c => c.Report == report && (allUsers || c.UserId == userId)).OrderByDescending(c => c.CheckDate).ToListAsync(ct);
        var nameOf = found.Count == 0 ? [] : await users.Query().Select(u => new { u.Id, u.LoginName }).ToDictionaryAsync(u => u.Id, u => u.LoginName, ct);
        return new ReportMarks(found.DistinctBy(c => c.ObjectId).ToDictionary(c => c.ObjectId, c => new CheckMark(c.UserId, nameOf.GetValueOrDefault(c.UserId, ""), c.CheckDate)),
            isChecked);
    }
}
