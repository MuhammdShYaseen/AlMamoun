using AlMamoun.Application.Currencies;
using AlMamoun.Contracts.DTOs.Reports;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Accounting.CostCenters;
using AlMamoun.Domain.Accounting.Currencies;
using AlMamoun.Domain.Accounting.JournalEntries;
using AlMamoun.Domain.Customers;
using AlMamoun.Domain.Settings;
using AlMamoun.Kernel.Rules;

namespace AlMamoun.Application.Reports;

/// <summary>
/// أرصدة الحسابات وحركتها. المصدر: repTrialBal و repAccBalRep و repGetAccBalLists و prcWorkSheet، و repAccMove و repAccDebitCreditMonthlyTree، و repAccTree
/// و GetAccountsListWithDetails، و GetAccountDetailedBalance و prcGetCashBalance، و repCashContraMovement، و repGetFavoriteAccounts.
/// </summary>
public sealed class AccountReportService(
    IRepository<JournalEntry> entries,
    IRepository<JournalEntrySource> sources,
    IRepository<BalanceSheetSection> sections,
    IRepository<Customer> customers,
    IRepository<CostCenter> costCenters,
    IRepository<Currency> allCurrencies,
    IRepository<FavoriteAccount> favorites,
    IRepository<Option> options,
    EntryLines lines,
    AccountTrees trees,
    CardScope scope,
    CurrencyService currencies,
    ICurrentUser currentUser) : IAccountReportService
{
    // ── الأرصدة ──────────────────────────────────────────────────────────────

    /// <summary>أرقام حساب. رصيدا الأب المدين والدائن يُجمعان كل وحده، كالأصل.</summary>
    private sealed class Totals
    {
        public decimal PreviousDebit, PreviousCredit, PreviousDebitBalance, PreviousCreditBalance, Debit, Credit, DebitBalance, CreditBalance, Own, OwnPrevious;

        public bool HasMovement => PreviousDebit + PreviousCredit + Debit + Credit > Tolerance.Price;
        public decimal Balance => PreviousDebit - PreviousCredit + Debit - Credit;

        public Totals Settle()
        {
            (PreviousDebitBalance, PreviousCreditBalance) = Split(PreviousDebit - PreviousCredit);
            (DebitBalance, CreditBalance) = Split(Debit - Credit);
            return this;
        }

        private static (decimal, decimal) Split(decimal balance) => (Math.Max(balance, 0), Math.Max(-balance, 0));

        public void Add(Totals o)
        {
            PreviousDebit += o.PreviousDebit;
            PreviousCredit += o.PreviousCredit;
            PreviousDebitBalance += o.PreviousDebitBalance;
            PreviousCreditBalance += o.PreviousCreditBalance;
            Debit += o.Debit;
            Credit += o.Credit;
            DebitBalance += o.DebitBalance;
            CreditBalance += o.CreditBalance;
        }
    }

    public async Task<AccountBalancesReport> GetBalancesAsync(AccountBalancesFilter f, CancellationToken ct = default)
    {
        if (f.FixedRate is <= 0)
            throw new DomainException("CurrencyRate", Messages.RateNotPositive);
        var tree = await trees.LoadAsync(ct);
        var places = tree.Walk(f.AccountId);
        var customerOf = (await customers.Query().Where(c => c.AccountId != Guid.Empty).Select(c => new { c.Id, c.AccountId }).ToListAsync(ct))
            .DistinctBy(c => c.AccountId).ToDictionary(c => c.AccountId, c => c.Id);
        var sectionNames = await sections.Query().Select(s => new { s.Id, s.Name, s.LatinName }).ToDictionaryAsync(s => s.Id, s => LocalName.Of(s.Name, s.LatinName), ct);
        var wanted = places.Select(p => p.Card).Where(c => IsWanted(c, f, tree, customerOf)).ToDictionary(c => c.Id);
        var fixedRate = f.FixedRate;
        var currencyConvert = await currencies.ConverterAsync(f.CurrencyId, ct);
        var convert = fixedRate is { } rate ? (amount, _, _, _) => amount / rate : currencyConvert;

        var rows = await SelectAsync(f, ct);
        var own = await OwnTotalsAsync(rows, f, wanted, convert, ct);
        var totals = places.ToDictionary(p => p.Card.Id, _ => new Totals());
        foreach (var (key, sum) in own)
            totals[key.AccountId].Add(sum);
        foreach (var place in Enumerable.Reverse(places).Where(p => p.ParentId != Guid.Empty))
            totals[place.ParentId].Add(totals[place.Card.Id]);

        var last = f.WithLastMovements ? await LastMovementsAsync(rows, f, wanted, convert, ct) : [];
        var limitDate = f.To ?? DateTime.Today;
        var leavesOnly = f.LeavesOnly || f.Side != BalanceSide.Both || f.OverLimitOnly;
        var result = new List<AccountBalanceRow>();
        foreach (var place in places.Where(p => (p.IsLeaf && wanted.ContainsKey(p.Card.Id)) || (!p.IsLeaf && !leavesOnly)))
        {
            // الأب الذي لا يظهر تحته حساب مطلوب يظهر فقط إذا طُلب الفارغ دون شروط على الحسابات
            if (!place.IsLeaf && !totals[place.Card.Id].HasMovement && !(f.ShowEmpty && wanted.ContainsKey(place.Card.Id)))
                continue;
            if (f.PerClass && place.IsLeaf && own.Keys.Where(k => k.AccountId == place.Card.Id).ToList() is { Count: > 0 } classes)
                result.AddRange(classes.OrderBy(k => k.Class, StringComparer.Ordinal).Select(k => ToRow(place, own[k], k.Class)));
            else
                result.Add(ToRow(place, totals[place.Card.Id], null));
        }
        if (f.ShowComposite && f.AccountId is null)
            result.AddRange(tree.Composites.Select(c =>
            {
                var sum = new Totals();
                foreach (var place in tree.Walk(c.Id))
                    foreach (var (_, value) in own.Where(o => o.Key.AccountId == place.Card.Id))
                        sum.Add(value);
                return ToRow(new AccountPlace(c, Guid.Empty, 0, false), sum, null);
            }));

        result = result.FindAll(r => IsShown(r, f));
        var leaves = result.FindAll(r => r.IsLeaf && r.Type != AccountType.Composite);
        var shown = f.MaxLevel > 0 && !leavesOnly ? result.FindAll(r => r.Level < f.MaxLevel) : result;
        if (f.Customers == false)
            shown = shown.FindAll(r => r.CustomerId == Guid.Empty);
        return new AccountBalancesReport(shown, leaves.Sum(r => r.PreviousDebit), leaves.Sum(r => r.PreviousCredit), leaves.Sum(r => r.PreviousDebitBalance),
            leaves.Sum(r => r.PreviousCreditBalance), leaves.Sum(r => r.Debit), leaves.Sum(r => r.Credit), leaves.Sum(r => r.DebitBalance), leaves.Sum(r => r.CreditBalance));

        AccountBalanceRow ToRow(AccountPlace place, Totals t, string? lineClass)
        {
            var c = place.Card;
            decimal? limit = place.IsLeaf && c.LimitSide != BalanceLimitSide.None ? currencyConvert(c.Limit, c.CurrencyId, c.CurrencyRate, limitDate) : null;
            var moved = last.GetValueOrDefault(c.Id);
            return new AccountBalanceRow
            {
                AccountId = c.Id, Code = c.Code, Name = c.Name, ParentId = place.ParentId, Level = place.Level, Type = c.Type, IsLeaf = place.IsLeaf, Class = lineClass,
                PreviousDebit = t.PreviousDebit, PreviousCredit = t.PreviousCredit, PreviousDebitBalance = t.PreviousDebitBalance, PreviousCreditBalance = t.PreviousCreditBalance,
                Debit = t.Debit, Credit = t.Credit, DebitBalance = t.DebitBalance, CreditBalance = t.CreditBalance, CurrencyId = c.CurrencyId,
                OwnBalance = f.WithOwnCurrency && place.IsLeaf ? OwnOf(place, lineClass, o => o.Own) : null,
                OwnPreviousBalance = f.WithOwnCurrency && place.IsLeaf ? OwnOf(place, lineClass, o => o.OwnPrevious) : null,
                LastDebit = moved?.Debit, LastCredit = moved?.Credit, LastPayment = moved?.Payment, CustomerId = customerOf.GetValueOrDefault(c.Id),
                Limit = limit, IsOverLimit = limit is { } max && max <= (c.LimitSide == BalanceLimitSide.Credit ? -t.Balance : t.Balance),
                Statement = StatementOf(c, tree), StatementLine = c.IncomeType, CashFlowActivity = c.Activity, SectionName = sectionNames.GetValueOrDefault(c.SectionId, "")
            };
        }

        decimal OwnOf(AccountPlace place, string? lineClass, Func<Totals, decimal> valueOf) =>
            own.Where(o => o.Key.AccountId == place.Card.Id && (lineClass is null || o.Key.Class == lineClass)).Sum(o => valueOf(o.Value));
    }

    private static FinancialStatement StatementOf(AccountCard card, AccountTree tree) =>
        tree.Cards.GetValueOrDefault(card.FinalAccountId) is { Type: AccountType.Final } final && Enum.IsDefined((FinancialStatement)final.IncomeType)
            ? (FinancialStatement)final.IncomeType : FinancialStatement.None;

    private static bool IsWanted(AccountCard c, AccountBalancesFilter f, AccountTree tree, Dictionary<Guid, Guid> customerOf) =>
        (f.AccountCurrencyId is null || c.CurrencyId == f.AccountCurrencyId)
        && (string.IsNullOrEmpty(f.AccountNotesContain) || c.Notes.Contains(f.AccountNotesContain, StringComparison.OrdinalIgnoreCase))
        && (string.IsNullOrEmpty(f.AccountNotesExclude) || !c.Notes.Contains(f.AccountNotesExclude, StringComparison.OrdinalIgnoreCase))
        && (f.UsesVat is null || c.UsesVat == f.UsesVat)
        && (f.Customers != true || customerOf.ContainsKey(c.Id))
        && (f.Statement is null || StatementOf(c, tree) == f.Statement)
        && (f.StatementLine is null || c.IncomeType == f.StatementLine)
        && (f.SectionId is null || c.SectionId == f.SectionId);

    private static bool IsShown(AccountBalanceRow r, AccountBalancesFilter f)
    {
        var moved = r.PreviousDebit + r.PreviousCredit + r.Debit + r.Credit > Tolerance.Price;
        // الأب رصيده صفر أحياناً وأرصدة أبنائه ليست صفراً، فيبقى معهم
        var isBalanced = r.PreviousDebitBalance + r.PreviousCreditBalance + r.DebitBalance + r.CreditBalance <= Tolerance.Price
            || (r.IsLeaf && Math.Abs(r.Balance) <= Tolerance.Price);
        return (moved ? f.ShowBalanced || !isBalanced : f.ShowEmpty)
            && (f.Side == BalanceSide.Both || (f.Side == BalanceSide.Debit ? r.Balance > Tolerance.Price : r.Balance < -Tolerance.Price))
            && (!f.OverLimitOnly || r.IsOverLimit);
    }

    private async Task<IQueryable<EntryRow>> SelectAsync(AccountBalancesFilter f, CancellationToken ct)
    {
        var rows = await lines.SelectAsync(f, ct);
        if (f.To is { } to)
        {
            var end = EntryLines.NextDay(to);
            rows = rows.Where(r => r.Line.Date < end);
        }
        if (f.PreviousFrom is { } previousFrom)
        {
            var start = previousFrom.Date;
            rows = rows.Where(r => r.Line.Date >= start);
        }
        if (f.PostedFrom is { } postedFrom)
            rows = rows.Where(r => !r.IsPosted || r.PostedDate >= postedFrom);
        if (f.NumberFrom is { } numberFrom)
            rows = rows.Where(r => r.EntryNumber >= numberFrom);
        if (f.NumberTo is { } numberTo)
            rows = rows.Where(r => r.EntryNumber <= numberTo);
        return rows;
    }

    /// <summary>أرقام كل حساب مطلوب مباشرة، دون ما تحته. الفئة null ما لم يُطلب التفصيل حسبها.</summary>
    private async Task<Dictionary<(Guid AccountId, string Class), Totals>> OwnTotalsAsync(
        IQueryable<EntryRow> rows, AccountBalancesFilter f, Dictionary<Guid, AccountCard> wanted, Func<decimal, Guid, decimal, DateTime, decimal> convert, CancellationToken ct)
    {
        var sums = (await EntryLines.SumAsync(rows, ct)).FindAll(s => wanted.ContainsKey(s.AccountId));
        var toOwn = new Dictionary<Guid, Func<decimal, Guid, decimal, DateTime, decimal>>();
        if (f.WithOwnCurrency)
            foreach (var id in sums.Select(s => wanted[s.AccountId].CurrencyId).Distinct())
                toOwn[id] = await currencies.ConverterAsync(id, ct);

        var result = new Dictionary<(Guid AccountId, string Class), Totals>();
        foreach (var s in sums)
        {
            var key = (s.AccountId, f.PerClass ? s.Class : "");
            if (!result.TryGetValue(key, out var t))
                result[key] = t = new Totals();
            var (debit, credit) = (convert(s.Debit, s.CurrencyId, s.Rate, s.Date), convert(s.Credit, s.CurrencyId, s.Rate, s.Date));
            var isPrevious = f.From is { } from && s.Date < from.Date;
            if (isPrevious)
                (t.PreviousDebit, t.PreviousCredit) = (t.PreviousDebit + debit, t.PreviousCredit + credit);
            else
                (t.Debit, t.Credit) = (t.Debit + debit, t.Credit + credit);
            if (!f.WithOwnCurrency)
                continue;
            var own = toOwn[wanted[s.AccountId].CurrencyId](s.Debit - s.Credit, s.CurrencyId, s.Rate, s.Date);
            t.Own += own;
            t.OwnPrevious += isPrevious ? own : 0;
        }
        foreach (var t in result.Values)
            t.Settle();
        return result;
    }

    private sealed record LastMovements(LastMovement? Debit, LastMovement? Credit, LastMovement? Payment);

    /// <summary>آخر الحركات في المدة كلها، والرصيد السابق منها.</summary>
    private async Task<Dictionary<Guid, LastMovements>> LastMovementsAsync(
        IQueryable<EntryRow> rows, AccountBalancesFilter f, Dictionary<Guid, AccountCard> wanted, Func<decimal, Guid, decimal, DateTime, decimal> convert, CancellationToken ct)
    {
        var vouchers = sources.Query().Where(s => s.SourceType == JournalEntrySourceType.PaymentVoucher).Select(s => s.JournalEntryId);
        var all = await rows.Select(r => new
        {
            r.Line.AccountId, r.Line.Date, r.EntryNumber, r.Line.Number, r.Line.Debit, r.Line.Credit, r.Line.CurrencyId, r.Line.CurrencyRate, IsVoucher = vouchers.Contains(r.EntryId)
        }).ToListAsync(ct);
        return all.Where(l => wanted.ContainsKey(l.AccountId)).GroupBy(l => l.AccountId).ToDictionary(g => g.Key, g =>
        {
            var sorted = g.OrderByDescending(l => l.Date).ThenByDescending(l => l.EntryNumber).ThenByDescending(l => l.Number).ToList();
            var (debit, credit, payment) = (sorted.Find(l => l.Debit > 0), sorted.Find(l => l.Credit > 0), sorted.Find(l => l.Credit > 0 && l.IsVoucher));
            return new LastMovements(
                debit is null ? null : new LastMovement(debit.Date, convert(debit.Debit, debit.CurrencyId, debit.CurrencyRate, debit.Date)),
                credit is null ? null : new LastMovement(credit.Date, convert(credit.Credit, credit.CurrencyId, credit.CurrencyRate, credit.Date)),
                payment is null ? null : new LastMovement(payment.Date, convert(payment.Credit, payment.CurrencyId, payment.CurrencyRate, payment.Date)));
        });
    }

    // ── الحركة حسب الفترات ───────────────────────────────────────────────────

    public async Task<AccountMovementReport> GetMovementAsync(AccountMovementFilter f, CancellationToken ct = default)
    {
        var periods = await PeriodsAsync(f, ct);
        var tree = await trees.LoadAsync(ct);
        var places = tree.Walk(f.AccountId);
        var ids = places.Select(p => p.Card.Id).ToHashSet();
        var convert = await currencies.ConverterAsync(f.CurrencyId, ct);
        var rows = await lines.SelectAsync(f, ct);
        var end = EntryLines.NextDay(periods[^1].End);
        rows = rows.Where(r => r.Line.Date < end);
        if (f.PostedFrom is { } postedFrom)
            rows = rows.Where(r => !r.IsPosted || r.PostedDate >= postedFrom);
        var sums = (await EntryLines.SumAsync(rows, ct)).FindAll(s => ids.Contains(s.AccountId));

        // لكل سطر في التقرير: الرصيد السابق، ثم مدين ودائن كل فترة
        var amounts = new Dictionary<Guid, (decimal Previous, decimal[] Debit, decimal[] Credit)>();
        foreach (var s in sums)
        {
            var key = f.PerCostCenter ? s.CostCenterId : f.PerAccount ? s.AccountId : Guid.Empty;
            var a = RowOf(key);
            var (debit, credit) = (convert(s.Debit, s.CurrencyId, s.Rate, s.Date), convert(s.Credit, s.CurrencyId, s.Rate, s.Date));
            var index = periods.FindLastIndex(p => p.Start <= s.Date.Date);
            if (index < 0)
                amounts[key] = (a.Previous + debit - credit, a.Debit, a.Credit);
            else
                (a.Debit[index], a.Credit[index]) = (a.Debit[index] + debit, a.Credit[index] + credit);
        }

        var headers = periods.Select((p, i) => new MovementPeriod(i + 1, p.Start, p.End)).ToList();
        if (f.PerCostCenter)
        {
            var centers = await costCenters.Query().Select(c => new { c.Id, c.Code, c.Name, c.LatinName, c.ParentId }).ToDictionaryAsync(c => c.Id, ct);
            return new AccountMovementReport(headers, [.. amounts.Keys.Select(id => centers.TryGetValue(id, out var c)
                    ? ToRow(id, c.Code, LocalName.Of(c.Name, c.LatinName), c.ParentId, 0, true) : ToRow(id, "", "", Guid.Empty, 0, true))
                .Where(IsShown).OrderBy(r => r.Code, StringComparer.Ordinal)]);
        }
        if (!f.PerAccount)
        {
            RowOf(Guid.Empty);
            var card = f.AccountId is { } id ? tree.Cards.GetValueOrDefault(id) : null;
            return new AccountMovementReport(headers, [ToRow(Guid.Empty, card?.Code ?? "", card?.Name ?? "", Guid.Empty, 0, true) with { Id = card?.Id ?? Guid.Empty }]);
        }

        foreach (var place in Enumerable.Reverse(places).Where(p => p.ParentId != Guid.Empty && amounts.ContainsKey(p.Card.Id)))
        {
            var (child, parent) = (amounts[place.Card.Id], RowOf(place.ParentId));
            for (var i = 0; i < periods.Count; i++)
                (parent.Debit[i], parent.Credit[i]) = (parent.Debit[i] + child.Debit[i], parent.Credit[i] + child.Credit[i]);
            amounts[place.ParentId] = (parent.Previous + child.Previous, parent.Debit, parent.Credit);
        }
        return new AccountMovementReport(headers, [.. places.Where(p => (p.IsLeaf || !f.LeavesOnly) && (f.MaxLevel <= 0 || f.LeavesOnly || p.Level < f.MaxLevel))
            .Select(p =>
            {
                RowOf(p.Card.Id);
                return ToRow(p.Card.Id, p.Card.Code, p.Card.Name, p.ParentId, p.Level, p.IsLeaf);
            }).Where(IsShown)]);

        (decimal Previous, decimal[] Debit, decimal[] Credit) RowOf(Guid key) =>
            amounts.TryGetValue(key, out var a) ? a : amounts[key] = (0, new decimal[periods.Count], new decimal[periods.Count]);

        MovementRow ToRow(Guid id, string code, string name, Guid parentId, int level, bool isLeaf)
        {
            var (previous, debit, credit) = amounts[id];
            return new MovementRow(id, code, name, parentId, level, isLeaf, previous, [.. debit.Zip(credit, (d, c) => new MovementCell(d, c))], debit.Sum(), credit.Sum());
        }

        bool IsShown(MovementRow r) => f.ShowEmpty || r.PreviousBalance != 0 || r.Debit != 0 || r.Credit != 0;
    }

    private async Task<List<DatePeriod>> PeriodsAsync(AccountMovementFilter f, CancellationToken ct)
    {
        if (f.To is not { } to || (f.From is null && f.PeriodStarts is not { Count: > 0 }))
            throw new DomainException("Period", Messages.ReportPeriodRequired);
        if (f.PeriodStarts is { Count: > 0 } starts)
            return ReportPeriods.Split(starts, to);
        // في الأصل: الأحد 1 وما بعده إلى السبت 7، و0 يعني السبت
        var stored = await options.OfFile().Where(o => o.Name == OptionNames.FirstDayOfWeek).Select(o => o.Value).FirstOrDefaultAsync(ct);
        DayOfWeek? firstDay = int.TryParse(stored, out var day) && day is >= 0 and <= 7 ? (DayOfWeek)((day + 6) % 7) : null;
        return ReportPeriods.Split(f.Period, f.From!.Value, to, firstDay);
    }

    // ── الشجرة ───────────────────────────────────────────────────────────────

    public async Task<IReadOnlyList<AccountTreeRow>> GetTreeAsync(Guid? accountId = null, Guid? finalAccountId = null, bool usedOnly = false, CancellationToken ct = default)
    {
        var tree = await trees.LoadAsync(ct);
        var places = tree.Walk(accountId);
        // الختامية والتجميعية والتوزيعية ليست تحت شجرة الحسابات العادية، فتأتي بعدها
        if (accountId is null)
            places.AddRange(tree.Cards.Values.Where(c => c.Type != AccountType.Normal).OrderBy(c => c.Code, StringComparer.Ordinal)
                .Select(c => new AccountPlace(c, tree.Cards.ContainsKey(c.ParentId) ? c.ParentId : Guid.Empty, 0, c.ChildrenCount == 0)));
        if (finalAccountId is { } finalId)
            places = places.FindAll(p => p.Card.FinalAccountId == finalId);
        if (usedOnly)
        {
            var used = (await entries.Query().SelectMany(e => e.Lines).Select(l => l.AccountId).Distinct().ToListAsync(ct)).ToHashSet();
            foreach (var place in Enumerable.Reverse(places))
                if (used.Contains(place.Card.Id) && place.ParentId != Guid.Empty)
                    used.Add(place.ParentId);
            places = places.FindAll(p => used.Contains(p.Card.Id));
        }
        var customerOf = (await customers.Query().Where(c => c.AccountId != Guid.Empty).Select(c => new { c.Id, c.AccountId, c.CustomerName, c.LatinName }).ToListAsync(ct))
            .DistinctBy(c => c.AccountId).ToDictionary(c => c.AccountId);
        return places.ConvertAll(p =>
        {
            var customer = customerOf.GetValueOrDefault(p.Card.Id);
            return new AccountTreeRow(p.Card.Id, p.Card.Code, p.Card.Name, p.Card.ParentId, tree.NameOf(p.Card.ParentId), p.Level, p.Card.Type, p.Card.ChildrenCount,
                p.Card.FinalAccountId, tree.NameOf(p.Card.FinalAccountId), customer?.Id ?? Guid.Empty,
                customer is null ? "" : LocalName.Of(customer.CustomerName, customer.LatinName), p.Card.IsSync);
        });
    }

    // ── الأرصدة حسب العملة ───────────────────────────────────────────────────

    public async Task<IReadOnlyList<CurrencyBalanceRow>> GetCurrencyBalancesAsync(
        Guid accountId, DateTime? to = null, bool includeUnposted = false, int? salesmanNumber = null, CancellationToken ct = default)
    {
        var tree = await trees.LoadAsync(ct);
        var places = tree.Walk(accountId);
        var ids = places.ConvertAll(p => p.Card.Id);
        var rows = (await lines.SelectAsync(new EntryReportFilter { Posting = includeUnposted ? EntryPosting.All : EntryPosting.Posted }, ct))
            .Where(r => ids.Contains(r.Line.AccountId) && (salesmanNumber == null || r.Line.SalesmanNumber == salesmanNumber));
        if (to is { } last)
        {
            var end = EntryLines.NextDay(last);
            rows = rows.Where(r => r.Line.Date < end);
        }
        var sums = (await EntryLines.SumAsync(rows, ct)).ToLookup(s => s.AccountId);
        var cards = await allCurrencies.Query().AsNoTracking().ToDictionaryAsync(c => c.Id, ct);
        return [.. places.SelectMany(p => sums[p.Card.Id].GroupBy(s => s.CurrencyId).OrderBy(g => cards.GetValueOrDefault(g.Key)?.Number).Select(g =>
        {
            var currency = cards.GetValueOrDefault(g.Key);
            return new CurrencyBalanceRow(p.Card.Id, p.Card.Code, p.Card.Name, tree.NameOf(p.Card.ParentId), g.Key, currency?.Code ?? "",
                currency is null ? "" : LocalName.Of(currency.Name, currency.LatinName), g.Sum(s => s.Debit), g.Sum(s => s.Credit),
                g.Sum(s => (s.Debit - s.Credit) / (s.Rate == 0 ? 1 : s.Rate)));
        }))];
    }

    // ── الصناديق والحسابات المقابلة ──────────────────────────────────────────

    public async Task<CashMovementReport> GetCashMovementAsync(CashMovementFilter f, CancellationToken ct = default)
    {
        if (f.From is not { } from || f.To is not { } to)
            throw new DomainException("Period", Messages.ReportPeriodRequired);
        var tree = await trees.LoadAsync(ct);
        var places = tree.Walk(f.AccountId);
        var cashIds = places.Select(p => p.Card.Id).ToList();
        var contraIds = f.ContraAccountId is { } contraId && contraId != Guid.Empty ? (await scope.OfAccountAsync(contraId, ct)).Select(a => a.Id).ToHashSet() : null;
        var convert = await currencies.ConverterAsync(f.CurrencyId, ct);
        var end = EntryLines.NextDay(to);
        var rows = await (await lines.SelectAsync(f with { ContraAccountId = null }, ct))
            .Where(r => r.Line.Date < end && (cashIds.Contains(r.Line.AccountId) || cashIds.Contains(r.Line.ContraAccountId)))
            .Select(r => new
            {
                r.EntryId, r.EntryNumber, r.EntryDate, r.TypeId, r.Line.AccountId, r.Line.ContraAccountId, r.Line.Date, r.Line.CurrencyId, r.Line.CurrencyRate, r.Line.Debit, r.Line.Credit
            }).ToListAsync(ct);

        // القيد الافتتاحي في أول السنة رصيد افتتاحي، ولو كان داخل المدة
        var openingType = await options.GetGuidAsync(OptionNames.OpeningVoucherType, ct);
        var yearStart = await options.GetDateAsync(OptionNames.PeriodStart, ct);
        var isCash = cashIds.ToHashSet();
        var moves = rows.ConvertAll(r => new
        {
            Row = r, Net = convert(r.Debit - r.Credit, r.CurrencyId, r.CurrencyRate, r.Date), Debit = convert(r.Debit, r.CurrencyId, r.CurrencyRate, r.Date),
            Credit = convert(r.Credit, r.CurrencyId, r.CurrencyRate, r.Date),
            IsOpening = r.Date < from.Date || (openingType != Guid.Empty && r.TypeId == openingType && r.Date.Date == yearStart?.Date)
        });
        var opening = moves.Where(m => m.IsOpening && isCash.Contains(m.Row.AccountId)).GroupBy(m => m.Row.AccountId).ToDictionary(g => g.Key, g => g.Sum(m => m.Net));
        var current = moves.Where(m => isCash.Contains(m.Row.AccountId)).GroupBy(m => m.Row.AccountId).ToDictionary(g => g.Key, g => g.Sum(m => m.Net));
        var contras = moves.Where(m => !m.IsOpening && isCash.Contains(m.Row.ContraAccountId) && (contraIds is null || contraIds.Contains(m.Row.AccountId)))
            .GroupBy(m => (Cash: m.Row.ContraAccountId, Contra: m.Row.AccountId))
            .Select(g => (g.Key.Cash, Row: ToContra(g.Key.Contra, g.Sum(m => m.Credit), g.Sum(m => m.Debit))))
            .OrderBy(c => c.Row.Code, StringComparer.Ordinal).ToLookup(c => c.Cash, c => c.Row);

        var totals = places.ToDictionary(p => p.Card.Id, p => (Opening: opening.GetValueOrDefault(p.Card.Id), Receipts: contras[p.Card.Id].Sum(c => c.Receipts),
            Payments: contras[p.Card.Id].Sum(c => c.Payments), Current: current.GetValueOrDefault(p.Card.Id)));
        foreach (var place in Enumerable.Reverse(places).Where(p => p.ParentId != Guid.Empty))
        {
            var (child, parent) = (totals[place.Card.Id], totals[place.ParentId]);
            totals[place.ParentId] = (parent.Opening + child.Opening, parent.Receipts + child.Receipts, parent.Payments + child.Payments, parent.Current + child.Current);
        }

        // ما على الصندوق في القيد، ومعه ما على الحسابات التي تقابله، مجموعهما صفر إذا كان المقابل صحيحاً
        var mismatches = moves.Where(m => !m.IsOpening).GroupBy(m => m.Row.EntryId).SelectMany(e => e.Select(m => m.Row.AccountId).Where(isCash.Contains).Distinct()
            .Select(cash => new CashMismatch(e.Key, e.First().Row.EntryNumber, e.First().Row.EntryDate, cash, tree.NameOf(cash),
                e.Where(m => m.Row.AccountId == cash || m.Row.ContraAccountId == cash).Sum(m => m.Net))))
            .Where(m => Math.Abs(m.Difference) > Tolerance.Price).OrderBy(m => m.Date).ThenBy(m => m.EntryNumber).ToList();

        return new CashMovementReport([.. places.Where(p => f.ShowEmpty || p.Level == 0 || totals[p.Card.Id] is not (0, 0, 0, 0)).Select(p =>
        {
            var t = totals[p.Card.Id];
            return new CashAccountRow(p.Card.Id, p.Card.Code, p.Card.Name, p.ParentId, p.Level, t.Opening, t.Receipts, t.Payments, t.Current, [.. contras[p.Card.Id]]);
        })], mismatches);

        CashContraRow ToContra(Guid id, decimal receipts, decimal payments)
        {
            var card = tree.Cards.GetValueOrDefault(id);
            return new CashContraRow(id, card?.Code ?? "", card?.Name ?? "", card?.ParentId ?? Guid.Empty, tree.NameOf(card?.ParentId ?? Guid.Empty), receipts, payments);
        }
    }

    // ── المفضلة ──────────────────────────────────────────────────────────────

    public async Task<IReadOnlyList<FavoriteAccountRow>> GetFavoritesAsync(FavoriteAccountsFilter f, CancellationToken ct = default)
    {
        var userId = f.UserId ?? currentUser.UserId;
        var chosen = await favorites.Query().AsNoTracking().Where(a => a.UserId == userId).OrderBy(a => a.Number).ToListAsync(ct);
        if (chosen.Count == 0)
            return [];
        var tree = await trees.LoadAsync(ct);
        var centers = await costCenters.Query().Select(c => new { c.Id, c.Code, c.Name, c.LatinName }).ToDictionaryAsync(c => c.Id, ct);
        var all = await allCurrencies.Query().AsNoTracking().OrderBy(c => c.Number).ToListAsync(ct);
        var baseCurrency = all.Find(c => c.Rate == 1) ?? throw new DomainException("NotFound", Messages.DefaultCurrencyMissing);
        var isCustomer = !f.CustomersOnly ? null : (await customers.Query().Select(c => c.AccountId).ToListAsync(ct)).ToHashSet();
        var rows = await lines.SelectAsync(new EntryReportFilter { Posting = f.IncludeUnposted ? EntryPosting.All : EntryPosting.Posted }, ct);
        if (f.UntilToday)
        {
            var end = EntryLines.NextDay(DateTime.Today);
            rows = rows.Where(r => r.EntryDate < end);
        }
        var sums = await EntryLines.SumAsync(rows, ct);

        var result = new List<FavoriteAccountRow>();
        foreach (var favorite in chosen)
        {
            var card = tree.Cards.GetValueOrDefault(favorite.AccountId);
            var center = centers.GetValueOrDefault(favorite.CostCenterId);
            // حساب أو مركز حُذف
            if ((card is null && favorite.AccountId != Guid.Empty) || (center is null && (card is null || favorite.CostCenterId != Guid.Empty))
                || isCustomer?.Contains(favorite.AccountId) == false)
                continue;
            var accountIds = card is null ? null : tree.Walk(card.Id).Select(p => p.Card.Id).ToHashSet();
            var centerIds = center is null ? null : (await scope.OfCostCenterAsync(center.Id, ct)).ToHashSet();
            var currency = (card is { Type: not AccountType.Composite } ? all.Find(c => c.Id == card.CurrencyId) : null) ?? baseCurrency;
            var convert = await currencies.ConverterAsync(currency.Id, ct);
            var balance = sums.Where(s => (accountIds is null || accountIds.Contains(s.AccountId)) && (centerIds is null || centerIds.Contains(s.CostCenterId)))
                .Sum(s => convert(s.Debit - s.Credit, s.CurrencyId, s.Rate, s.Date));
            if ((f.ShowBalanced || Math.Abs(balance) > Tolerance.Price) && (f.MoreThan is null || Math.Abs(balance) > f.MoreThan)
                && (f.LessThan is null || Math.Abs(balance) < f.LessThan))
                result.Add(new FavoriteAccountRow(favorite.AccountId, card?.Code ?? "", card?.Name ?? "", favorite.CostCenterId, center?.Code ?? "",
                    center is null ? "" : LocalName.Of(center.Name, center.LatinName), currency.Id, currency.Code, balance));
        }
        return result;
    }
}
