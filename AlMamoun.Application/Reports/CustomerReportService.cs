using AlMamoun.Application.Currencies;
using AlMamoun.Application.Security;
using AlMamoun.Contracts.DTOs.Payments;
using AlMamoun.Contracts.DTOs.Reports;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Accounting.JournalEntries;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Cheques;
using AlMamoun.Domain.Customers;
using AlMamoun.Domain.Settings;
using AlMamoun.Kernel.Rules;

namespace AlMamoun.Application.Reports;

/// <summary>
/// تقارير الزبائن. المصدر: repCustBalRep و repCustomersList و repGetLastDebit و repGetLastCredit و repGetLastPay، و repAccCollectRate، و repCustNoMove، و repNewCustomer،
/// و repCustActiveByEntry، و repSummaryDueCusts.
/// </summary>
public sealed class CustomerReportService(
    IRepository<Account> accounts,
    IRepository<Bill> bills,
    IRepository<BillType> billTypes,
    IRepository<Cheque> cheques,
    IRepository<JournalEntrySource> sources,
    IRepository<Option> options,
    CardAccess access,
    DocumentAccess documents,
    ReportCustomers cards,
    EntryLines lines,
    StockLines stockLines,
    StockNames names,
    ReportLines reportLines,
    AccountTrees trees,
    CardScope scope,
    CurrencyService currencies,
    IDueBillService dueBills) : ICustomerReportService
{
    // ── الأرصدة ──────────────────────────────────────────────────────────────

    public async Task<CustomerBalancesReport> GetBalancesAsync(CustomerBalancesFilter f, CancellationToken ct = default)
    {
        var selected = await cards.SelectAsync(f.CustomerId, f.AccountId, f.CustomerConditionId, ct);
        if (f.AccountCurrencyId is { } currencyId)
            selected = selected.Where(c => accounts.Query().Any(a => a.Id == c.AccountId && a.CurrencyId == currencyId));
        if (f.CardNotesContain is { Length: > 0 } wanted)
            selected = selected.Where(c => c.Notes.Contains(wanted));
        if (f.CardNotesExclude is { Length: > 0 } unwanted)
            selected = selected.Where(c => !c.Notes.Contains(unwanted));

        var tree = await trees.LoadAsync(ct);
        var convert = await currencies.ConverterAsync(f.CurrencyId, ct);
        var accountIds = selected.Select(c => c.AccountId);
        var rows = EntryLines.Within((await lines.SelectAsync(f, ct, byCenter: f.PerCostCenter)).Where(r => accountIds.Contains(r.Line.AccountId)), f, withPrevious: true);
        var sums = (await EntryLines.SumAsync(rows, ct)).ToLookup(s => s.AccountId);
        var last = f.WithLastMovements ? await lines.LastAsync(rows, convert, ct, f.PerCostCenter) : [];
        var centers = f.PerCostCenter ? await names.LoadAsync(StockDimension.CostCenter, ct) : null;

        var result = new List<CustomerBalanceRow>();
        foreach (var customer in await cards.LoadAsync(selected, ct))
        {
            var card = tree.Cards[customer.AccountId];
            if (f.WithoutLimitOnly && card.LimitSide != BalanceLimitSide.None)
                continue;
            var own = sums[customer.AccountId].ToList();
            if (own.Count == 0)
            {
                if (f.ShowEmpty && f.Side == BalanceSide.Both && !f.OverLimitOnly && f.AmountFrom is null or <= 0)
                    result.Add(ToRow(customer, card, f.PerCostCenter ? Guid.Empty : null, own));
                continue;
            }
            foreach (var group in own.GroupBy(s => f.PerCostCenter ? s.CostCenterId : (Guid?)null))
                if (ToRow(customer, card, group.Key, group) is var row && IsShown(row, f))
                    result.Add(row);
        }

        IEnumerable<CustomerBalanceRow> ordered = f.Order switch
        {
            CustomerOrder.AccountCode => result.OrderBy(r => r.Customer.AccountCode, StringComparer.Ordinal),
            CustomerOrder.Number => result.OrderBy(r => r.Customer.Number),
            CustomerOrder.Balance => result.OrderByDescending(r => r.Balance),
            CustomerOrder.LastPayment => result.OrderBy(r => r.LastPayment?.Date),
            _ => result
        };
        var counted = result.DistinctBy(r => (r.Customer.AccountId, r.CostCenterId)).ToList();
        return new CustomerBalancesReport([.. ordered], counted.Sum(r => r.PreviousBalance), counted.Sum(r => r.Debit), counted.Sum(r => r.Credit),
            counted.Sum(r => Math.Max(r.Balance, 0)), counted.Sum(r => Math.Max(-r.Balance, 0)));

        CustomerBalanceRow ToRow(ReportCustomer customer, AccountCard card, Guid? centerId, IEnumerable<LineSum> own)
        {
            decimal previous = 0, debit = 0, credit = 0;
            foreach (var s in own)
            {
                var (inDebit, inCredit) = (convert(s.Debit, s.CurrencyId, s.Rate, s.Date), convert(s.Credit, s.CurrencyId, s.Rate, s.Date));
                if (f.From is { } from && s.Date < from.Date)
                    previous += inDebit - inCredit;
                else
                    (debit, credit) = (debit + inDebit, credit + inCredit);
            }
            decimal? limit = f.PerCostCenter || card.LimitSide == BalanceLimitSide.None ? null : convert(card.Limit, card.CurrencyId, card.CurrencyRate, f.To ?? DateTime.Today);
            var balance = previous + debit - credit;
            var over = limit is { } max ? Math.Max((card.LimitSide == BalanceLimitSide.Credit ? -balance : balance) - max, 0) : 0;
            var moved = last.GetValueOrDefault((customer.AccountId, centerId ?? Guid.Empty));
            return new CustomerBalanceRow(customer, centerId, centers is null ? null : StockReportService.NameOf(centers, centerId ?? Guid.Empty), previous, debit, credit, limit,
                over, moved?.Debit, moved?.Credit, moved?.Payment);
        }
    }

    private static bool IsShown(CustomerBalanceRow r, CustomerBalancesFilter f)
    {
        var amount = Math.Abs(r.Balance);
        return (f.ShowBalanced || amount > Tolerance.Price)
            && (f.Side == BalanceSide.Both || (f.Side == BalanceSide.Debit ? r.Balance > Tolerance.Price : r.Balance < -Tolerance.Price))
            && (f.AmountFrom is null || amount >= f.AmountFrom - Tolerance.Price) && (f.AmountTo is null || amount <= f.AmountTo + Tolerance.Price)
            && (!f.OverLimitOnly || r.OverLimit > Tolerance.Price);
    }

    // ── نسب التحصيل ──────────────────────────────────────────────────────────

    public async Task<CollectionReport> GetCollectionRatesAsync(CollectionRatesFilter f, CancellationToken ct = default)
    {
        var to = (f.To ?? DateTime.Today).Date;
        var periods = f.PeriodStarts is { Count: > 0 } starts ? ReportPeriods.Split(starts, to)
            : f.Period is { } period ? ReportPeriods.Split(period, f.From ?? throw PeriodRequired(), to, await options.GetFirstDayOfWeekAsync(ct))
            : [];
        // الفترات التي يحددها المستخدم قد تبدأ بعد أول المدة
        var start = periods.Count > 0 ? periods[0].Start : f.From?.Date;
        if (start > to)
            throw new DomainException("Period", Messages.PeriodEndBeforeStart);

        var tree = await trees.LoadAsync(ct);
        var places = tree.Walk(f.AccountId);
        var selected = await cards.SelectAsync(null, null, f.CustomerConditionId, ct);
        var customerOf = (await cards.LoadAsync(selected, ct)).DistinctBy(c => c.AccountId).ToDictionary(c => c.AccountId);
        var customersOnly = !f.AllAccounts || f.CustomerConditionId is not null;
        var wanted = places.Where(p => p.IsLeaf && (!customersOnly || customerOf.ContainsKey(p.Card.Id))).Select(p => p.Card.Id).ToHashSet();

        var convert = await currencies.ConverterAsync(f.CurrencyId, ct);
        var rows = EntryLines.Within(await lines.SelectAsync(f, ct), f with { To = to }, withPrevious: true);
        var last = f.WithLastMovements ? await lines.LastAsync(rows, convert, ct) : [];
        var amounts = new Dictionary<Guid, Collected>();
        foreach (var s in (await EntryLines.SumAsync(rows, ct)).Where(s => wanted.Contains(s.AccountId)))
        {
            var (debit, credit) = (convert(s.Debit, s.CurrencyId, s.Rate, s.Date), convert(s.Credit, s.CurrencyId, s.Rate, s.Date));
            Of(s.AccountId).Add(start is { } first && s.Date < first ? -1 : periods.Count == 0 ? 0 : periods.FindLastIndex(p => p.Start <= s.Date.Date), debit, credit);
        }
        var total = new Collected(periods.Count);
        foreach (var own in amounts.Values)
            total.Add(own);
        // ما تحت كل حساب يأتي بعده، فالمرور من النهاية يجمع الأبناء قبل آبائهم
        foreach (var place in Enumerable.Reverse(places).Where(p => p.ParentId != Guid.Empty && amounts.ContainsKey(p.Card.Id)))
            Of(place.ParentId).Add(amounts[place.Card.Id]);

        var withParents = f.WithParents || f.MaxLevel > 0;
        return new CollectionReport([.. periods.Select((p, i) => new MovementPeriod(i + 1, p.Start, p.End))],
            [.. places.Where(p => (p.IsLeaf ? wanted.Contains(p.Card.Id) && (f.ShowEmpty || amounts.ContainsKey(p.Card.Id)) : withParents && amounts.ContainsKey(p.Card.Id))
                    && (f.MaxLevel <= 0 || p.Level < f.MaxLevel))
                .Select(p =>
                {
                    var (own, customer, moved) = (Of(p.Card.Id), p.IsLeaf ? customerOf.GetValueOrDefault(p.Card.Id) : null, last.GetValueOrDefault((p.Card.Id, Guid.Empty)));
                    return new CollectionRow(p.Card.Id, p.Card.Code, p.Card.Name, p.ParentId, p.Level, p.IsLeaf, customer?.Id ?? Guid.Empty, customer?.Name ?? "", own.Previous,
                        own.Cells(f), own.Debit.Sum(), own.Credit.Sum(), own.Rate(f), moved?.Debit, moved?.Credit, moved?.Payment);
                })],
            total.Previous, total.Debit.Sum(), total.Credit.Sum(), total.Rate(f));

        Collected Of(Guid accountId) => amounts.TryGetValue(accountId, out var own) ? own : amounts[accountId] = new Collected(periods.Count);
    }

    /// <summary>أرقام حساب أثناء الحساب: ما قبل المدة، ثم مدين ودائن كل فترة.</summary>
    private sealed class Collected(int periods)
    {
        public decimal Previous { get; private set; }
        public decimal[] Debit { get; } = new decimal[Math.Max(periods, 1)];
        public decimal[] Credit { get; } = new decimal[Math.Max(periods, 1)];

        /// <param name="period">-1 لما قبل المدة.</param>
        public void Add(int period, decimal debit, decimal credit)
        {
            if (period < 0)
                Previous += debit - credit;
            else
                (Debit[period], Credit[period]) = (Debit[period] + debit, Credit[period] + credit);
        }

        public void Add(Collected other)
        {
            Previous += other.Previous;
            for (var i = 0; i < Debit.Length; i++)
                Add(i, other.Debit[i], other.Credit[i]);
        }

        public decimal? Rate(CollectionRatesFilter f) => CollectionRate.Of(f.WithPrevious ? Previous : 0, Debit.Sum(), Credit.Sum(), f.IsReceivable);

        public List<CollectionCell> Cells(CollectionRatesFilter f)
        {
            var balance = Previous;
            return [.. Debit.Zip(Credit, (debit, credit) =>
            {
                var rate = CollectionRate.Of(f.WithPrevious ? balance : 0, debit, credit, f.IsReceivable);
                balance += debit - credit;
                return new CollectionCell(debit, credit, rate);
            })];
        }
    }

    // ── الراكدون ─────────────────────────────────────────────────────────────

    public async Task<IReadOnlyList<IdleCustomerRow>> GetIdleAsync(IdleCustomersFilter f, CancellationToken ct = default)
    {
        var (from, to) = StockLines.PeriodOf(f);
        var selected = await cards.SelectAsync(f.CustomerId, f.AccountId, f.CustomerConditionId, ct);
        var accountIds = selected.Select(c => c.AccountId);

        var billed = (await stockLines.LoadAsync(f, from, to, ct)).Lines;
        var buyers = billed.Select(l => l.CustomerId).ToHashSet();
        // الفاتورة قد تحمل حساب الزبون دون بطاقته
        var moved = billed.Where(l => l.CustomerId == Guid.Empty).Select(l => l.CustomerAccountId).ToHashSet();
        var ofBills = sources.Query().Where(s => s.SourceType == JournalEntrySourceType.Bill || s.SourceType == JournalEntrySourceType.BillFirstPayment).Select(s => s.JournalEntryId);
        var entryFilter = new EntryReportFilter { From = from, To = to, Posting = f.Posting, TypeIds = f.EntryTypeIds, CostCenterId = f.CostCenterId, BranchId = f.BranchId };
        moved.UnionWith(await EntryLines.Within(await lines.SelectAsync(entryFilter, ct), entryFilter)
            .Where(r => accountIds.Contains(r.Line.AccountId) && !ofBills.Contains(r.EntryId)).Select(r => r.Line.AccountId).Distinct().ToListAsync(ct));

        var convert = await currencies.ConverterAsync(f.CurrencyId, ct);
        var all = (await lines.SelectAsync(new EntryReportFilter(), ct)).Where(r => accountIds.Contains(r.Line.AccountId));
        var balances = (await EntryLines.SumAsync(all, ct)).GroupBy(s => s.AccountId)
            .ToDictionary(g => g.Key, g => g.Sum(s => convert(s.Debit - s.Credit, s.CurrencyId, s.Rate, s.Date)));
        var last = await lines.LastAsync(all, convert, ct);
        return [.. (await cards.LoadAsync(selected, ct))
            .Where(c => !buyers.Contains(c.Id) && !moved.Contains(c.AccountId))
            .Where(c => balances.TryGetValue(c.AccountId, out var balance) ? f.ShowBalanced || Math.Abs(balance) > Tolerance.Price : f.ShowEmpty)
            .Select(c =>
            {
                var movements = last.GetValueOrDefault((c.AccountId, Guid.Empty));
                return new IdleCustomerRow(c, balances.GetValueOrDefault(c.AccountId), movements?.Debit, movements?.Credit, movements?.Payment);
            })];
    }

    // ── الجدد ────────────────────────────────────────────────────────────────

    public async Task<IReadOnlyList<NewCustomerRow>> GetNewAsync(NewCustomersFilter f, CancellationToken ct = default)
    {
        var (from, to) = ((f.From ?? throw PeriodRequired()).Date, (f.To ?? DateTime.Today).Date);
        if (from > to)
            throw new DomainException("Period", Messages.PeriodEndBeforeStart);
        var end = EntryLines.NextDay(to);
        var selected = await cards.SelectAsync(null, f.AccountId, f.CustomerConditionId, ct);

        // أول يوم لكل زبون على كل مركز
        var billed = (await BilledAsync(f, selected.Select(c => c.Id), end, ct)).ToLookup(m => m.OwnerId);
        var accountIds = selected.Select(c => c.AccountId);
        var entryFilter = new EntryReportFilter { Posting = f.Posting, TypeIds = f.TypeIds, CostCenterId = f.CostCenterId, BranchId = f.BranchId };
        var entered = (await (await lines.SelectAsync(entryFilter, ct, byCenter: f.PerCostCenter)).Where(r => r.Line.Date < end && accountIds.Contains(r.Line.AccountId))
                .GroupBy(r => new { r.Line.AccountId, r.Line.CostCenterId }).Select(g => new { g.Key.AccountId, g.Key.CostCenterId, Date = g.Min(r => r.Line.Date) }).ToListAsync(ct))
            .Select(m => new FirstMove(m.AccountId, m.CostCenterId, m.Date)).ToLookup(m => m.OwnerId);
        var centers = f.PerCostCenter ? await names.LoadAsync(StockDimension.CostCenter, ct) : null;
        var seesCenter = await access.TreeAsync(PermissionSubject.CostCenter, PermissionOperation.Browse, ct);
        return [.. (await cards.LoadAsync(selected, ct)).SelectMany(c => billed[c.Id].Concat(entered[c.AccountId])
                .Where(m => !f.PerCostCenter || seesCenter(m.CostCenterId))
                .GroupBy(m => f.PerCostCenter ? m.CostCenterId : (Guid?)null)
                .Select(g => new NewCustomerRow(c, g.Key, centers is null ? null : StockReportService.NameOf(centers, g.Key ?? Guid.Empty), g.Min(m => m.Date))))
            .Where(r => r.FirstMove >= from).OrderBy(r => r.FirstMove)];
    }

    /// <param name="OwnerId">الزبون في الفواتير، وحسابه في القيود.</param>
    private sealed record FirstMove(Guid OwnerId, Guid CostCenterId, DateTime Date);

    private async Task<List<FirstMove>> BilledAsync(NewCustomersFilter f, IQueryable<Guid> customerIds, DateTime end, CancellationToken ct)
    {
        var selected = (await documents.VisibleAsync(bills.Query(), ct)).IgnoreAutoIncludes().Where(b => b.Date < end && customerIds.Contains(b.CustomerId) && (f.BranchId == null || b.BranchId == f.BranchId))
            .Where(b => billTypes.Query().Any(t => t.Id == b.BillTypeId && t.Group != BillTypeGroup.SalesOrder && t.Group != BillTypeGroup.PurchaseOrder));
        if (f.Posting != EntryPosting.All)
        {
            var isPosted = f.Posting == EntryPosting.Posted;
            selected = selected.Where(b => b.IsPosted == isPosted);
        }
        if (f.TypeIds is { Count: > 0 } typeIds)
            selected = selected.Where(b => typeIds.Contains(b.BillTypeId));
        var items = selected.SelectMany(b => b.Items, (b, i) => new { b.CustomerId, b.Date, CenterId = i.CostCenterId == Guid.Empty ? b.CostCenterId : i.CostCenterId });
        if (f.CostCenterId is { } centerId && centerId != Guid.Empty)
        {
            var centerIds = await scope.OfCostCenterAsync(centerId, ct);
            items = items.Where(i => centerIds.Contains(i.CenterId));
        }
        return (await items.GroupBy(i => new { i.CustomerId, i.CenterId }).Select(g => new { g.Key.CustomerId, g.Key.CenterId, Date = g.Min(i => i.Date) }).ToListAsync(ct))
            .ConvertAll(m => new FirstMove(m.CustomerId, m.CenterId, m.Date));
    }

    // ── الحركة حسب السندات ───────────────────────────────────────────────────

    public async Task<CustomerActivityReport> GetActivityAsync(CustomerActivityFilter f, CancellationToken ct = default)
    {
        var selected = await cards.SelectAsync(f.CustomerId, f.AccountId, f.CustomerConditionId, ct);
        var accountIds = selected.Select(c => c.AccountId);
        var convert = await currencies.ConverterAsync(f.CurrencyId, ct);
        var found = await EntryLines.Within(await lines.SelectAsync(f, ct), f).Where(r => accountIds.Contains(r.Line.AccountId)).Select(r => new
        {
            r.TypeId, r.Line.AccountId, r.Line.CurrencyId, r.Line.CurrencyRate, r.Line.Date, r.Line.Debit, r.Line.Credit,
            Source = sources.Query().Where(s => s.JournalEntryId == r.EntryId).Select(s => (JournalEntrySourceType?)s.SourceType).FirstOrDefault()
        }).ToListAsync(ct);
        var moves = found.Select(m => (m.AccountId, Column: (m.TypeId, Source: m.Source ?? JournalEntrySourceType.None),
                Cell: new ActivityCell(convert(m.Debit, m.CurrencyId, m.CurrencyRate, m.Date), convert(m.Credit, m.CurrencyId, m.CurrencyRate, m.Date), 1)))
            .Where(m => f.WithBills || m.Column.Source is not (JournalEntrySourceType.Bill or JournalEntrySourceType.BillFirstPayment)).ToList();

        var (documents, papers) = await reportLines.TypeNamesAsync(ct);
        var columns = moves.Select(m => m.Column).Distinct()
            .Select(c => new ActivityColumn(c.TypeId, c.Source, documents.GetValueOrDefault(c.TypeId) ?? papers.GetValueOrDefault(c.TypeId, "")))
            .OrderBy(c => c.Source).ThenBy(c => c.Name, StringComparer.CurrentCulture).ToList();
        var byAccount = moves.ToLookup(m => m.AccountId, m => (m.Column, m.Cell));

        List<CustomerActivityRow> rows;
        if (f.GroupBy is { } field)
            // الحساب الذي له أكثر من زبون يُحسب مرة واحدة
            rows = [.. (await selected.ToListAsync(ct)).OrderBy(c => c.Number).DistinctBy(c => c.AccountId)
                .GroupBy(c => c.TextOf(field).Trim(), StringComparer.OrdinalIgnoreCase)
                .Select(g => new CustomerActivityRow(null, g.Key, Cells(g.SelectMany(c => byAccount[c.AccountId])))).OrderBy(r => r.Key, StringComparer.CurrentCulture)];
        else
            rows = (await cards.LoadAsync(selected, ct)).ConvertAll(c => new CustomerActivityRow(c, c.Name, Cells(byAccount[c.AccountId])));
        return new CustomerActivityReport(columns, rows.FindAll(r => r.Cells.Any(c => c.Count > 0)), Cells(moves.Select(m => (m.Column, m.Cell))));

        List<ActivityCell> Cells(IEnumerable<((Guid TypeId, JournalEntrySourceType Source) Column, ActivityCell Cell)> own)
        {
            var sums = own.GroupBy(m => m.Column).ToDictionary(g => g.Key, g => new ActivityCell(g.Sum(m => m.Cell.Debit), g.Sum(m => m.Cell.Credit), g.Count()));
            return columns.ConvertAll(c => sums.GetValueOrDefault((c.TypeId, c.Source)) ?? new ActivityCell(0, 0, 0));
        }
    }

    // ── ملخص الاستحقاق ───────────────────────────────────────────────────────

    public async Task<CustomerDuesReport> GetDuesAsync(CustomerDuesFilter f, CancellationToken ct = default)
    {
        if (f is not { From: { } from, To: { } to })
            throw PeriodRequired();
        var periods = ReportPeriods.Split(f.Period, from, to, await options.GetFirstDayOfWeekAsync(ct));
        var found = new List<(Guid AccountId, int Period, DuesCell Cell)>();
        foreach (var bill in await dueBills.GetListAsync(new DueBillFilter
        {
            From = from, To = to, AccountId = f.AccountId, CustomerConditionId = f.CustomerConditionId, CostCenterId = f.CostCenterId, BranchId = f.BranchId,
            BillTypeIds = f.BillTypeIds, CurrencyId = f.CurrencyId
        }, ct))
            found.Add((bill.AccountId, PeriodOf(bill.DueDate), new DuesCell(bill.IsReceivable ? bill.Remaining : -bill.Remaining, 0, 0)));

        var convert = await currencies.ConverterAsync(f.CurrencyId, ct);
        foreach (var cheque in await PendingAsync(f, from.Date, EntryLines.NextDay(to), ct))
        {
            var remaining = convert(cheque.Remaining, cheque.CurrencyId, cheque.CurrencyRate, cheque.Date);
            found.Add((cheque.AccountId, PeriodOf(cheque.DueDate),
                cheque.Direction == ChequeDirection.Received ? new DuesCell(0, remaining, 0) : new DuesCell(0, 0, remaining)));
        }

        var tree = await trees.LoadAsync(ct);
        var customerOf = (await cards.LoadAsync(await cards.SelectAsync(null, null, null, ct), ct)).DistinctBy(c => c.AccountId).ToDictionary(c => c.AccountId);
        var rows = found.GroupBy(d => d.AccountId).Select(g =>
        {
            var (card, customer) = (tree.Cards.GetValueOrDefault(g.Key), customerOf.GetValueOrDefault(g.Key));
            return new CustomerDuesRow(g.Key, card?.Code ?? "", card?.Name ?? "", customer?.Id ?? Guid.Empty, customer?.Name ?? "", Cells(g), Sum(g.Select(d => d.Cell)));
        }).OrderBy(r => r.AccountCode, StringComparer.Ordinal).ToList();
        return new CustomerDuesReport([.. periods.Select((p, i) => new MovementPeriod(i + 1, p.Start, p.End))], rows, Cells(found));

        int PeriodOf(DateTime due) => periods.FindLastIndex(p => p.Start <= due.Date);
        List<DuesCell> Cells(IEnumerable<(Guid AccountId, int Period, DuesCell Cell)> dues)
        {
            var byPeriod = dues.ToLookup(d => d.Period, d => d.Cell);
            return [.. periods.Select((_, i) => Sum(byPeriod[i]))];
        }
        static DuesCell Sum(IEnumerable<DuesCell> cells) =>
            cells.Aggregate(new DuesCell(0, 0, 0), (sum, c) => new DuesCell(sum.Bills + c.Bills, sum.ReceivedCheques + c.ReceivedCheques, sum.PaidCheques + c.PaidCheques));
    }

    /// <summary>الأوراق التي لم تنته وتستحق في المدة. الأصل يأخذ كامل قيمة المقبوضة جزئياً، وهنا ما بقي منها.</summary>
    private async Task<List<Cheque>> PendingAsync(CustomerDuesFilter f, DateTime start, DateTime end, CancellationToken ct)
    {
        var states = Cheque.PendingStates(f.EndorsedAreReceived, f.DiscountedAreReceived, !f.HideUndelivered);
        var accountLimit = await access.LimitAsync(PermissionSubject.Account, PermissionOperation.Browse, ct);
        var selected = (await documents.VisibleAsync(cheques.Query(), ct)).AsNoTracking().IgnoreAutoIncludes()
            .Where(c => accounts.Query().Any(a => a.Id == c.AccountId && a.Security <= accountLimit))
            .Where(c => c.DueDate >= start && c.DueDate < end && states.Contains(c.State) && (f.BranchId == null || c.BranchId == f.BranchId));
        if (f.ChequeTypeIds is { Count: > 0 } typeIds)
            selected = selected.Where(c => typeIds.Contains(c.ChequeTypeId));
        if (f.CostCenterId is { } centerId && centerId != Guid.Empty)
        {
            var centerIds = await scope.OfCostCenterAsync(centerId, ct);
            selected = selected.Where(c => centerIds.Contains(c.CostCenter1Id));
        }
        if (f.AccountId is { } accountId && accountId != Guid.Empty)
        {
            var accountIds = (await scope.OfAccountAsync(accountId, ct)).ConvertAll(a => a.Id);
            selected = selected.Where(c => accountIds.Contains(c.AccountId));
        }
        if (f.CustomerConditionId is { } conditionId && conditionId != Guid.Empty)
        {
            var owners = (await cards.SelectAsync(null, null, conditionId, ct)).Select(c => c.AccountId);
            selected = selected.Where(c => owners.Contains(c.AccountId));
        }
        return (await selected.ToListAsync(ct)).FindAll(c => c.Remaining > Tolerance.Price);
    }

    private static DomainException PeriodRequired() => new("Period", Messages.ReportPeriodRequired);
}
