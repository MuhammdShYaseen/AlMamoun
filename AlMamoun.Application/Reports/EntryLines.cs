using AlMamoun.Application.Materials;
using AlMamoun.Application.Settings;
using AlMamoun.Contracts.DTOs.Materials;
using AlMamoun.Contracts.DTOs.Reports;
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
}

/// <summary>مجموع أسطر متشابهة في كل ما يلزم لتحويل عملتها. المبالغ بالعملة الأساسية.</summary>
internal sealed record LineSum(Guid AccountId, Guid CostCenterId, string Class, Guid CurrencyId, decimal Rate, DateTime Date, decimal Debit, decimal Credit);

/// <summary>أسطر القيود التي تحقق شروط التقرير. المصدر: fnExtended_En_Fixed_Src و prcGetEntriesList.</summary>
public sealed class EntryLines(
    IRepository<JournalEntry> entries,
    IRepository<JournalEntrySource> sources,
    IRepository<PaymentVoucher> vouchers,
    IRepository<Bill> bills,
    CardScope scope,
    ConditionFilter conditions,
    MaterialSelector materials)
{
    /// <summary>كل الشروط ما عدا المدة، لأن الرصيد السابق يلزمه ما قبلها.</summary>
    /// <param name="matchNotes">هل يُطبَّق شرطا البيان؟</param>
    internal async Task<IQueryable<EntryRow>> SelectAsync(EntryReportFilter f, CancellationToken ct, bool matchNotes = true)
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
        selected = await ByConditionsAsync(selected, f, ct);

        var rows = selected.SelectMany(e => e.Lines, (e, l) => new EntryRow
        {
            Line = l, EntryId = e.Id, EntryNumber = e.Number, EntryDate = e.Date, EntryNotes = e.Notes, IsPosted = e.IsPosted, PostedDate = e.PostedDate,
            BranchId = e.BranchId, TypeId = e.JournalEntryTypeId
        });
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

    internal static async Task<List<LineSum>> SumAsync(IQueryable<EntryRow> rows, CancellationToken ct) =>
        (await rows.GroupBy(r => new { r.Line.AccountId, r.Line.CostCenterId, r.Line.Class, r.Line.CurrencyId, r.Line.CurrencyRate, r.Line.Date })
            .Select(g => new { g.Key, Debit = g.Sum(r => r.Line.Debit), Credit = g.Sum(r => r.Line.Credit) }).ToListAsync(ct))
        .ConvertAll(g => new LineSum(g.Key.AccountId, g.Key.CostCenterId, g.Key.Class, g.Key.CurrencyId, g.Key.CurrencyRate, g.Key.Date, g.Debit, g.Credit));

    /// <summary>نهاية المدة يوم كامل، ولو حمل تاريخ السطر وقتاً.</summary>
    internal static DateTime NextDay(DateTime date) => date.Date.AddDays(1);
}
