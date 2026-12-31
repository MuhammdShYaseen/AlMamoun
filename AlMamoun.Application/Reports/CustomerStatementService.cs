using AlMamoun.Application.Currencies;
using AlMamoun.Application.Security;
using AlMamoun.Contracts.DTOs.Accounts;
using AlMamoun.Contracts.DTOs.Reports;
using AlMamoun.Domain.Accounting.JournalEntries;
using AlMamoun.Domain.Cheques;
using AlMamoun.Domain.Customers;
using AlMamoun.Kernel.Rules;

namespace AlMamoun.Application.Reports;

/// <summary>
/// كشف حساب الزبون: دفتر حسابه مجموعاً حسب المستندات. المصدر: repCPS وإجراءاته الأربعة. الأصل يجمع الفواتير والسندات والأوراق كل من جدوله ثم ينبّه إذا خالف
/// المجموع رصيد الحساب، وهنا الأسطر من القيود نفسها فلا تخالفه، وما لا قيد له يأتي وحده.
/// </summary>
public sealed class CustomerStatementService(
    IRepository<Cheque> cheques,
    IRepository<JournalEntry> entries,
    IRepository<JournalEntrySource> sources,
    DocumentAccess documents,
    ReportCustomers cards,
    AccountTrees trees,
    LedgerReportService ledgers,
    ReportLines reportLines,
    CardScope scope,
    CurrencyService currencies,
    ISalesReportService sales,
    IDebtAgeService debtAges) : ICustomerStatementService
{
    private static readonly DateTime Always = new(9000, 1, 1);

    public async Task<IReadOnlyList<CustomerStatement>> GetAsync(CustomerStatementFilter f, CancellationToken ct = default)
    {
        var customers = await cards.LoadAsync(await cards.SelectAsync(f.CustomerId, f.AccountId, f.CustomerConditionId, ct), ct);
        var isOne = f.CustomerId is { } customerId && customerId != Guid.Empty;
        if (customers.Count == 0)
            return isOne ? throw RepositoryExtensions.NotFound<Customer>() : [];

        var tree = await trees.LoadAsync(ct);
        var accountIds = customers.Select(c => c.AccountId).Distinct().ToList();
        var ledger = (await ledgers.GetLedgerAsync(tree, accountIds.ConvertAll(id => new AccountPlace(tree.Cards[id], Guid.Empty, 0, true)), f, ct)).Accounts.ToDictionary(a => a.AccountId);
        DateTime? first = ledger.Values.Any(a => a.Start is null) ? null : ledger.Values.Min(a => a.Start);
        var bills = (await sales.GetBillsAsync(new SalesBillsFilter
        {
            From = first, To = f.To ?? Always, CustomerId = isOne ? f.CustomerId : null, AccountId = f.AccountId, CustomerConditionId = f.CustomerConditionId, Posting = f.Posting,
            BillTypeIds = f.TypeIds, CostCenterId = f.CostCenterId, BranchId = f.BranchId, CurrencyId = f.CurrencyId, Unit = f.Unit, WithItems = f.WithItems
        }, ct)).Bills;
        var (billOf, billsOf) = (bills.ToDictionary(b => b.BillId), bills.ToLookup(b => b.CustomerId));
        var pending = await PendingAsync(f, accountIds, ct);
        var ages = f.AgePeriodCount <= 0 ? null : (await debtAges.GetAsync(new DebtAgeFilter
        {
            AccountId = isOne ? customers[0].AccountId : f.AccountId, CustomersOnly = true, CustomerConditionId = f.CustomerConditionId, TypeIds = f.TypeIds,
            CostCenterId = f.CostCenterId, BranchId = f.BranchId, CurrencyId = f.CurrencyId, Until = f.To, PeriodCount = f.AgePeriodCount, PeriodDays = f.AgePeriodDays
        }, ct)).ToLookup(a => a.AccountId, a => new CustomerDebtAges(a.IsReceivable, a.Balance, a.Periods));

        var result = new List<CustomerStatement>();
        foreach (var customer in customers)
        {
            var account = ledger[customer.AccountId];
            var rows = account.Rows.GroupBy(KeyOf).Select(g => ToRow([.. g], billOf)).ToList();
            var shown = rows.Where(r => r.Bill is not null).Select(r => r.Origin.Id).ToHashSet();
            var others = billsOf[customer.Id].Where(b => !shown.Contains(b.BillId) && (account.Start is null || b.Date >= account.Start) && MatchesNotes(b, f)).ToList();
            if (f.WithCashBills)
                rows.AddRange(others.Where(b => b.AccountId != customer.AccountId).Select(ToRow));

            var papers = pending[customer.AccountId].ToList();
            var (outside, inside) = (papers.Where(p => !p.IsInBalance).Sum(EffectOf), papers.Where(p => p.IsInBalance).Sum(EffectOf));
            var balance = account.PreviousBalance;
            var statement = new CustomerStatement(customer, account.Start, account.PreviousBalance, account.Debit, account.Credit,
                [.. rows.OrderBy(r => r.Date).Select(r => r with { Balance = balance += r.EntryId == Guid.Empty && r.Bill is not null ? 0 : r.Debit - r.Credit })],
                papers, account.Balance + outside, account.Balance - inside, others.FindAll(b => b.AccountId == customer.AccountId && !b.HasEntry),
                ages is null ? null : [.. ages[customer.AccountId].OrderByDescending(a => a.IsReceivable)]);
            if (isOne || f.ShowEmpty || statement.PreviousBalance != 0 || statement.Rows.Count > 0 || papers.Count > 0 || statement.UnrecordedBills.Count > 0)
                result.Add(statement);
        }
        return result;
    }

    // ── الأسطر ───────────────────────────────────────────────────────────────

    private static bool IsBill(ReportLine line) => line.Origin.Type is JournalEntrySourceType.Bill or JournalEntrySourceType.BillFirstPayment;

    /// <summary>أسطر الفاتورة الواحدة معاً، وغيرها كل سطر وحده.</summary>
    private static object KeyOf(LedgerRow row) => IsBill(row.Line) ? row.Line.Origin.Id : row;

    private static CustomerStatementRow ToRow(List<LedgerRow> group, Dictionary<Guid, SalesBillRow> billOf)
    {
        var l = group[0].Line;
        return new CustomerStatementRow(l.Date, l.Origin, l.EntryId, l.EntryNumber, l.IsPosted, group.Count == 1 && l.Notes.Length > 0 ? l.Notes : l.EntryNotes,
            group.Sum(r => r.Line.Debit), group.Sum(r => r.Line.Credit), 0, l.ContraAccountId, l.ContraAccountName, l.CostCenterId, l.CostCenterName, l.Class, l.BranchId, l.BranchName,
            IsBill(l) ? billOf.GetValueOrDefault(l.Origin.Id) : null);
    }

    /// <summary>فاتورة لم تُسجّل على حساب الزبون.</summary>
    private static CustomerStatementRow ToRow(SalesBillRow b) =>
        new(b.Date, new EntryOrigin(JournalEntrySourceType.Bill, b.BillId, b.Number, b.BillTypeName), Guid.Empty, 0, b.IsPosted, b.Notes, b.Net, b.Net, 0, b.AccountId, "",
            b.CostCenterId, b.CostCenterName, "", b.BranchId, b.BranchName, b);

    private static bool MatchesNotes(SalesBillRow b, CustomerStatementFilter f) =>
        (string.IsNullOrEmpty(f.NotesContain) || b.Notes.Contains(f.NotesContain, StringComparison.OrdinalIgnoreCase))
        && (string.IsNullOrEmpty(f.NotesExclude) || !b.Notes.Contains(f.NotesExclude, StringComparison.OrdinalIgnoreCase));

    // ── الأوراق ──────────────────────────────────────────────────────────────

    /// <summary>ورقة القبض تُنقص ما على الزبون، وورقة الدفع تزيده.</summary>
    private static decimal EffectOf(PendingChequeRow p) => p.Direction == ChequeDirection.Received ? -p.Remaining : p.Remaining;

    private async Task<ILookup<Guid, PendingChequeRow>> PendingAsync(CustomerStatementFilter f, List<Guid> accountIds, CancellationToken ct)
    {
        var states = Cheque.PendingStates(f.EndorsedAreReceived, f.DiscountedAreReceived, !f.HideUndelivered);
        var selected = (await documents.VisibleAsync(cheques.Query(), ct)).AsNoTracking().IgnoreAutoIncludes()
            .Where(c => accountIds.Contains(c.AccountId) && states.Contains(c.State) && (f.BranchId == null || c.BranchId == f.BranchId));
        if (f.To is { } to)
        {
            var end = EntryLines.NextDay(to);
            selected = f.ChequesByDueDate ? selected.Where(c => c.DueDate < end) : selected.Where(c => c.Date < end);
        }
        if (f.TypeIds is { Count: > 0 } typeIds)
            selected = selected.Where(c => typeIds.Contains(c.ChequeTypeId));
        if (f.CostCenterId is { } centerId && centerId != Guid.Empty)
        {
            var centerIds = await scope.OfCostCenterAsync(centerId, ct);
            selected = selected.Where(c => centerIds.Contains(c.CostCenter1Id));
        }
        // القيود التي يعرضها الكشف نفسه
        var shown = (await documents.VisibleAsync(entries.Query(), ct)).Where(e => f.Posting == EntryPosting.All || e.IsPosted == (f.Posting == EntryPosting.Posted)).Select(e => e.Id);
        var issued = sources.Query().Where(s => s.SourceType == JournalEntrySourceType.Cheque && shown.Contains(s.JournalEntryId)).Select(s => s.SourceId);
        var found = await selected.Select(c => new { Cheque = c, IsRecorded = issued.Contains(c.Id) }).ToListAsync(ct);
        var typeNames = found.Count == 0 ? [] : (await reportLines.TypeNamesAsync(ct)).Cheques;
        var convert = await currencies.ConverterAsync(f.CurrencyId, ct);
        return found.Where(x => x.Cheque.Remaining > Tolerance.Price).OrderBy(x => x.Cheque.DueDate).ThenBy(x => x.Cheque.Number).ToLookup(x => x.Cheque.AccountId, x =>
        {
            var c = x.Cheque;
            // ورقة الملف السابق أثرها في القيد الافتتاحي، إلا التي لم تُسلّم
            return new PendingChequeRow(c.Id, c.Number, c.ChequeNumber, c.ChequeTypeId, typeNames.GetValueOrDefault(c.ChequeTypeId, ""), c.Direction, c.State, c.Date, c.DueDate,
                convert(c.Value, c.CurrencyId, c.CurrencyRate, c.Date), convert(c.Remaining, c.CurrencyId, c.CurrencyRate, c.Date),
                x.IsRecorded || (c.IsTransferred && c.State != ChequeState.Undelivered), c.Notes);
        });
    }
}
