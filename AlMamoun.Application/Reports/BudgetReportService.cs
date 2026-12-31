using AlMamoun.Application.Currencies;
using AlMamoun.Application.Settings;
using AlMamoun.Contracts.DTOs.Reports;
using AlMamoun.Domain.Accounting.Budgets;
using AlMamoun.Domain.Settings;
using AlMamoun.Kernel.Rules;

namespace AlMamoun.Application.Reports;

/// <summary>
/// الموازنات مقابل الحركة، والأرصدة مقابل السقوف. المصدر: repAccCostBudget و repAccBudgetRelRep، و repBudget.
/// الأصل لا يجمع في موازنة الحساب الرئيسي أو المركز الرئيسي إلا بعض ما تحتهما، وهنا كل ما تحتهما كما في فحص التجاوز.
/// </summary>
public sealed class BudgetReportService(
    IRepository<AccountBudget> budgets,
    IRepository<BudgetPeriod> periods,
    IRepository<CostCenterBudgetOrder> centerOrders,
    IRepository<Option> options,
    EntryLines lines,
    AccountTrees trees,
    StockNames names,
    CardScope scope,
    CurrencyService currencies) : IBudgetReportService
{
    /// <summary>سطر موازنة في التقرير، والمدة التي يُقارن بحركتها.</summary>
    private sealed record Wanted(AccountBudget Budget, AccountBudgetLine Line, BudgetPeriod? Period);

    public async Task<BudgetReport> GetBudgetsAsync(BudgetReportFilter f, CancellationToken ct = default)
    {
        var allPeriods = await periods.Query().AsNoTracking().ToDictionaryAsync(p => p.Id, ct);
        var wantedPeriod = f.PeriodId is { } periodId && periodId != Guid.Empty ? allPeriods.GetValueOrDefault(periodId) ?? throw RepositoryExtensions.NotFound<BudgetPeriod>() : null;
        var (from, to) = wantedPeriod is null ? (f.From?.Date, f.To?.Date) : (wantedPeriod.StartDate, wantedPeriod.EndDate);
        if (from > to)
            throw new DomainException("Period", Messages.PeriodEndBeforeStart);

        var tree = await trees.LoadAsync(ct);
        var centers = await names.LoadVisibleAsync(StockDimension.CostCenter, ct);
        var branches = await names.LoadAsync(StockDimension.Branch, ct);
        var accountsAbove = Above(id => tree.Cards.TryGetValue(id, out var c) ? c.ParentId : null);
        var centersAbove = Above(id => centers.TryGetValue(id, out var c) ? c.ParentId : null);
        var accountIds = tree.Walk(f.AccountId).Select(p => p.Card.Id).ToHashSet();
        var centerIds = f.CostCenterId is { } centerId && centerId != Guid.Empty ? (await scope.OfCostCenterAsync(centerId, ct)).ToHashSet() : null;

        var wanted = (await budgets.Query().AsNoTracking().ToListAsync(ct)).Where(b => accountIds.Contains(b.AccountId))
            .SelectMany(b => b.Lines.Select(l => new Wanted(b, l, allPeriods.GetValueOrDefault(l.PeriodId))))
            .Where(w => (w.Line.CostCenterId == Guid.Empty || centers.ContainsKey(w.Line.CostCenterId)) && centerIds?.Contains(w.Line.CostCenterId) != false
                && (f.BranchId is null || w.Line.BranchId == Guid.Empty || w.Line.BranchId == f.BranchId)
                && (w.Period is null || ((from is null || w.Period.StartDate >= from) && (to is null || w.Period.EndDate <= to)))).ToList();

        var filter = new EntryReportFilter { To = to, CostCenterId = f.CostCenterId, BranchId = f.BranchId, Posting = f.IncludeUnposted ? EntryPosting.All : EntryPosting.Posted };
        var convert = await currencies.ConverterAsync(f.CurrencyId, ct);
        var moves = (await EntryLines.SumAsync(EntryLines.Within(await lines.SelectAsync(filter, ct, byCenter: true), filter with { From = from }), ct)).FindAll(s => accountIds.Contains(s.AccountId));
        var baseId = (await currencies.ResolveAsync(null, null, to ?? DateTime.Today, ct)).Id;

        var rows = new List<BudgetReportRow>();
        if (f.Rows != BudgetRows.Unbudgeted)
            rows.AddRange(wanted.Select(w =>
            {
                var own = moves.FindAll(s => IsIn(w, s));
                return ToRow(w.Budget.Id, w.Budget.AccountId, w.Line.CostCenterId, w.Period, w.Line.BranchId, ToReport(w.Line.Debit), ToReport(w.Line.Credit), own,
                    wanted.Exists(o => o != w && Covers(o, w)));
            }).Where(r => (!f.UsedOnly || r.ActualDebit + r.ActualCredit > Tolerance.Price) && (!f.ExceededOnly || r.ExceededBy > Tolerance.Price)));
        if (f.Rows != BudgetRows.Budgeted && !f.ExceededOnly)
            rows.AddRange(moves.Where(s => !wanted.Exists(w => IsIn(w, s))).GroupBy(s => (s.AccountId, s.CostCenterId, s.BranchId))
                .Select(g => ToRow(Guid.Empty, g.Key.AccountId, g.Key.CostCenterId, null, g.Key.BranchId, 0, 0, [.. g], false)));

        // الترتيب المحفوظ لعرض مراكز الموازنات، ثم الرمز لما ليس فيه
        var orderOf = (await centerOrders.Query().AsNoTracking().ToListAsync(ct)).DistinctBy(o => o.CostCenterId).ToDictionary(o => o.CostCenterId, o => o.Number);
        var total = rows.FindAll(r => !r.IsIncluded);
        return new BudgetReport([.. rows.OrderBy(r => r.AccountCode, StringComparer.Ordinal).ThenBy(r => orderOf.GetValueOrDefault(r.CostCenterId, int.MaxValue))
            .ThenBy(r => r.CostCenterCode, StringComparer.Ordinal).ThenBy(r => r.Start ?? DateTime.MinValue).ThenBy(r => r.BranchName, StringComparer.CurrentCulture)],
            total.Sum(r => r.Budget), total.Sum(r => r.Actual));

        decimal ToReport(decimal amount) => convert(amount, baseId, 1, to ?? DateTime.Today);

        // الموازنة بلا مركز تخص الحركات التي لا مركز لها وحدها
        bool IsIn(Wanted w, LineSum s) => accountsAbove(s.AccountId).Contains(w.Budget.AccountId)
            && (w.Line.CostCenterId == s.CostCenterId || centersAbove(s.CostCenterId).Contains(w.Line.CostCenterId))
            && (w.Line.BranchId == Guid.Empty || w.Line.BranchId == s.BranchId) && (w.Period?.Contains(s.Date) ?? true);

        bool Covers(Wanted outer, Wanted inner) => accountsAbove(inner.Budget.AccountId).Contains(outer.Budget.AccountId)
            && (outer.Line.CostCenterId == inner.Line.CostCenterId || centersAbove(inner.Line.CostCenterId).Contains(outer.Line.CostCenterId))
            && (outer.Line.BranchId == Guid.Empty || outer.Line.BranchId == inner.Line.BranchId)
            && (outer.Period is null || (inner.Period is { } p && outer.Period.Contains(p.StartDate) && outer.Period.Contains(p.EndDate)));

        BudgetReportRow ToRow(Guid budgetId, Guid accountId, Guid costCenterId, BudgetPeriod? period, Guid branchId, decimal debit, decimal credit, List<LineSum> own, bool isIncluded)
        {
            var (account, center) = (tree.Cards[accountId], centers.GetValueOrDefault(costCenterId));
            return new BudgetReportRow(budgetId, accountId, account.Code, account.Name, costCenterId, center?.Code ?? "", center?.Name ?? "", period?.Id ?? Guid.Empty,
                period is null ? "" : LocalName.Of(period.Name, period.LatinName), period?.StartDate ?? from, period?.EndDate ?? to, branchId, StockReportService.NameOf(branches, branchId),
                debit, credit, own.Sum(s => convert(s.Debit, s.CurrencyId, s.Rate, s.Date)), own.Sum(s => convert(s.Credit, s.CurrencyId, s.Rate, s.Date)), isIncluded);
        }
    }

    /// <summary>البطاقة وما فوقها، محفوظة لأنها تُسأل كثيراً.</summary>
    private static Func<Guid, HashSet<Guid>> Above(Func<Guid, Guid?> parentOf)
    {
        var known = new Dictionary<Guid, HashSet<Guid>>();
        return id => known.TryGetValue(id, out var above) ? above : known[id] = Hierarchy.WithParents(id, parentOf);
    }

    // ── السقوف ───────────────────────────────────────────────────────────────

    public async Task<AccountLimitsReport> GetLimitsAsync(AccountLimitsFilter f, CancellationToken ct = default)
    {
        var to = (f.To ?? DateTime.Today).Date;
        if (f.Period is not null && f.From is null)
            throw new DomainException("Period", Messages.ReportPeriodRequired);
        if (f.From?.Date > to)
            throw new DomainException("Period", Messages.PeriodEndBeforeStart);
        List<DatePeriod> split = f.Period is { } period ? ReportPeriods.Split(period, f.From!.Value, to, await options.GetFirstDayOfWeekAsync(ct)) : [];
        var cards = (await trees.LoadAsync(ct)).Walk(f.AccountId).Where(p => p.IsLeaf && p.Card.LimitSide != BalanceLimitSide.None && (f.Side is null || p.Card.LimitSide == f.Side))
            .Select(p => p.Card).ToList();
        var ids = cards.ConvertAll(c => c.Id);
        var filter = new EntryReportFilter { To = to, Posting = f.IncludeUnposted ? EntryPosting.All : EntryPosting.Posted };
        var convert = await currencies.ConverterAsync(f.CurrencyId, ct);
        var sums = (await EntryLines.SumAsync(EntryLines.Within(await lines.SelectAsync(filter, ct, reading: EntryReading.Balances), filter).Where(r => ids.Contains(r.Line.AccountId)), ct)).ToLookup(s => s.AccountId);
        return new AccountLimitsReport([.. split.Select((p, i) => new MovementPeriod(i + 1, p.Start, p.End))], [.. cards.Select(c =>
        {
            var limit = convert(c.Limit, c.CurrencyId, c.CurrencyRate, to);
            var own = sums[c.Id].Select(s => (s.Date, Net: convert(s.Debit - s.Credit, s.CurrencyId, s.Rate, s.Date) * (c.LimitSide == BalanceLimitSide.Credit ? -1 : 1))).ToList();
            var previous = own.Where(s => s.Date < f.From?.Date).Sum(s => s.Net);
            var movement = own.Sum(s => s.Net) - previous;
            var balance = previous;
            var cells = split.ConvertAll(p =>
            {
                var moved = own.Where(s => p.Includes(s.Date)).Sum(s => s.Net);
                balance += moved;
                return new AccountLimitCell(moved, balance, PercentOf(balance, limit), limit - balance);
            });
            return new AccountLimitRow(c.Id, c.Code, c.Name, c.LimitSide, limit, previous, movement, PercentOf(previous + movement, limit), cells);
        }).Where(r => !f.ExceededOnly || r.Remaining < -Tolerance.Price)]);

        static decimal PercentOf(decimal balance, decimal limit) => limit == 0 ? 0 : balance / limit * 100;
    }
}
