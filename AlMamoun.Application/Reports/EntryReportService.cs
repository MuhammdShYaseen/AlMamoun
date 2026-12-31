using AlMamoun.Application.Currencies;
using AlMamoun.Contracts.DTOs.Reports;
using AlMamoun.Domain.Settings;
using AlMamoun.Kernel.Rules;

namespace AlMamoun.Application.Reports;

/// <summary>
/// أرصدة القيود ودفاترها حسب أي أبعاد. المصدر: repCostBal و RepCostTrial و repAnnualTrialJobCost و repBranchesMovement و repCurBal، و RepCostGL و repCurGL.
/// </summary>
public sealed class EntryReportService(
    IRepository<Option> options, EntryLines lines, ReportLines reportLines, AccountTrees trees, EntryKeyCards keyCards, CurrencyService currencies) : IEntryReportService
{
    private sealed class Totals(int periods)
    {
        public decimal PreviousDebit, PreviousCredit, Debit, Credit, OwnPrevious, OwnDebit, OwnCredit;
        public readonly decimal[] Debits = new decimal[periods], Credits = new decimal[periods];

        public bool HasMovement => PreviousDebit + PreviousCredit + Debit + Credit > Tolerance.Price;
    }

    public async Task<EntryBalancesReport> GetBalancesAsync(EntryBalancesFilter f, CancellationToken ct = default)
    {
        var periods = await PeriodsAsync(f, ct);
        // بداية أول فترة هي بداية المدة
        if (periods.Count > 0)
            f = f with { From = periods[0].Start, To = periods[^1].End };
        var places = (await trees.LoadAsync(ct)).Walk(f.AccountId);
        var keys = await keyCards.LoadAsync(f.By, f.RollUp, places, f.CostCenterId, ct);
        var convert = await currencies.ConverterAsync(f.CurrencyId, ct);
        var sums = await EntryLines.SumAsync(EntryLines.Within(await SelectAsync(f, f.AccountId, f.LineCurrencyId, places,
            f.By is not { Count: > 0 } wanted || wanted.Contains(EntryDimension.CostCenter), ct), f, withPrevious: true), ct);

        var all = new Totals(0);
        var groups = new Dictionary<EntryKey[], Totals>(EntryKeys.Comparer.Instance);
        foreach (var s in sums)
        {
            var (debit, credit) = (convert(s.Debit, s.CurrencyId, s.Rate, s.Date), convert(s.Credit, s.CurrencyId, s.Rate, s.Date));
            var rate = s.Rate == 0 ? 1 : s.Rate;
            var isPrevious = f.From is { } from && s.Date < from.Date;
            var index = isPrevious ? -1 : periods.FindLastIndex(p => p.Start <= s.Date.Date);
            Add(all, s, debit, credit, rate, isPrevious, -1);
            foreach (var key in keys.Of(s))
            {
                if (!groups.TryGetValue(key, out var own))
                    groups[key] = own = new Totals(periods.Count);
                Add(own, s, debit, credit, rate, isPrevious, index);
            }
        }
        if (f.ShowEmpty && (f.By is not { Count: > 0 } by || (by.Count == 1 && EntryKeys.IsTree(by[0]))))
            foreach (var key in keys.All)
                groups.TryAdd([key], new Totals(periods.Count));

        var hasOwn = f.LineCurrencyId is not null || f.By?.Contains(EntryDimension.Currency) == true;
        var rows = groups.Where(g => g.Value.HasMovement ? f.ShowBalanced || Math.Abs(BalanceOf(g.Value)) > Tolerance.Price : f.ShowEmpty)
            .Where(g => !(f.RollUp && f.MaxLevel > 0 && g.Key.Any(k => k.Level >= f.MaxLevel)))
            .Where(g => !(f.HideUnassigned && g.Key.Any(k => EntryKeys.IsTree(k.Dimension) && k.Id == Guid.Empty)));
        return new EntryBalancesReport([.. periods.Select((p, i) => new MovementPeriod(i + 1, p.Start, p.End))], [.. keys.InOrder(rows, g => g.Key).Select(g =>
        {
            var t = g.Value;
            return new EntryBalanceRow(g.Key, t.PreviousDebit, t.PreviousCredit, t.Debit, t.Credit, [.. t.Debits.Zip(t.Credits, (d, c) => new MovementCell(d, c))],
                hasOwn ? new OwnAmounts(t.OwnPrevious, t.OwnDebit, t.OwnCredit) : null);
        })], all.PreviousDebit, all.PreviousCredit, all.Debit, all.Credit);

        static decimal BalanceOf(Totals t) => t.PreviousDebit - t.PreviousCredit + t.Debit - t.Credit;
    }

    private static void Add(Totals t, LineSum s, decimal debit, decimal credit, decimal rate, bool isPrevious, int period)
    {
        if (isPrevious)
        {
            t.PreviousDebit += debit;
            t.PreviousCredit += credit;
            t.OwnPrevious += (s.Debit - s.Credit) / rate;
            return;
        }
        t.Debit += debit;
        t.Credit += credit;
        t.OwnDebit += s.Debit / rate;
        t.OwnCredit += s.Credit / rate;
        if (period < 0)
            return;
        t.Debits[period] += debit;
        t.Credits[period] += credit;
    }

    private async Task<List<DatePeriod>> PeriodsAsync(EntryBalancesFilter f, CancellationToken ct)
    {
        if (f.Period is null && f.PeriodStarts is not { Count: > 0 })
            return [];
        if (f.To is not { } to || (f.From is null && f.PeriodStarts is not { Count: > 0 }))
            throw new DomainException("Period", Messages.ReportPeriodRequired);
        return f.PeriodStarts is { Count: > 0 } starts ? ReportPeriods.Split(starts, to)
            : ReportPeriods.Split(f.Period!.Value, f.From!.Value, to, await options.GetFirstDayOfWeekAsync(ct));
    }

    private async Task<IQueryable<EntryRow>> SelectAsync(EntryReportFilter f, Guid? accountId, Guid? lineCurrencyId, List<AccountPlace> places, bool byCenter, CancellationToken ct)
    {
        var rows = await lines.SelectAsync(f, ct, byCenter: byCenter);
        if (accountId is not null && accountId != Guid.Empty)
        {
            var ids = places.ConvertAll(p => p.Card.Id);
            rows = rows.Where(r => ids.Contains(r.Line.AccountId));
        }
        return lineCurrencyId is null ? rows : rows.Where(r => r.Line.CurrencyId == lineCurrencyId);
    }

    // ── الدفتر ───────────────────────────────────────────────────────────────

    public async Task<IReadOnlyList<EntryLedgerGroup>> GetLedgerAsync(EntryLedgerFilter f, CancellationToken ct = default)
    {
        if (f.From?.Date > f.To?.Date)
            throw new DomainException("Period", Messages.PeriodEndBeforeStart);
        var tree = await trees.LoadAsync(ct);
        var places = tree.Walk(f.AccountId);
        var keys = await keyCards.LoadAsync([f.By], false, places, f.CostCenterId, ct);
        var convert = await currencies.ConverterAsync(f.CurrencyId, ct);
        var all = EntryLines.Within(await SelectAsync(f, f.AccountId, f.LineCurrencyId, places, f.By == EntryDimension.CostCenter, ct), new EntryReportFilter { To = f.To });

        var (from, postedFrom) = (f.From?.Date, f.PostedFrom);
        var previous = from is null && postedFrom is null ? [] : (await EntryLines.SumAsync(all.Where(r =>
                (from != null && r.Line.Date < from) || (postedFrom != null && r.IsPosted && r.PostedDate < postedFrom)), ct))
            .GroupBy(s => keys.Of(s).Single()[0]).ToDictionary(g => g.Key, g => (Balance: g.Sum(s => convert(s.Debit - s.Credit, s.CurrencyId, s.Rate, s.Date)),
                Own: g.Sum(s => (s.Debit - s.Credit) / (s.Rate == 0 ? 1 : s.Rate))));
        var rows = await EntryLines.Within(all, f).OrderBy(r => r.Line.Date).ThenBy(r => r.EntryNumber).ThenBy(r => r.Line.Number).ToListAsync(ct);
        var built = (await reportLines.BuildAsync(rows, tree, convert, ct)).Zip(rows, (line, row) =>
                (Line: line, Key: keys.Of(line.AccountId, line.CostCenterId, line.BranchId, line.CurrencyId, row.TypeId, line.Class).Single()[0]))
            .ToLookup(x => x.Key, x => x.Line);

        var hasOwn = f.By == EntryDimension.Currency || f.LineCurrencyId is not null;
        return [.. keys.InOrder(built.Select(g => g.Key).Union(previous.Keys), k => [k]).Select(key =>
        {
            var before = previous.GetValueOrDefault(key);
            var (balance, own) = before;
            var ledger = built[key].Select(l => new EntryLedgerRow(l, balance += l.Debit - l.Credit, hasOwn ? own += l.OwnDebit - l.OwnCredit : null)).ToList();
            return new EntryLedgerGroup(key, before.Balance, ledger.Sum(r => r.Line.Debit), ledger.Sum(r => r.Line.Credit),
                hasOwn ? new OwnAmounts(before.Own, ledger.Sum(r => r.Line.OwnDebit), ledger.Sum(r => r.Line.OwnCredit)) : null, ledger);
        })];
    }
}
