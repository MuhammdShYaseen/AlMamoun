using System.Globalization;
using AlMamoun.Application.Currencies;
using AlMamoun.Application.JournalEntries;
using AlMamoun.Application.Security;
using AlMamoun.Application.Settings;
using AlMamoun.Contracts.DTOs.Payments;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Accounting.CostCenters;
using AlMamoun.Domain.Accounting.JournalEntries;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Billing.PaymentTerms;
using AlMamoun.Domain.Customers;
using AlMamoun.Kernel.Rules;

namespace AlMamoun.Application.Payments;

/// <summary>
/// استحقاق الفواتير الآجلة. المصدر: repMaturityBill و prcGetMaturityBills و prcGetprohibitedCust و prc_InsertOrModifyMaturity و prc_DeleteMaturity.
/// </summary>
public sealed class DueBillService(
    IRepository<Bill> bills,
    IRepository<BillType> types,
    IRepository<PaymentTerm> terms,
    IRepository<BillTypeMaturityAlert> alerts,
    IRepository<Customer> customers,
    IRepository<CostCenter> costCenters,
    IRepository<JournalEntry> entries,
    IRepository<Account> accounts,
    BillDebts debts,
    DebtLinks links,
    Ledger ledger,
    CurrencyService currencies,
    ConditionFilter conditions,
    DocumentAccess access,
    CardScope scope,
    BranchAccess branches,
    MainCards mainCards,
    IUnitOfWork unitOfWork) : IDueBillService
{
    // ── القائمة ──────────────────────────────────────────────────────────────

    public async Task<IReadOnlyList<DueBillRow>> GetListAsync(DueBillFilter filter, CancellationToken ct = default)
    {
        var states = filter.States is { Count: > 0 } wanted ? wanted : [SettlementState.Open, SettlementState.Partial];
        var rows = await LoadBillsAsync(filter, ct);
        if (filter.BillConditionId is null)
            rows.AddRange(await LoadOpeningAsync(filter, ct));
        return [.. rows.Where(r => r.Amount > Tolerance.Price && states.Contains(r.State) && (filter.IsReceivable is null || r.IsReceivable == filter.IsReceivable))
            .OrderBy(r => filter.ByBillDate ? r.Date : r.DueDate).ThenBy(r => r.Date).ThenBy(r => r.Number)];
    }

    public async Task<IReadOnlyList<DueBillGroup>> GetSummaryAsync(DueBillFilter filter, DueBillGrouping groupBy, CancellationToken ct = default)
    {
        var rows = await GetListAsync(filter, ct);
        var centers = groupBy != DueBillGrouping.CostCenter ? [] : await costCenters.Query().Select(c => new { c.Id, c.Name, c.LatinName })
            .ToDictionaryAsync(c => c.Id, c => LocalName.Of(c.Name, c.LatinName), ct);
        return [.. rows.GroupBy(KeyOf).Select(g => new DueBillGroup(g.Key.Key, g.Key.Name, g.Count(), g.Sum(r => Sign(r) * r.Amount), g.Sum(r => Sign(r) * r.Settled)))
            .OrderBy(g => g.Name, StringComparer.CurrentCulture)];

        (string Key, string Name) KeyOf(DueBillRow r) => groupBy switch
        {
            DueBillGrouping.Customer => (r.CustomerId.ToString(), r.CustomerName),
            DueBillGrouping.CostCenter => (r.CostCenterId.ToString(), centers.GetValueOrDefault(r.CostCenterId, "")),
            DueBillGrouping.Vendor => Same(r.VendorNumber.ToString(CultureInfo.InvariantCulture)),
            DueBillGrouping.Salesman => Same(r.SalesmanNumber.ToString(CultureInfo.InvariantCulture)),
            _ => Same((groupBy == DueBillGrouping.BillDate ? r.Date : r.DueDate).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture))
        };
        static (string, string) Same(string key) => (key, key);
        static int Sign(DueBillRow r) => r.IsReceivable ? 1 : -1;
    }

    private async Task<List<DueBillRow>> LoadBillsAsync(DueBillFilter f, CancellationToken ct)
    {
        var ordinary = types.Query().Where(t => t.Group != BillTypeGroup.SalesOrder && t.Group != BillTypeGroup.PurchaseOrder);
        var ofBills = terms.Query().Where(t => t.OwnerType == PaymentTermOwner.Bill && !t.IsTransferred);
        var query = (await access.VisibleAsync(await conditions.ApplyAsync(bills.Query(), f.BillConditionId, ct), ct)).AsNoTracking().IgnoreAutoIncludes()
            .Where(b => b.PaymentMethod == PaymentMethod.Credit && ordinary.Any(t => t.Id == b.BillTypeId))
            .Where(b => (f.CustomerId == null || b.CustomerId == f.CustomerId) && (f.BranchId == null || b.BranchId == f.BranchId));
        if (f.BillTypeIds is { Count: > 0 } typeIds)
            query = query.Where(b => typeIds.Contains(b.BillTypeId));
        if (f.AccountId is { } accountId)
        {
            var accountIds = (await scope.OfAccountAsync(accountId, ct)).ConvertAll(a => a.Id);
            query = query.Where(b => accountIds.Contains(b.CustomerAccountId));
        }
        if (f.CustomerConditionId is { } customerConditionId)
        {
            var customerIds = (await conditions.ApplyAsync(customers.Query(), customerConditionId, ct)).Select(c => c.Id);
            query = query.Where(b => customerIds.Contains(b.CustomerId));
        }
        if (f.CostCenterId is { } costCenterId)
        {
            var centers = await scope.OfCostCenterAsync(costCenterId, ct);
            query = query.Where(b => centers.Contains(b.CostCenterId));
        }
        if (!f.WithoutTerms)
            query = query.Where(b => ofBills.Any(t => t.OwnerId == b.Id));

        var (first, next) = PeriodOf(f);
        query = f.ByBillDate
            ? query.Where(b => b.Date >= first && b.Date < next)
            : query.Where(b => ofBills.Any(t => t.OwnerId == b.Id && t.DueDate >= first && t.DueDate < next)
                || (!ofBills.Any(t => t.OwnerId == b.Id) && b.Date >= first && b.Date < next));
        var found = await (
            from b in query
            join t in types.Query() on b.BillTypeId equals t.Id
            select new { Bill = b, TypeName = t.Name, TypeLatinName = t.LatinName, t.IsInput }).ToListAsync(ct);
        var limits = await access.BillLimitsAsync(ct);
        var hidden = await HiddenCustomersAsync(ct);
        found = found.FindAll(x => limits.SeesPrices(x.Bill.BillTypeId, x.Bill.Security) && !hidden.Contains(x.Bill.CustomerId));
        var dueOf = (await ofBills.Where(t => query.Any(b => b.Id == t.OwnerId)).Select(t => new { t.OwnerId, t.DueDate }).ToListAsync(ct))
            .DistinctBy(t => t.OwnerId).ToDictionary(t => t.OwnerId, t => t.DueDate);
        var debtOf = await debts.LoadAsync(query.Select(b => b.Id), found.ToDictionary(x => x.Bill.Id, x => x.Bill.CustomerAccountId), ct);
        var convert = await currencies.ConverterAsync(f.CurrencyId, ct);
        return found.ConvertAll(x =>
        {
            var b = x.Bill;
            // الفاتورة التي لا قيد لها يُؤخذ صافيها
            var debt = debtOf.GetValueOrDefault(b.Id) ?? new BillDebts.Debt((x.IsInput ? -1 : 1) * (b.NetTotal - b.FirstPayment), 0);
            var due = dueOf.TryGetValue(b.Id, out var date) && date != Entity.NoDate ? date : b.Date.Date;
            return new DueBillRow(b.Id, false, b.Number, b.Date, b.BillTypeId, LocalName.Of(x.TypeName, x.TypeLatinName), b.CustomerId, b.CustomerName,
                b.CustomerAccountId, due, (due.Date - DateTime.Today).Days, debt.Net >= 0, convert(debt.Amount, b.CurrencyId, b.CurrencyRate, b.Date),
                convert(debt.Settled, b.CurrencyId, b.CurrencyRate, b.Date), StateOf(debt), b.CostCenterId, b.BranchId, b.VendorNumber, b.SalesmanNumber, b.Notes);
        });
    }

    private async Task<List<DueBillRow>> LoadOpeningAsync(DueBillFilter f, CancellationToken ct)
    {
        var visible = await access.VisibleAsync(entries.Query(), ct);
        var query = terms.Query().AsNoTracking().Where(t => t.OwnerType == PaymentTermOwner.Bill && t.IsTransferred && visible.Any(e => e.Id == t.OwnerId));
        if (f.AccountId is { } accountId)
        {
            var accountIds = (await scope.OfAccountAsync(accountId, ct)).ConvertAll(a => a.Id);
            query = query.Where(t => accountIds.Contains(t.CustomerAccountId));
        }
        if (f.BillTypeIds is { Count: > 0 } typeIds)
            query = query.Where(t => typeIds.Contains(t.TypeId));
        if (f.CustomerId is not null || f.CustomerConditionId is not null)
        {
            var wanted = (await conditions.ApplyAsync(customers.Query(), f.CustomerConditionId, ct)).Where(c => f.CustomerId == null || c.Id == f.CustomerId)
                .Select(c => c.AccountId);
            query = query.Where(t => wanted.Contains(t.CustomerAccountId));
        }
        var found = await (from t in query join e in entries.Query().AsNoTracking() on t.OwnerId equals e.Id select new { Term = t, Entry = e }).ToListAsync(ct);
        if (found.Count == 0)
            return [];

        var debtOf = await debts.LoadAsync(query.Select(t => t.OwnerId), found.ToDictionary(x => x.Entry.Id, x => x.Term.CustomerAccountId), ct);
        var owners = (await customers.Query().Where(c => query.Any(t => t.CustomerAccountId == c.AccountId))
            .Select(c => new { c.Id, c.AccountId, c.CustomerName, c.Number }).OrderBy(c => c.Number).ToListAsync(ct)).ToLookup(c => c.AccountId);
        var hidden = await HiddenCustomersAsync(ct);
        var names = await types.Query().Select(t => new { t.Id, t.Name, t.LatinName }).ToDictionaryAsync(t => t.Id, t => LocalName.Of(t.Name, t.LatinName), ct);
        var centers = f.CostCenterId is { } costCenterId ? await scope.OfCostCenterAsync(costCenterId, ct) : null;
        var convert = await currencies.ConverterAsync(f.CurrencyId, ct);
        var (first, next) = PeriodOf(f);
        return [.. found.Select(x =>
        {
            var (t, e) = (x.Term, x.Entry);
            var date = t.OriginDate == Entity.NoDate ? e.Date : t.OriginDate;
            var debt = debtOf.GetValueOrDefault(e.Id) ?? new BillDebts.Debt(t.Debit - t.Credit, 0);
            var customer = owners[t.CustomerAccountId].FirstOrDefault(c => f.CustomerId == null || c.Id == f.CustomerId);
            var center = e.Lines.FirstOrDefault(l => l.AccountId == t.CustomerAccountId)?.CostCenterId ?? Guid.Empty;
            return new DueBillRow(e.Id, true, e.Number, date, t.TypeId, names.GetValueOrDefault(t.TypeId, ""), customer?.Id ?? Guid.Empty,
                customer?.CustomerName ?? "", t.CustomerAccountId, t.DueDate, (t.DueDate.Date - DateTime.Today).Days, debt.Net >= 0,
                convert(debt.Amount, t.CurrencyId, t.CurrencyRate, e.Date), convert(debt.Settled, t.CurrencyId, t.CurrencyRate, e.Date), StateOf(debt), center,
                e.BranchId, 0, 0, e.Notes);
        }).Where(r => !hidden.Contains(r.CustomerId) && (centers is null || centers.Contains(r.CostCenterId)) && (f.BranchId is null || r.BranchId == f.BranchId)
            && (f.ByBillDate ? r.Date : r.DueDate) is var day && day >= first && day < next)];
    }

    private async Task<HashSet<Guid>> HiddenCustomersAsync(CancellationToken ct)
    {
        var limit = await access.LimitAsync(PermissionSubject.Customer, PermissionOperation.Browse, ct);
        return limit == int.MaxValue ? [] : [.. await customers.Query().Where(c => c.Security > limit).Select(c => c.Id).ToListAsync(ct)];
    }

    private static (DateTime First, DateTime Next) PeriodOf(DueBillFilter f) =>
        (f.From?.Date ?? new DateTime(1900, 1, 1), f.To?.Date.AddDays(1) ?? new DateTime(9000, 1, 1));

    private static SettlementState StateOf(BillDebts.Debt debt) =>
        debt.Remaining <= Tolerance.Price ? SettlementState.Settled : debt.Settled > Tolerance.Price ? SettlementState.Partial : SettlementState.Open;

    // ── التنبيه ──────────────────────────────────────────────────────────────

    // المصدر: prcGetMaturityBills
    public async Task<IReadOnlyList<DueBillRow>> GetAlertsAsync(CancellationToken ct = default)
    {
        var daysOf = (await alerts.Query().AsNoTracking().Where(a => a.IsChecked == 1).ToListAsync(ct)).DistinctBy(a => a.BillTypeId)
            .ToDictionary(a => a.BillTypeId, a => a.DaysCount);
        if (daysOf.Count == 0)
            return [];
        var rows = await LoadBillsAsync(new DueBillFilter
        {
            BillTypeIds = [.. daysOf.Keys], WithoutTerms = true, To = DateTime.Today.AddDays(daysOf.Values.Max())
        }, ct);
        return [.. rows.Where(r => r.State != SettlementState.Settled && r.DaysLeft <= daysOf[r.BillTypeId]).OrderBy(r => r.DueDate).ThenBy(r => r.Number)];
    }

    public async Task<IReadOnlyList<DueAlertResponse>> GetAlertSettingsAsync(bool ofOrders = false, CancellationToken ct = default) =>
        [.. (await (
            from a in alerts.Query()
            join t in types.Query() on a.BillTypeId equals t.Id
            where (t.Group == BillTypeGroup.SalesOrder || t.Group == BillTypeGroup.PurchaseOrder) == ofOrders
            orderby t.Group, t.SortNumber
            select new { t.Id, t.Name, t.LatinName, a.IsChecked, a.DaysCount }).ToListAsync(ct))
            .Select(x => new DueAlertResponse(x.Id, LocalName.Of(x.Name, x.LatinName), x.IsChecked == 1, x.DaysCount))];

    public Task SetAlertAsync(Guid billTypeId, DueAlertRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var type = await types.GetRequiredAsync(billTypeId, ct);
            var alert = await alerts.Query().FirstOrDefaultAsync(a => a.BillTypeId == billTypeId, ct)
                ?? throw new DomainException("DueAlertType", Messages.DueAlertTypeInvalid, LocalName.Of(type.Name, type.LatinName));
            alert.Update(daysCount: request.Days is { } days ? Math.Max(days, 0) : null, isChecked: request.IsEnabled is { } on ? (on ? 1 : 0) : null);
            return true;
        }, ct);

    // ── الاستحقاق الافتتاحي ──────────────────────────────────────────────────

    public Task<SaveResult> CreateOpeningAsync(OpeningDueRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var branchId = await branches.ResolveAsync(request.BranchId, Guid.Empty, ct);
            return await AddOpeningAsync(request, branchId, await ledger.NextNumberAsync(branchId, ct), [], ct);
        }, ct);

    public Task<SaveResult> UpdateOpeningAsync(Guid id, OpeningDueRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var (term, old) = await FindOpeningAsync(id, ct);
            var branchId = await branches.ResolveAsync(request.BranchId, old.BranchId, ct);
            var number = branchId == old.BranchId ? old.Number : await ledger.NextNumberAsync(branchId, ct);
            var taken = await links.TakeAsync([old], ct);
            await ledger.DeleteAsync(old, ct);
            terms.Remove(term);
            return await AddOpeningAsync(request, branchId, number, taken, ct);
        }, ct);

    public Task DeleteOpeningAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var (term, entry) = await FindOpeningAsync(id, ct);
            await ledger.DeleteAsync(entry, ct);
            terms.Remove(term);
            return true;
        }, ct);

    private async Task<(PaymentTerm Term, JournalEntry Entry)> FindOpeningAsync(Guid id, CancellationToken ct) =>
        (await terms.Query().FirstOrDefaultAsync(t => t.OwnerId == id && t.IsTransferred, ct) ?? throw RepositoryExtensions.NotFound<PaymentTerm>(),
            await entries.GetRequiredAsync(id, ct));

    private async Task<SaveResult> AddOpeningAsync(
        OpeningDueRequest r, Guid branchId, int number, IReadOnlyList<DebtLinks.Loose> taken, CancellationToken ct)
    {
        if (r.Value <= 0 || r.AccountId == r.ContraAccountId)
            throw new DomainException("OpeningDue", Messages.OpeningDueInvalid);
        foreach (var account in (await accounts.LoadRequiredAsync([r.AccountId, r.ContraAccountId], ct)).Values)
            account.EnsureAcceptsEntries();
        if (r.CostCenterId is { } costCenterId && costCenterId != Guid.Empty)
        {
            await costCenters.GetRequiredAsync(costCenterId, ct);
            await mainCards.EnsureCostCentersAllowedAsync([costCenterId], ct);
        }
        // نمط أول المدة هو أول أنماط النظام
        var typeId = r.BillTypeId is { } wanted
            ? (await types.GetRequiredAsync(wanted, ct)).Id
            : await types.Query().Where(t => t.Group == BillTypeGroup.System && t.SortNumber == 1).Select(t => t.Id).FirstOrDefaultAsync(ct);
        var (currencyId, rate) = await currencies.ResolveAsync(r.CurrencyId, r.CurrencyRate, r.Date, ct);
        var amount = r.Value * rate;

        var entry = new JournalEntry(r.Date);
        entry.Update(type: 1, number: number, notes: r.Notes, currencyRate: rate, security: 1, branchId: branchId, currencyId: currencyId, journalEntryTypeId: typeId);
        AddLine(r.AccountId, r.IsReceivable, r.ContraAccountId, r.Notes);
        AddLine(r.ContraAccountId, !r.IsReceivable, r.AccountId, null);
        await terms.AddAsync(PaymentTerm.Opening(entry.Id, typeId, r.AccountId, r.IsReceivable, amount, currencyId, rate, r.DueDate, r.OriginDate), ct);
        var warnings = await ledger.AddAsync(new GeneratedEntry(entry, new JournalEntrySource(entry.Id, entry.Id, JournalEntrySourceType.OpeningDue), []), post: true, ct);
        return new SaveResult(entry.Id, number, [.. warnings, .. await links.RestoreAsync(taken, entry, entry.Id, ct)]);

        void AddLine(Guid accountId, bool isDebit, Guid contraId, string? notes) => entry.AddLine(new JournalEntryLine(accountId,
            debit: isDebit ? amount : 0, credit: isDebit ? 0 : amount, notes: notes, currencyRate: rate, currencyId: currencyId, costCenterId: r.CostCenterId,
            contraAccountId: contraId));
    }
}
