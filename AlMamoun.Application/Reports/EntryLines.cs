using AlMamoun.Domain.Security;
using AlMamoun.Application.Materials;
using AlMamoun.Application.Security;
using AlMamoun.Application.Settings;
using AlMamoun.Contracts.DTOs.Materials;
using AlMamoun.Contracts.DTOs.Reports;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Accounting.CostCenters;
using AlMamoun.Domain.Accounting.JournalEntries;
using AlMamoun.Domain.Accounting.Payments;
using AlMamoun.Domain.Billing.Bills;

namespace AlMamoun.Application.Reports;

/// <summary>سطر قيد مع رأس قيده.</summary>
internal sealed class EntryRow
{
    public required JournalEntryLine Line { get; init; }
    public required Guid EntryId { get; init; }
    public required int EntryNumber { get; init; }
    public required DateTime EntryDate { get; init; }
    public required string EntryNotes { get; init; }
    public required bool IsPosted { get; init; }
    public required DateTime PostedDate { get; init; }
    public required Guid BranchId { get; init; }
    public required Guid TypeId { get; init; }
    public required int Security { get; init; }
}

/// <summary>ما يدخل في التقرير من القيود.</summary>
internal enum EntryReading
{
    /// <summary>القيود التي يستعرضها المستخدم.</summary>
    Visible,
    /// <summary>ومعها القيود السرية على حساب يرى رصيده. المصدر: fnGetUserAccountSec_readBalance في repTrialBal.</summary>
    Balances,
    /// <summary>كل القيود، لما يولّد قيداً أو يطابق حسابات.</summary>
    Everything
}

/// <summary>مجموع أسطر متشابهة في كل ما يلزم لتحويل عملتها. المبالغ بالعملة الأساسية.</summary>
internal sealed record LineSum(
    Guid AccountId, Guid CostCenterId, Guid BranchId, Guid TypeId, string Class, Guid CurrencyId, decimal Rate, DateTime Date, decimal Debit, decimal Credit);

/// <summary>آخر حركات حساب بعملة التقرير.</summary>
/// <param name="Payment">آخر دائن من سند.</param>
internal sealed record LastMovements(LastMovement? Debit, LastMovement? Credit, LastMovement? Payment);

/// <summary>أسطر القيود التي تحقق شروط التقرير. المصدر: fnExtended_En_Fixed_Src و prcGetEntriesList.</summary>
public sealed class EntryLines(
    IRepository<JournalEntry> entries,
    IRepository<JournalEntrySource> sources,
    IRepository<PaymentVoucher> vouchers,
    IRepository<Bill> bills,
    IRepository<Account> accounts,
    IRepository<CostCenter> costCenters,
    IRepository<UserLog> logs,
    UserAccess access,
    CardAccess cards,
    DocumentAccess documents,
    CardScope scope,
    ConditionFilter conditions,
    MaterialSelector materials)
{
    /// <summary>كل الشروط ما عدا المدة، لأن الرصيد السابق يلزمه ما قبلها.</summary>
    /// <param name="matchNotes">هل يُطبَّق شرطا البيان؟</param>
    /// <param name="byCenter">مراكز الكلفة بُعد في التقرير، فتسقط أسطر المركز المحجوب.</param>
    internal async Task<IQueryable<EntryRow>> SelectAsync(
        EntryReportFilter f, CancellationToken ct, bool matchNotes = true, EntryReading reading = EntryReading.Visible, bool byCenter = false)
    {
        var selected = entries.Query().AsNoTracking().IgnoreAutoIncludes();
        if (f.Posting != EntryPosting.All)
        {
            var isPosted = f.Posting == EntryPosting.Posted;
            selected = selected.Where(e => e.IsPosted == isPosted);
        }
        if (f.PostedTo is { } postedTo)
        {
            var end = NextDay(postedTo);
            selected = selected.Where(e => !e.IsPosted || e.PostedDate < end);
        }
        if (f.TypeIds is { Count: > 0 } typeIds)
            selected = selected.Where(e => typeIds.Contains(e.JournalEntryTypeId));
        if (f.BranchId is { } branchId)
            selected = selected.Where(e => e.BranchId == branchId);
        if (f.RecordedById is { } userId)
        {
            var own = bills.Query().Where(b => b.UserId == userId).Select(b => b.Id);
            var recorded = logs.Query().Where(l => l.UserId == userId && l.Operation < (int)UserLogOperation.Account).Select(l => l.RecordId);
            selected = selected.Where(e => recorded.Contains(e.Id)
                || sources.Query().Any(s => s.JournalEntryId == e.Id && (recorded.Contains(s.SourceId) || own.Contains(s.SourceId))));
        }
        selected = await ByConditionsAsync(selected, f, ct);

        var rows = selected.SelectMany(e => e.Lines, (e, l) => new EntryRow
        {
            Line = l, EntryId = e.Id, EntryNumber = e.Number, EntryDate = e.Date, EntryNotes = e.Notes, IsPosted = e.IsPosted, PostedDate = e.PostedDate,
            BranchId = e.BranchId, TypeId = e.JournalEntryTypeId, Security = e.Security
        });
        if (reading != EntryReading.Everything)
            rows = await ByPermissionsAsync(rows, reading, byCenter, ct);
        if (f.CostCenterId is { } centerId && centerId != Guid.Empty)
        {
            var centerIds = await scope.OfCostCenterAsync(centerId, ct);
            rows = rows.Where(r => centerIds.Contains(r.Line.CostCenterId));
        }
        if (f.ContraAccountId is { } contraId && contraId != Guid.Empty)
        {
            var contraIds = (await scope.OfAccountAsync(contraId, ct)).ConvertAll(a => a.Id);
            rows = rows.Where(r => contraIds.Contains(r.Line.ContraAccountId));
        }
        if (f.Class is { Length: > 0 } lineClass)
            rows = rows.Where(r => r.Line.Class == lineClass);
        if (matchNotes && f.NotesContain is { Length: > 0 } wanted)
            rows = rows.Where(r => r.Line.Notes.Contains(wanted) || r.EntryNotes.Contains(wanted));
        if (matchNotes && f.NotesExclude is { Length: > 0 } unwanted)
            rows = rows.Where(r => !r.Line.Notes.Contains(unwanted) && !r.EntryNotes.Contains(unwanted));
        if (f.MaterialId is not null || f.MaterialGroupId is not null)
        {
            var chosen = (await materials.SelectAsync(new MaterialFilter { MaterialIds = f.MaterialId is { } id ? [id] : null, GroupId = f.MaterialGroupId }, ct)).Select(m => m.Id);
            var items = bills.Query().SelectMany(b => b.Items).Where(i => chosen.Contains(i.MaterialId)).Select(i => i.Id);
            rows = rows.Where(r => items.Contains(r.Line.BillItemId));
        }
        return rows;
    }

    /// <summary>المصدر: prcCheckSecurity.</summary>
    private async Task<IQueryable<EntryRow>> ByPermissionsAsync(IQueryable<EntryRow> rows, EntryReading reading, bool byCenter, CancellationToken ct)
    {
        var levels = await access.LoadAsync(ct);
        if (levels.HasAll)
            return rows;
        var shown = (await cards.AccountsAsync(accounts.Query(), ct)).Select(a => a.Id);
        rows = rows.Where(r => shown.Contains(r.Line.AccountId));

        var visible = (await documents.VisibleAsync(entries.Query().IgnoreAutoIncludes(), ct)).Select(e => e.Id);
        var balance = levels.LimitOf(PermissionSubject.AccountBalance, PermissionOperation.Enter);
        if (reading == EntryReading.Balances && balance != int.MinValue)
        {
            var open = accounts.Query().Where(a => a.Security <= balance).Select(a => a.Id);
            rows = rows.Where(r => visible.Contains(r.EntryId) || (r.Security <= balance && open.Contains(r.Line.AccountId)));
            // القيد السري يدخل في الرصيد، أما قيد فرع لا يقرؤه فلا. المصدر: vbce
            if (levels.Branches is { Readable: var readable })
                rows = rows.Where(r => r.BranchId == Guid.Empty || readable.Contains(r.BranchId));
        }
        else
            rows = rows.Where(r => visible.Contains(r.EntryId));

        if (!byCenter)
            return rows;
        var isShown = await cards.TreeAsync(PermissionSubject.CostCenter, PermissionOperation.Browse, ct);
        var hidden = (await costCenters.Query().Select(c => c.Id).ToListAsync(ct)).FindAll(id => !isShown(id));
        return hidden.Count == 0 ? rows : rows.Where(r => !hidden.Contains(r.Line.CostCenterId));
    }

    /// <summary>الشرط المحفوظ يقيّد مستندات نوعه وحدها، وتبقى بقية القيود.</summary>
    private async Task<IQueryable<JournalEntry>> ByConditionsAsync(IQueryable<JournalEntry> selected, EntryReportFilter f, CancellationToken ct)
    {
        if (f.VoucherConditionId is { } voucherCondition && voucherCondition != Guid.Empty)
        {
            var matched = (await conditions.ApplyAsync(vouchers.Query(), voucherCondition, ct)).Select(v => v.Id);
            selected = selected.Where(e => !sources.Query().Any(s => s.JournalEntryId == e.Id && s.SourceType == JournalEntrySourceType.PaymentVoucher
                && !matched.Contains(s.SourceId)));
        }
        if (f.BillConditionId is { } billCondition && billCondition != Guid.Empty)
        {
            var matched = (await conditions.ApplyAsync(bills.Query(), billCondition, ct)).Select(b => b.Id);
            selected = selected.Where(e => !sources.Query().Any(s => s.JournalEntryId == e.Id && s.SourceType == JournalEntrySourceType.Bill
                && !matched.Contains(s.SourceId)));
        }
        return selected;
    }

    /// <summary>المدة وأول تاريخ ترحيل، اللذان لا يطبقهما SelectAsync.</summary>
    /// <param name="withPrevious">يبقى ما قبل المدة.</param>
    internal static IQueryable<EntryRow> Within(IQueryable<EntryRow> rows, EntryReportFilter f, bool withPrevious = false)
    {
        if (f.To is { } to)
        {
            var end = NextDay(to);
            rows = rows.Where(r => r.Line.Date < end);
        }
        if (!withPrevious && f.From is { } from)
        {
            var start = from.Date;
            rows = rows.Where(r => r.Line.Date >= start);
        }
        if (f.PostedFrom is { } postedFrom)
            rows = rows.Where(r => !r.IsPosted || r.PostedDate >= postedFrom);
        return rows;
    }

    /// <summary>آخر حركات كل حساب، أو كل مركز كلفة على الحساب. المصدر: repGetLastDebit و repGetLastCredit و repGetLastPay.</summary>
    internal async Task<Dictionary<(Guid AccountId, Guid CostCenterId), LastMovements>> LastAsync(
        IQueryable<EntryRow> rows, Func<decimal, Guid, decimal, DateTime, decimal> convert, CancellationToken ct, bool perCostCenter = false)
    {
        var vouchersOnly = sources.Query().Where(s => s.SourceType == JournalEntrySourceType.PaymentVoucher).Select(s => s.JournalEntryId);
        var all = await rows.Select(r => new { r.Line, r.EntryNumber, r.EntryNotes, IsVoucher = vouchersOnly.Contains(r.EntryId) }).ToListAsync(ct);
        return all.GroupBy(r => (r.Line.AccountId, perCostCenter ? r.Line.CostCenterId : Guid.Empty)).ToDictionary(g => g.Key, g =>
        {
            var sorted = g.OrderByDescending(r => r.Line.Date).ThenByDescending(r => r.EntryNumber).ThenByDescending(r => r.Line.Number).ToList();
            var (debit, credit, payment) = (sorted.Find(r => r.Line.Debit > 0), sorted.Find(r => r.Line.Credit > 0), sorted.Find(r => r.Line.Credit > 0 && r.IsVoucher));
            return new LastMovements(debit is null ? null : ToLast(debit.Line, debit.EntryNotes), credit is null ? null : ToLast(credit.Line, credit.EntryNotes),
                payment is null ? null : ToLast(payment.Line, payment.EntryNotes));
        });

        LastMovement ToLast(JournalEntryLine l, string entryNotes) =>
            new(l.Date, convert(l.Debit + l.Credit, l.CurrencyId, l.CurrencyRate, l.Date), l.Notes.Length > 0 ? l.Notes : entryNotes);
    }

    internal static async Task<List<LineSum>> SumAsync(IQueryable<EntryRow> rows, CancellationToken ct) =>
        (await rows.GroupBy(r => new { r.Line.AccountId, r.Line.CostCenterId, r.BranchId, r.TypeId, r.Line.Class, r.Line.CurrencyId, r.Line.CurrencyRate, r.Line.Date })
            .Select(g => new { g.Key, Debit = g.Sum(r => r.Line.Debit), Credit = g.Sum(r => r.Line.Credit) }).ToListAsync(ct))
        .ConvertAll(g => new LineSum(
            g.Key.AccountId, g.Key.CostCenterId, g.Key.BranchId, g.Key.TypeId, g.Key.Class, g.Key.CurrencyId, g.Key.CurrencyRate, g.Key.Date, g.Debit, g.Credit));

    /// <summary>نهاية المدة يوم كامل، ولو حمل تاريخ السطر وقتاً.</summary>
    internal static DateTime NextDay(DateTime date) => date.Date.AddDays(1);
}
