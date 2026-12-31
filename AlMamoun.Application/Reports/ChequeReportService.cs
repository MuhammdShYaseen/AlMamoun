using System.Globalization;
using AlMamoun.Application.Currencies;
using AlMamoun.Application.Security;
using AlMamoun.Contracts.DTOs.Reports;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Accounting.Currencies;
using AlMamoun.Domain.Accounting.JournalEntries;
using AlMamoun.Domain.Cheques;
using AlMamoun.Domain.Settings;
using AlMamoun.Kernel.Rules;

namespace AlMamoun.Application.Reports;

/// <summary>
/// تقارير الأوراق المالية. المصدر: repChequeOperations و fnGetChequesByState، و repCheckDueDate، و RepChequeHistory، و CheckPortfolioReport و AccountPortfolioCheque
/// و GetCheques، و prcCheckForAccruedNotes.
/// </summary>
public sealed class ChequeReportService(
    IRepository<Cheque> cheques,
    IRepository<ChequeType> types,
    IRepository<ChequePortfolio> portfolios,
    IRepository<Bank> banks,
    IRepository<Currency> allCurrencies,
    IRepository<JournalEntry> entries,
    IRepository<JournalEntrySource> sources,
    IRepository<Option> options,
    IRepository<Account> accounts,
    CardAccess access,
    DocumentAccess documents,
    ReportCustomers cards,
    ReportLines reportLines,
    StockNames names,
    AccountTrees trees,
    CardScope scope,
    CurrencyService currencies) : IChequeReportService
{
    /// <summary>كل ما يمكن أن يبقى منه شيء.</summary>
    private static readonly List<ChequeState> OpenStates = Cheque.PendingStates(endorsedAreReceived: false, discountedAreReceived: false, withUndelivered: true);

    // ── الأوراق ──────────────────────────────────────────────────────────────

    public async Task<ChequePapersReport> GetPapersAsync(ChequePapersFilter f, CancellationToken ct = default)
    {
        EnsurePeriod(f);
        var selected = await SelectAsync(f, ct);
        // تاريخ الحالة في السجل، فيُطبَّق بعد التحميل
        if (f.From?.Date is { } from && f.DateKind != ChequeDateKind.StateDate)
            selected = f.DateKind == ChequeDateKind.DueDate ? selected.Where(c => c.DueDate >= from) : selected.Where(c => c.Date >= from);
        if (f.To is { } to && f.DateKind != ChequeDateKind.StateDate)
        {
            var end = EntryLines.NextDay(to);
            selected = f.DateKind == ChequeDateKind.DueDate ? selected.Where(c => c.DueDate < end) : selected.Where(c => c.Date < end);
        }
        if (f.NumberStartsWith is { Length: > 0 } start)
            selected = selected.Where(c => c.ChequeNumber.StartsWith(start));
        if (f.InternalFile is { Length: > 0 } internalFile)
            selected = selected.Where(c => c.InternalFile == internalFile);
        if (f.ExternalFile is { Length: > 0 } externalFile)
            selected = selected.Where(c => c.ExternalFile == externalFile);
        if (f.FileDate?.Date is { } fileDate)
            selected = selected.Where(c => c.FileDate == fileDate);
        if (f.NotesContain is { Length: > 0 } wanted)
            selected = selected.Where(c => c.Notes.Contains(wanted) || c.Notes2.Contains(wanted));
        if (f.BillId is { } billId)
            selected = selected.Where(c => c.ParentId == billId);

        var found = (await selected.ToListAsync(ct)).Select(c => (Cheque: c, StateDate: StateDateOf(c)))
            .Where(x => f.DateKind != ChequeDateKind.StateDate || ((f.From is null || x.StateDate >= f.From.Value.Date) && (f.To is null || x.StateDate < EntryLines.NextDay(f.To.Value))))
            .Where(x => (f.IsOpen is null || f.IsOpen == x.Cheque.Remaining > Tolerance.Price) && IsInRange(x.Cheque.ChequeNumber, f)).ToList();

        var context = await LoadContextAsync(f, ct);
        var bankNames = await banks.Query().Select(b => new { b.Id, b.BankName, b.BankLatinName }).ToDictionaryAsync(b => b.Id, b => LocalName.Of(b.BankName, b.BankLatinName), ct);
        var centers = await names.LoadAsync(StockDimension.CostCenter, ct);
        var typeOf = await types.Query().AsNoTracking().ToDictionaryAsync(t => t.Id, ct);
        var rows = found.OrderBy(x => x.Cheque.DueDate).ThenBy(x => x.Cheque.Number).Select(x =>
        {
            var c = x.Cheque;
            var (account, customer) = (context.Tree.Cards.GetValueOrDefault(c.AccountId), context.CustomerOf.GetValueOrDefault(c.AccountId));
            var portfolioId = typeOf.TryGetValue(c.ChequeTypeId, out var type) ? ChequeEntryGenerator.PortfolioOf(c, type) : c.Account2Id;
            return new ChequePaperRow(c.Id, c.Number, c.ChequeNumber, c.ChequeTypeId, context.TypeName(c.ChequeTypeId), c.Direction, c.State, x.StateDate,
                c.History.Where(h => h.EventNumber != ChequeEvent.Edit).MaxBy(h => h.Number)?.EventNumber, c.Date, c.DueDate, c.AccountId, account?.Code ?? "", account?.Name ?? "",
                customer?.Id ?? Guid.Empty, customer?.Name ?? "", portfolioId, context.Tree.NameOf(portfolioId), c.BankId, bankNames.GetValueOrDefault(c.BankId, ""), c.CostCenter1Id,
                StockReportService.NameOf(centers, c.CostCenter1Id), c.BranchId, c.CurrencyId, context.CurrencyCode(c.CurrencyId), c.Value / RateOf(c), context.In(c, c.Value),
                context.In(c, c.Realized), context.In(c, c.Remaining), context.In(c, c.ReturnedValue), c.IssuerName, c.InternalNumber, c.InternalFile, c.ExternalFile,
                c.FileDate == Entity.NoDate ? null : c.FileDate, c.ParentId, c.Notes);
        }).ToList();

        var groups = f.GroupBy is not { } groupBy ? [] : rows.GroupBy(r => KeyOf(r, groupBy)).Select(g => Sum(g.Key.Id, g.Key.Name, g))
            .OrderBy(g => g.Name, StringComparer.CurrentCulture).ToList();
        return new ChequePapersReport(rows, groups, [.. rows.GroupBy(r => r.Direction).OrderBy(g => g.Key).Select(g => Sum(Guid.Empty, g.Key.ToText(), g))]);

        static ChequePaperGroup Sum(Guid id, string name, IEnumerable<ChequePaperRow> own)
        {
            var all = own.ToList();
            return new ChequePaperGroup(id, name, all.Count, all.Where(r => r.Direction == ChequeDirection.Received).Sum(r => r.Value),
                all.Where(r => r.Direction == ChequeDirection.Paid).Sum(r => r.Value), all.Sum(r => r.Realized), all.Sum(r => r.Remaining), all.Sum(r => r.Returned));
        }
    }

    private static (Guid Id, string Name) KeyOf(ChequePaperRow r, ChequeGrouping groupBy) => groupBy switch
    {
        ChequeGrouping.ChequeNumber => (Guid.Empty, r.ChequeNumber),
        ChequeGrouping.InternalFile => (Guid.Empty, r.InternalFile),
        ChequeGrouping.ExternalFile => (Guid.Empty, r.ExternalFile),
        ChequeGrouping.Date => (Guid.Empty, Day(r.Date)),
        ChequeGrouping.StateDate => (Guid.Empty, Day(r.StateDate)),
        ChequeGrouping.FileDate => (Guid.Empty, Day(r.FileDate)),
        ChequeGrouping.IssuerName => (Guid.Empty, r.IssuerName),
        ChequeGrouping.Bank => (r.BankId, r.BankName),
        ChequeGrouping.CostCenter => (r.CostCenterId, r.CostCenterName),
        ChequeGrouping.Account => (r.AccountId, r.AccountName),
        ChequeGrouping.Direction => (Guid.Empty, r.Direction.ToText()),
        ChequeGrouping.Type => (r.TypeId, r.TypeName),
        ChequeGrouping.State => (Guid.Empty, r.State.ToText()),
        ChequeGrouping.Currency => (r.CurrencyId, r.CurrencyCode),
        _ => (Guid.Empty, Day(r.DueDate))
    };

    private static string Day(DateTime? date) => date?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? "";

    private static DateTime? StateDateOf(Cheque c) => c.History.Where(h => h.State == c.State).MaxBy(h => h.Number)?.Date;

    private static bool IsInRange(string number, ChequePapersFilter f) =>
        (f.NumberFrom is null && f.NumberTo is null)
        || (long.TryParse(number, NumberStyles.None, CultureInfo.InvariantCulture, out var value) && (f.NumberFrom is null || value >= f.NumberFrom) && (f.NumberTo is null || value <= f.NumberTo));

    // ── الاستحقاق ────────────────────────────────────────────────────────────

    public async Task<ChequeDuesReport> GetDuesAsync(ChequeDuesFilter f, CancellationToken ct = default)
    {
        if (f.To is not { } to || (f.From is null && f.PeriodStarts is not { Count: > 0 }))
            throw new DomainException("Period", Messages.ReportPeriodRequired);
        var periods = f.PeriodStarts is { Count: > 0 } starts ? ReportPeriods.Split(starts, to)
            : ReportPeriods.Split(f.Period, f.From!.Value, to, await options.GetFirstDayOfWeekAsync(ct));
        var end = EntryLines.NextDay(to);
        var context = await LoadContextAsync(f, ct);
        // الأصل يعدّ المقبوضة على دفعات مرة لكل دفعة، وهنا مرة واحدة
        var dues = (await (await SelectAsync(f, ct)).IgnoreAutoIncludes().Where(c => c.DueDate < end && OpenStates.Contains(c.State)).ToListAsync(ct))
            .Where(c => c.Remaining > Tolerance.Price).Select(c =>
            {
                var (value, realized) = (context.In(c, c.Value), context.In(c, c.Realized));
                return (Period: periods.FindLastIndex(p => p.Start <= c.DueDate.Date), c.ChequeTypeId,
                    Cell: c.Direction == ChequeDirection.Received ? new ChequeDuesCell(1, value, realized, 0, 0) : new ChequeDuesCell(1, 0, 0, value, realized));
            }).ToList();

        var (cumulative, result) = (0m, new List<ChequeDuesPeriod>());
        for (var i = 0; i < periods.Count; i++)
        {
            var own = dues.FindAll(d => d.Period == i);
            var total = Sum(own.Select(d => d.Cell));
            cumulative += total.Balance;
            if (own.Count > 0 || f.ShowEmpty)
                result.Add(new ChequeDuesPeriod(i + 1, periods[i].Start, periods[i].End, total, cumulative, ByType(own)));
        }
        var inside = dues.FindAll(d => d.Period >= 0);
        return new ChequeDuesReport(result, Sum(inside.Select(d => d.Cell)), ByType(inside), Sum(dues.Where(d => d.Period < 0).Select(d => d.Cell)));

        List<ChequeDuesType> ByType(IEnumerable<(int Period, Guid ChequeTypeId, ChequeDuesCell Cell)> own) =>
            [.. own.GroupBy(d => d.ChequeTypeId).Select(g => new ChequeDuesType(g.Key, context.TypeName(g.Key), Sum(g.Select(d => d.Cell)))).OrderBy(t => t.TypeName, StringComparer.CurrentCulture)];

        static ChequeDuesCell Sum(IEnumerable<ChequeDuesCell> cells) => cells.Aggregate(new ChequeDuesCell(0, 0, 0, 0, 0), (sum, c) =>
            new ChequeDuesCell(sum.Count + c.Count, sum.Receivable + c.Receivable, sum.Collected + c.Collected, sum.Payable + c.Payable, sum.PaidValue + c.PaidValue));
    }

    // ── العمليات ─────────────────────────────────────────────────────────────

    public async Task<ChequeMovesReport> GetMovesAsync(ChequeMovesFilter f, CancellationToken ct = default)
    {
        EnsurePeriod(f);
        var selected = await SelectAsync(f, ct);
        if (f.ChequeId is { } chequeId)
            selected = selected.Where(c => c.Id == chequeId);
        if (f.From?.Date is { } from)
            selected = selected.Where(c => c.History.Any(h => h.Date >= from));
        if (f.To is { } to)
        {
            var end = EntryLines.NextDay(to);
            selected = selected.Where(c => c.History.Any(h => h.Date < end));
        }
        var context = await LoadContextAsync(f, ct);
        var found = await selected.ToListAsync(ct);
        var issued = await IssueEntriesAsync(found, ct);
        var rows = found.SelectMany(c => c.History.Where(h => (f.From is null || h.Date >= f.From.Value.Date) && (f.To is null || h.Date < EntryLines.NextDay(f.To.Value))
                && (f.Events is not { Count: > 0 } wanted || wanted.Contains(h.EventNumber))).Select(h =>
            {
                // البرنامج الأصلي لا يسجّل دائماً قيد الإصدار في السجل
                var (entryId, entryNumber) = h.EntryId == Guid.Empty && h.EventNumber == ChequeEvent.Issue ? issued.GetValueOrDefault(c.Id) : (h.EntryId, h.EntryNumber);
                var rate = h.CurrencyRate == 0 ? RateOf(c) : h.CurrencyRate;
                return new ChequeMoveRow(c.Id, h.Number, c.Number, c.ChequeNumber, c.ChequeTypeId, context.TypeName(c.ChequeTypeId), c.Direction, c.AccountId,
                    context.Tree.NameOf(c.AccountId), h.EventNumber, h.State, h.Date, context.In(c, h.EventValue), c.CurrencyId, context.CurrencyCode(c.CurrencyId), rate,
                    h.EventValue / RateOf(c), context.In(c, h.ExchangeRatesValue), h.DebitAccount, context.Tree.NameOf(h.DebitAccount), h.CreditAccount,
                    context.Tree.NameOf(h.CreditAccount), entryId, entryNumber);
            }))
            .Where(r => f.HasEntry is null || f.HasEntry == (r.EntryId != Guid.Empty || r.EntryNumber > 0))
            .OrderBy(r => r.Date).ThenBy(r => r.Number).ThenBy(r => r.ChequeId).ThenBy(r => r.Order).ToList();
        return new ChequeMovesReport(rows, [.. rows.GroupBy(r => (r.Event, r.Direction)).OrderBy(g => g.Key.Direction).ThenBy(g => g.Key.Event)
            .Select(g => new ChequeMoveTotal(g.Key.Event, g.Key.Direction, g.Count(), g.Sum(r => r.Value), g.Sum(r => r.ExchangeDifference)))]);
    }

    private async Task<Dictionary<Guid, (Guid EntryId, int Number)>> IssueEntriesAsync(List<Cheque> found, CancellationToken ct)
    {
        var missing = found.Where(c => c.History.Any(h => h.EventNumber == ChequeEvent.Issue && h.EntryId == Guid.Empty)).Select(c => c.Id).ToList();
        if (missing.Count == 0)
            return [];
        return (await (
                from s in sources.Query()
                join e in entries.Query().IgnoreAutoIncludes() on s.JournalEntryId equals e.Id
                where s.SourceType == JournalEntrySourceType.Cheque && missing.Contains(s.SourceId)
                select new { s.SourceId, e.Id, e.Number }).ToListAsync(ct))
            .DistinctBy(x => x.SourceId).ToDictionary(x => x.SourceId, x => (x.Id, x.Number));
    }

    // ── مطابقة المحافظ ───────────────────────────────────────────────────────

    public async Task<PortfolioCheckReport> CheckPortfoliosAsync(DateTime? date = null, CancellationToken ct = default)
    {
        var until = (date ?? DateTime.Today).Date;
        var end = EntryLines.NextDay(until);
        var typeOf = await types.Query().AsNoTracking().ToDictionaryAsync(t => t.Id, ct);
        var known = typeOf.Values.Where(t => !t.NoEntry).SelectMany(ChequePosition.AccountsOf)
            .Concat((await portfolios.Query().AsNoTracking().ToListAsync(ct)).SelectMany(ChequePosition.AccountsOf)).Select(a => a.AccountId);
        // الأوراق التي لا يولّد نمطها قيوداً لا أثر لها على الحسابات
        var positions = (await cheques.Query().AsNoTracking().Where(c => c.Date < end).ToListAsync(ct))
            .Where(c => typeOf.TryGetValue(c.ChequeTypeId, out var type) && !type.NoEntry)
            .SelectMany(c => ChequePosition.Of(c, typeOf[c.ChequeTypeId], until)).Where(p => Math.Abs(p.Amount) > Tolerance.Price).ToList();

        var accountIds = known.Concat(positions.Select(p => p.AccountId)).Distinct().ToList();
        var ofCheques = sources.Query().Where(s => cheques.Query().Any(c => c.Id == s.SourceId)).Select(s => s.JournalEntryId);
        var balances = (await entries.Query().IgnoreAutoIncludes().SelectMany(e => e.Lines, (e, l) => new { Line = l, IsOfCheque = ofCheques.Contains(e.Id) })
                .Where(x => accountIds.Contains(x.Line.AccountId) && x.Line.Date < end)
                .Select(x => new { x.Line.AccountId, x.IsOfCheque, Net = x.Line.Debit - x.Line.Credit }).ToListAsync(ct))
            .GroupBy(x => x.AccountId).ToDictionary(g => g.Key, g => (All: g.Sum(x => x.Net), Manual: g.Where(x => !x.IsOfCheque).Sum(x => x.Net)));
        var tree = await trees.LoadAsync(ct);
        var byAccount = positions.ToLookup(p => p.AccountId);
        var rows = accountIds.Select(id =>
        {
            var (card, balance) = (tree.Cards.GetValueOrDefault(id), balances.GetValueOrDefault(id));
            return new PortfolioAccountRow(id, card?.Code ?? "", card?.Name ?? "", Parts(byAccount[id]), byAccount[id].Sum(p => p.Amount), balance.All, balance.Manual);
        }).Where(r => tree.Cards.GetValueOrDefault(r.AccountId)?.IsHidden != true).Where(r => r.Parts.Count > 0 || Math.Abs(r.Balance) > Tolerance.Price).OrderBy(r => r.Code, StringComparer.Ordinal).ToList();
        return new PortfolioCheckReport(until, rows, Parts(positions), rows.Sum(r => r.Difference));

        static List<PortfolioPart> Parts(IEnumerable<ChequePosition> own) =>
            [.. own.GroupBy(p => p.Kind).OrderBy(g => g.Key).Select(g => new PortfolioPart(g.Key, g.Count(), g.Sum(p => p.Amount)))];
    }

    // ── التنبيه ──────────────────────────────────────────────────────────────

    public async Task<IReadOnlyList<AccruedChequesRow>> GetAccruedAsync(AccruedChequesFilter f, CancellationToken ct = default)
    {
        var end = EntryLines.NextDay(DateTime.Today.AddDays(f.Days));
        var states = f.States is { Count: > 0 } wanted ? OpenStates.FindAll(wanted.Contains) : OpenStates;
        var found = (await (await VisibleAsync(ct)).AsNoTracking().IgnoreAutoIncludes()
            .Where(c => c.DueDate < end && states.Contains(c.State) && (f.Direction == null || c.Direction == f.Direction)).ToListAsync(ct)).Where(c => c.Remaining > Tolerance.Price);
        var typeNames = f.PerType ? (await reportLines.TypeNamesAsync(ct)).Cheques : [];
        return [.. found.GroupBy(c => (c.Direction, c.State, TypeId: f.PerType ? c.ChequeTypeId : (Guid?)null))
            .Select(g => new AccruedChequesRow(g.Key.Direction, g.Key.State, g.Key.TypeId, g.Key.TypeId is { } id ? typeNames.GetValueOrDefault(id, "") : null, g.Count(),
                g.Count(c => c.DueDate < DateTime.Today), g.Sum(c => c.Remaining)))
            .OrderBy(r => r.Direction).ThenBy(r => r.State).ThenBy(r => r.TypeName, StringComparer.CurrentCulture)];
    }

    // ── المشترك ──────────────────────────────────────────────────────────────

    /// <summary>الأوراق التي يستعرضها المستخدم على حساب يستعرضه. المصدر: repCheckDueDate.</summary>
    private async Task<IQueryable<Cheque>> VisibleAsync(CancellationToken ct)
    {
        var limit = await access.LimitAsync(PermissionSubject.Account, PermissionOperation.Browse, ct);
        var visible = await documents.VisibleAsync(cheques.Query(), ct);
        return limit == int.MaxValue ? visible : visible.Where(c => !accounts.Query().Any(a => a.Id == c.AccountId && a.Security > limit));
    }

    /// <summary>الشروط العامة، دون المدة.</summary>
    private async Task<IQueryable<Cheque>> SelectAsync(ChequeReportFilter f, CancellationToken ct)
    {
        var selected = (await VisibleAsync(ct)).AsNoTracking().Where(c => (f.Direction == null || c.Direction == f.Direction) && (f.BranchId == null || c.BranchId == f.BranchId)
            && (f.BankId == null || c.BankId == f.BankId) && (f.ChequeCurrencyId == null || c.CurrencyId == f.ChequeCurrencyId));
        if (f.States is { Count: > 0 } states)
            selected = selected.Where(c => states.Contains(c.State));
        if (f.TypeIds is { Count: > 0 } typeIds)
            selected = selected.Where(c => typeIds.Contains(c.ChequeTypeId));
        if (f.AccountId is { } accountId && accountId != Guid.Empty)
        {
            var accountIds = (await scope.OfAccountAsync(accountId, ct)).ConvertAll(a => a.Id);
            selected = selected.Where(c => accountIds.Contains(c.AccountId));
        }
        if (f.CustomersOnly)
        {
            var owners = (await cards.SelectAsync(null, null, null, ct)).Select(c => c.AccountId);
            selected = selected.Where(c => owners.Contains(c.AccountId));
        }
        if (f.CostCenterId is { } centerId && centerId != Guid.Empty)
        {
            var centerIds = await scope.OfCostCenterAsync(centerId, ct);
            selected = selected.Where(c => centerIds.Contains(c.CostCenter1Id));
        }
        return selected;
    }

    private sealed record Context(
        AccountTree Tree, Dictionary<Guid, ReportCustomer> CustomerOf, Dictionary<Guid, string> TypeNames, Dictionary<Guid, string> CurrencyCodes,
        Func<decimal, Guid, decimal, DateTime, decimal> Convert)
    {
        public string TypeName(Guid id) => TypeNames.GetValueOrDefault(id, "");
        public string CurrencyCode(Guid id) => CurrencyCodes.GetValueOrDefault(id, "");
        /// <summary>مبلغ من الورقة بعملة التقرير، بسعرها أو بسعر يوم إصدارها.</summary>
        public decimal In(Cheque c, decimal amount) => Convert(amount, c.CurrencyId, c.CurrencyRate, c.Date);
    }

    private async Task<Context> LoadContextAsync(ChequeReportFilter f, CancellationToken ct) => new(await trees.LoadAsync(ct),
        (await cards.LoadAsync(await cards.SelectAsync(null, null, null, ct), ct)).DistinctBy(c => c.AccountId).ToDictionary(c => c.AccountId),
        (await reportLines.TypeNamesAsync(ct)).Cheques, await allCurrencies.Query().ToDictionaryAsync(c => c.Id, c => c.Code, ct), await currencies.ConverterAsync(f.CurrencyId, ct));

    private static decimal RateOf(Cheque c) => c.CurrencyRate == 0 ? 1 : c.CurrencyRate;

    private static void EnsurePeriod(ChequeReportFilter f)
    {
        if (f.From?.Date > f.To?.Date)
            throw new DomainException("Period", Messages.PeriodEndBeforeStart);
    }
}
