using AlMamoun.Application.Currencies;
using AlMamoun.Application.Security;
using AlMamoun.Contracts.DTOs.Reports;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Accounting.JournalEntries;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Cheques;
using AlMamoun.Domain.Customers;

namespace AlMamoun.Application.Reports;

/// <summary>
/// دفتر الأستاذ واليومية وحركة الصندوق. المصدر: prcGeneralLedger و repJournal و repCashActive و repCash_PrevBalance و GetAccDetails و RepFirstLastEntry
/// و prcGetAccBillPrevBalance.
/// </summary>
public sealed class LedgerReportService(
    IRepository<JournalEntry> entries,
    IRepository<JournalEntrySource> sources,
    IRepository<AccountReconciliation> reconciliations,
    IRepository<Bill> bills,
    IRepository<BillType> billTypes,
    IRepository<Customer> customers,
    IRepository<Cheque> cheques,
    EntryLines lines,
    ReportLines reportLines,
    AccountTrees trees,
    ReportChecks checks,
    DocumentAccess access,
    CurrencyService currencies) : ILedgerReportService
{
    // ── دفتر الأستاذ ─────────────────────────────────────────────────────────

    public async Task<LedgerReport> GetLedgerAsync(Guid accountId, LedgerFilter filter, CancellationToken ct = default)
    {
        var tree = await trees.LoadAsync(ct);
        return await GetLedgerAsync(tree, tree.Walk(accountId), filter, ct);
    }

    /// <summary>دفتر حسابات محددة بترتيبها.</summary>
    internal async Task<LedgerReport> GetLedgerAsync(AccountTree tree, List<AccountPlace> places, LedgerFilter filter, CancellationToken ct)
    {
        var ids = places.ConvertAll(p => p.Card.Id);
        var convert = await currencies.ConverterAsync(filter.CurrencyId, ct);
        var starts = await StartsAsync(ids, filter, ct);

        var wanted = ids.ToHashSet();
        var all = await lines.SelectAsync(filter, ct);
        if (IsShort(ids))
            all = all.Where(r => ids.Contains(r.Line.AccountId));
        if (filter.To is { } to)
        {
            var end = EntryLines.NextDay(to);
            all = all.Where(r => r.Line.Date < end);
        }
        var period = all;
        if (filter.PostedFrom is { } postedFrom)
            period = period.Where(r => !r.IsPosted || r.PostedDate >= postedFrom);
        if (starts.Count == ids.Count)
        {
            var first = starts.Values.Min();
            period = period.Where(r => r.Line.Date >= first);
        }
        var rows = (await period.OrderBy(r => r.Line.Date).ThenBy(r => r.EntryNumber).ThenBy(r => r.Line.Number).ToListAsync(ct))
            .FindAll(r => wanted.Contains(r.Line.AccountId) && (!starts.TryGetValue(r.Line.AccountId, out var start) || r.Line.Date >= start));
        var built = await reportLines.BuildAsync(rows, tree, convert, ct);
        if (filter.MergeCheques)
            built = Merge(built, l => IsCheque(l) ? (l.AccountId, l.Date.Date, l.Origin.Id, l.CurrencyId, l.CurrencyRate, l.CostCenterId, l.Class) : (object)l.LineId, keepsEntry: false);
        if (filter.MergeEntryLines)
            built = Merge(built, l => l.EntryId == Guid.Empty ? l : (l.AccountId, l.EntryId, l.Date, l.CurrencyId, l.CurrencyRate, l.ContraAccountId, l.CostCenterId, l.Class),
                keepsEntry: true);

        var previous = await PreviousAsync(ids, starts, filter, convert, ct);
        var own = built.ToLookup(l => l.AccountId);
        var marks = await checks.LoadAsync(CheckedReport.AccountLedger, filter.IsChecked, filter.AllUsersChecks, ct);
        var totals = places.ToDictionary(p => p.Card.Id, p => (Previous: previous.GetValueOrDefault(p.Card.Id), Debit: own[p.Card.Id].Sum(l => l.Debit), Credit: own[p.Card.Id].Sum(l => l.Credit)));
        var (before, debit, credit) = (totals.Values.Sum(t => t.Previous), totals.Values.Sum(t => t.Debit), totals.Values.Sum(t => t.Credit));
        // ما تحت كل حساب يأتي بعده، فالمرور من النهاية يجمع الأبناء قبل آبائهم
        foreach (var place in Enumerable.Reverse(places).Where(p => p.ParentId != Guid.Empty))
        {
            var (child, parent) = (totals[place.Card.Id], totals[place.ParentId]);
            totals[place.ParentId] = (parent.Previous + child.Previous, parent.Debit + child.Debit, parent.Credit + child.Credit);
        }

        var accounts = places.Where(p => filter.MaxLevel <= 0 || p.Level < filter.MaxLevel)
            .Where(p => filter.ShowEmpty || p.Level == 0 || totals[p.Card.Id] is not (0, 0, 0))
            .Select(p => new LedgerAccount(p.Card.Id, p.Card.Code, p.Card.Name, p.Level, starts.TryGetValue(p.Card.Id, out var start) ? start : null,
                totals[p.Card.Id].Previous, totals[p.Card.Id].Debit, totals[p.Card.Id].Credit, WithBalance(own[p.Card.Id], previous.GetValueOrDefault(p.Card.Id), marks)))
            .ToList();
        return new LedgerReport(accounts, before, debit, credit);
    }

    /// <summary>حسابات كثيرة: قراءة أسطر الكل وتصفيتها هنا أسرع من كتابة معرّفاتها في الاستعلام.</summary>
    private static bool IsShort(List<Guid> ids) => ids.Count <= 1000;

    private static List<LedgerRow> WithBalance(IEnumerable<ReportLine> rows, decimal balance, ReportMarks marks) =>
        [.. rows.Select(l => new LedgerRow(l, balance += l.Debit - l.Credit) { Check = marks.Of(l.LineId) }).Where(r => marks.IsWanted(r.Line.LineId))];

    /// <summary>أول يوم في كل حساب. الحساب الذي ليس في النتيجة يبدأ من أول الملف.</summary>
    private async Task<Dictionary<Guid, DateTime>> StartsAsync(List<Guid> ids, LedgerFilter f, CancellationToken ct)
    {
        var result = f.From is { } from ? ids.ToDictionary(id => id, _ => from.Date) : [];
        if (!f.FromLastReconciliation)
            return result;
        var last = f.To ?? DateTime.MaxValue;
        foreach (var checkedTo in await reconciliations.Query().Where(r => ids.Contains(r.AccountId) && r.CheckedToDate < last)
            .GroupBy(r => r.AccountId).Select(g => new { g.Key, Date = g.Max(r => r.CheckedToDate) }).ToListAsync(ct))
            result[checkedTo.Key] = EntryLines.NextDay(checkedTo.Date);
        return result;
    }

    /// <summary>رصيد كل حساب قبل بدايته، وقبل أول تاريخ ترحيل إذا طُلب.</summary>
    private async Task<Dictionary<Guid, decimal>> PreviousAsync(
        List<Guid> ids, Dictionary<Guid, DateTime> starts, LedgerFilter f, Func<decimal, Guid, decimal, DateTime, decimal> convert, CancellationToken ct)
    {
        if (starts.Count == 0 && f.PostedFrom is null)
            return [];
        var wanted = ids.ToHashSet();
        var rows = await lines.SelectAsync(f, ct, f.PreviousMatchesNotes);
        if (IsShort(ids))
            rows = rows.Where(r => ids.Contains(r.Line.AccountId));
        if (f.PostedFrom is { } postedFrom)
            rows = rows.Where(r => r.IsPosted && r.PostedDate < postedFrom);
        if (starts.Count > 0)
        {
            var last = starts.Values.Max();
            rows = rows.Where(r => r.Line.Date < last);
        }
        // بداية واحدة ودون تحويل عملة: لا يلزم من كل حساب إلا مجموعه
        if (f.CurrencyId is not { } currencyId || currencyId == Guid.Empty)
            if (starts.Count == 0 || (starts.Count == wanted.Count && starts.Values.Distinct().Count() == 1))
                return (await rows.GroupBy(r => r.Line.AccountId).Select(g => new { g.Key, Debit = g.Sum(r => r.Line.Debit), Credit = g.Sum(r => r.Line.Credit) }).ToListAsync(ct))
                    .Where(s => wanted.Contains(s.Key)).ToDictionary(s => s.Key, s => s.Debit - s.Credit);
        return (await EntryLines.SumAsync(rows, ct))
            .Where(s => wanted.Contains(s.AccountId) && (starts.TryGetValue(s.AccountId, out var start) ? s.Date < start : f.PostedFrom is not null))
            .GroupBy(s => s.AccountId).ToDictionary(g => g.Key, g => g.Sum(s => convert(s.Debit - s.Credit, s.CurrencyId, s.Rate, s.Date)));
    }

    /// <summary>يجمع الأسطر المتساوية في المفتاح في مكان أولها.</summary>
    /// <param name="keepsEntry">الأسطر من قيد واحد، فيبقى السطر المجموع منسوباً إليه.</param>
    private static List<ReportLine> Merge(List<ReportLine> rows, Func<ReportLine, object> keyOf, bool keepsEntry) =>
        [.. rows.GroupBy(keyOf).Select(g => g.Count() == 1 ? g.First() : g.First() with
        {
            LineId = Guid.Empty, EntryId = keepsEntry ? g.First().EntryId : Guid.Empty, EntryNumber = keepsEntry ? g.First().EntryNumber : 0,
            Debit = g.Sum(l => l.Debit), Credit = g.Sum(l => l.Credit), OwnDebit = g.Sum(l => l.OwnDebit), OwnCredit = g.Sum(l => l.OwnCredit),
            Notes = keepsEntry ? g.First().EntryNotes : g.First().Notes, Material = null,
            ContraAccountId = keepsEntry ? g.First().ContraAccountId : Guid.Empty, ContraAccountCode = keepsEntry ? g.First().ContraAccountCode : "",
            ContraAccountName = keepsEntry ? g.First().ContraAccountName : ""
        })];

    private static bool IsCheque(ReportLine line) => IsCheque(line.Origin.Type);

    private static bool IsCheque(JournalEntrySourceType type) => ChequeSources.Contains(type);

    /// <summary>قيود الأوراق المالية بكل عملياتها.</summary>
    private static readonly JournalEntrySourceType[] ChequeSources =
        [.. Enum.GetValues<JournalEntrySourceType>().Where(t => t.ToString().StartsWith(nameof(JournalEntrySourceType.Cheque), StringComparison.Ordinal))];

    // ── اليومية ──────────────────────────────────────────────────────────────

    public async Task<JournalReport> GetJournalAsync(JournalFilter filter, CancellationToken ct = default)
    {
        var (rows, built) = await SelectJournalAsync(filter, await trees.LoadAsync(ct), ct);
        var marks = await checks.LoadAsync(CheckedReport.Journal, filter.IsChecked, filter.AllUsersChecks, ct);
        var result = ToEntries(rows, built, filter).Where(e => marks.IsWanted(e.Id)).Select(e => e with { Check = marks.Of(e.Id) }).ToList();
        return new JournalReport(result, result.Sum(e => e.Debit), result.Sum(e => e.Credit));
    }

    public async Task<IReadOnlyList<JournalAccountRow>> GetJournalAccountsAsync(JournalFilter filter, CancellationToken ct = default)
    {
        var tree = await trees.LoadAsync(ct);
        var (_, built) = await SelectJournalAsync(filter, tree, ct);
        var marks = await checks.LoadAsync(CheckedReport.Journal, filter.IsChecked, filter.AllUsersChecks, ct);
        return [.. built.Where(l => marks.IsWanted(l.EntryId)).GroupBy(l => (l.AccountId, l.CurrencyId, IsDebit: l.Debit > 0))
            .Select(g => new JournalAccountRow(g.Key.AccountId, g.First().AccountCode, g.First().AccountName, tree.Cards.GetValueOrDefault(g.Key.AccountId) is { } card ? tree.ParentOf(card) : Guid.Empty,
                g.Key.CurrencyId, g.First().CurrencyCode, g.Sum(l => l.Debit), g.Sum(l => l.Credit), g.Sum(l => l.OwnDebit), g.Sum(l => l.OwnCredit)))
            .OrderBy(r => r.Code, StringComparer.Ordinal).ThenBy(r => r.CurrencyCode, StringComparer.Ordinal).ThenByDescending(r => r.Debit)];
    }

    private async Task<(List<EntryRow> Rows, List<ReportLine> Lines)> SelectJournalAsync(JournalFilter f, AccountTree tree, CancellationToken ct)
    {
        var rows = await lines.SelectAsync(f, ct);
        if (f.From is { } from)
        {
            var start = from.Date;
            rows = rows.Where(r => r.EntryDate >= start);
        }
        if (f.To is { } to)
        {
            var end = EntryLines.NextDay(to);
            rows = rows.Where(r => r.EntryDate < end);
        }
        if (f.PostedFrom is { } postedFrom)
            rows = rows.Where(r => !r.IsPosted || r.PostedDate >= postedFrom);
        if (f.NumberFrom is { } numberFrom)
            rows = rows.Where(r => r.EntryNumber >= numberFrom);
        if (f.NumberTo is { } numberTo)
            rows = rows.Where(r => r.EntryNumber <= numberTo);
        var loaded = await rows.ToListAsync(ct);
        var built = await reportLines.BuildAsync(loaded, tree, await currencies.ConverterAsync(f.CurrencyId, ct), ct);
        if (f.AmountFrom is not null || f.AmountTo is not null)
            built = built.FindAll(l => (f.AmountSide != BalanceSide.Credit && IsWanted(l.Debit)) || (f.AmountSide != BalanceSide.Debit && IsWanted(l.Credit)));
        return (loaded, built);

        bool IsWanted(decimal amount) => amount != 0 && (f.AmountFrom is null || amount >= f.AmountFrom) && (f.AmountTo is null || amount <= f.AmountTo);
    }

    private static List<JournalReportEntry> ToEntries(List<EntryRow> rows, List<ReportLine> built, JournalFilter? f)
    {
        var numbers = rows.ToDictionary(r => r.Line.Id, r => r.Line.Number);
        var heads = rows.DistinctBy(r => r.EntryId).ToDictionary(r => r.EntryId);
        var result = built.GroupBy(l => l.EntryId).Select(g =>
        {
            var (head, first) = (heads[g.Key], g.First());
            return new JournalReportEntry(head.EntryId, head.EntryNumber, head.EntryDate, head.IsPosted, first.PostedDate, head.EntryNotes, head.BranchId, first.BranchName,
                first.Origin, g.Sum(l => l.Debit), g.Sum(l => l.Credit), [.. g.OrderBy(l => numbers[l.LineId])]);
        });
        var sorted = f?.ByBranch == true ? result.OrderBy(e => e.BranchName, StringComparer.Ordinal) : result.OrderBy(_ => 0);
        return f?.ByNumber == true
            ? [.. sorted.ThenBy(e => e.Number).ThenBy(e => e.Origin.Number).ThenBy(e => e.Date)]
            : [.. sorted.ThenBy(e => e.Date).ThenBy(e => e.Number).ThenBy(e => e.Origin.Number)];
    }

    // ── الصندوق في يوم ───────────────────────────────────────────────────────

    public async Task<CashDay> GetCashDayAsync(Guid accountId, DateTime date, Guid? currencyId = null, CancellationToken ct = default)
    {
        var tree = await trees.LoadAsync(ct);
        var card = tree.Cards.GetValueOrDefault(accountId) ?? throw RepositoryExtensions.NotFound<Account>();
        var ids = tree.Walk(accountId).ConvertAll(p => p.Card.Id);
        var (start, end) = (date.Date, EntryLines.NextDay(date));
        var convert = await currencies.ConverterAsync(currencyId, ct);
        var all = await lines.SelectAsync(new EntryReportFilter(), ct);

        var previous = (await EntryLines.SumAsync(all.Where(r => ids.Contains(r.Line.AccountId) && r.Line.Date < start), ct))
            .Sum(s => convert(s.Debit - s.Credit, s.CurrencyId, s.Rate, s.Date));
        var touched = all.Where(r => ids.Contains(r.Line.AccountId) && r.Line.Date >= start && r.Line.Date < end).Select(r => r.EntryId);
        var rows = await all.Where(r => touched.Contains(r.EntryId)).ToListAsync(ct);
        var built = await reportLines.BuildAsync(rows, tree, convert, ct);
        var own = built.FindAll(l => ids.Contains(l.AccountId) && l.Date >= start && l.Date < end);
        return new CashDay(card.Id, card.Code, card.Name, start, previous, own.Sum(l => l.Debit), own.Sum(l => l.Credit), ToEntries(rows, built, null));
    }

    // ── حدود القيود ورصيد زبون الفاتورة ──────────────────────────────────────

    public async Task<EntryRange> GetEntryRangeAsync(CancellationToken ct = default)
    {
        var all = entries.Query();
        return new EntryRange(await all.MinAsync(e => (int?)e.Number, ct), await all.MaxAsync(e => (int?)e.Number, ct),
            await all.MinAsync(e => (DateTime?)e.Date, ct), await all.MaxAsync(e => (DateTime?)e.Date, ct));
    }

    public async Task<BillAccountBalance> GetBillBalanceAsync(Guid billId, Guid? currencyId = null, CancellationToken ct = default)
    {
        var bill = await bills.GetRequiredAsync(billId, ct);
        await access.EnsureAsync(await billTypes.GetRequiredAsync(bill.BillTypeId, ct), DocumentAccess.BrowseOf(bill), bill, ct);
        var customer = await customers.GetRequiredAsync(bill.CustomerId, ct);
        var wanted = currencyId is { } id && id != Guid.Empty ? id : bill.CurrencyId;
        var convert = await currencies.ConverterAsync(wanted, ct);
        var end = EntryLines.NextDay(bill.Date);
        var accountId = customer.AccountId;
        var rows = (await lines.SelectAsync(new EntryReportFilter(), ct, reading: EntryReading.Balances)).Where(r => r.Line.AccountId == accountId && r.Line.Date < end);
        var pending = sources.Query().Where(s => cheques.Query().Any(c => c.Id == s.SourceId && c.State == ChequeState.Pending)).Select(s => s.JournalEntryId);

        var total = await SumAsync(rows);
        var ofCheques = await SumAsync(rows.Where(r => pending.Contains(r.EntryId)));
        return new BillAccountBalance(accountId, wanted, total - ofCheques, ofCheques);

        async Task<decimal> SumAsync(IQueryable<EntryRow> selected) =>
            (await EntryLines.SumAsync(selected, ct)).Sum(s => convert(s.Debit - s.Credit, s.CurrencyId, s.Rate, s.Date));
    }
}
