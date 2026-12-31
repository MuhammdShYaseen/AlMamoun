using AlMamoun.Application.JournalEntries;
using AlMamoun.Application.Security;
using AlMamoun.Application.Settings;
using AlMamoun.Contracts.DTOs.Reports;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Accounting.CostCenters;
using AlMamoun.Domain.Accounting.Currencies;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Branches;
using AlMamoun.Domain.Inventory.Materials;
using AlMamoun.Domain.Inventory.Stores;
using AlMamoun.Kernel.Rules;

namespace AlMamoun.Application.Reports;

/// <summary>التقارير الأساسية. تُحسب من القيود المرحّلة، وبالعملة الأساسية.</summary>
public sealed class ReportService(
    IRepository<Account> accounts,
    IRepository<StoreBalance> balances,
    IRepository<Material> materials,
    IRepository<Store> stores,
    IRepository<Bill> bills,
    IRepository<BillType> billTypes,
    IRepository<CostCenter> costCenters,
    IRepository<Currency> currencies,
    IRepository<CurrencyRate> rates,
    IRepository<Branch> branches,
    EntryLines entryLines,
    AccountTrees trees,
    CardAccess access,
    DocumentAccess documents,
    StockAccess stock,
    CardScope scope,
    ConditionFilter conditions) : IReportService
{
    public async Task<TrialBalance> GetTrialBalanceAsync(DateTime? from = null, DateTime? to = null, CancellationToken ct = default)
    {
        var tree = await trees.LoadAsync(ct);
        var cards = tree.Cards;
        var posted = await entryLines.SelectAsync(new EntryReportFilter { Posting = EntryPosting.Posted }, ct, reading: EntryReading.Balances);
        var before = from is null ? [] : await SumAsync(posted.Where(r => r.EntryDate < from), ct);
        var during = await SumAsync(posted.Where(r => (from == null || r.EntryDate >= from) && (to == null || r.EntryDate <= to)), ct);

        // كل مبلغ يُجمع على حسابه وعلى كل آبائه
        var totals = new Dictionary<Guid, (decimal Previous, decimal Debit, decimal Credit)>();
        foreach (var (id, debit, credit) in before)
            AddUp(id, debit - credit, 0, 0);
        foreach (var (id, debit, credit) in during)
            AddUp(id, 0, debit, credit);

        var parents = cards.Values.Select(a => a.ParentId).ToHashSet();
        var rows = totals.Where(t => cards.TryGetValue(t.Key, out var card) && !card.IsHidden).Select(t =>
        {
            var card = cards[t.Key];
            return new TrialBalanceRow(card.Id, card.Code, card.Name, tree.ParentOf(card),
                !parents.Contains(card.Id), t.Value.Previous, t.Value.Debit, t.Value.Credit);
        }).OrderBy(r => r.Code, StringComparer.Ordinal).ToList();
        return new TrialBalance(rows, during.Sum(d => d.Debit), during.Sum(d => d.Credit));

        void AddUp(Guid id, decimal previous, decimal debit, decimal credit)
        {
            for (var depth = 0; id != Guid.Empty && depth < cards.Count + 1; depth++)
            {
                var sum = totals.GetValueOrDefault(id);
                totals[id] = (sum.Previous + previous, sum.Debit + debit, sum.Credit + credit);
                id = cards.TryGetValue(id, out var card) ? card.ParentId : Guid.Empty;
            }
        }
    }

    private static async Task<List<(Guid AccountId, decimal Debit, decimal Credit)>> SumAsync(IQueryable<EntryRow> rows, CancellationToken ct) =>
        (await rows.GroupBy(r => r.Line.AccountId).Select(g => new { g.Key, Debit = g.Sum(r => r.Line.Debit), Credit = g.Sum(r => r.Line.Credit) }).ToListAsync(ct))
        .ConvertAll(g => (g.Key, g.Debit, g.Credit));

    // المصدر: RepGetDiscDetails و prcGetDiscAccList
    public async Task<IReadOnlyList<BillAdjustmentRow>> GetBillAdjustmentsAsync(
        DateTime? from = null, DateTime? to = null, Guid? billTypeId = null, Guid? accountId = null, Guid? customerId = null, CancellationToken ct = default)
    {
        var accountIds = accountId is { } id ? (await scope.OfAccountAsync(id, ct)).ConvertAll(a => a.Id) : null;
        var limits = await documents.BillLimitsAsync(ct);
        var accountLimit = await access.LimitAsync(PermissionSubject.Account, PermissionOperation.Browse, ct);
        var selected = (await documents.VisibleAsync(bills.Query(), ct)).Where(b => (from == null || b.Date >= from) && (to == null || b.Date <= to)
            && (billTypeId == null || b.BillTypeId == billTypeId) && (customerId == null || b.CustomerId == customerId));
        return [.. (await (
            from b in selected
            from d in b.Adjustments
            join t in billTypes.Query() on b.BillTypeId equals t.Id
            join a in accounts.Query() on d.AccountId equals a.Id
            where a.Security <= accountLimit && (accountIds == null || accountIds.Contains(a.Id)) && (billTypeId != null || (t.Group != BillTypeGroup.SalesOrder && t.Group != BillTypeGroup.PurchaseOrder))
            orderby b.Date, b.Number, d.Number
            select new
            {
                b.Id, b.Number, b.Date, b.Security, TypeId = t.Id, TypeName = t.Name, TypeLatinName = t.LatinName, b.CustomerName, AccountId = a.Id, a.Code, a.Name,
                a.LatinName, d.Discount, d.Extra, d.Notes
            }).ToListAsync(ct)).Select(r => new BillAdjustmentRow(r.Id, r.Number, r.Date, r.TypeId, LocalName.Of(r.TypeName, r.TypeLatinName), r.CustomerName,
                r.AccountId, r.Code, LocalName.Of(r.Name, r.LatinName), limits.SeesPrices(r.TypeId, r.Security) ? r.Discount : 0,
                limits.SeesPrices(r.TypeId, r.Security) ? r.Extra : 0, r.Notes))];
    }

    public async Task<AccountStatement> GetAccountStatementAsync(
        Guid accountId, DateTime? from = null, DateTime? to = null, CancellationToken ct = default)
    {
        var cards = await accounts.Query().AsNoTracking()
            .Select(a => new { a.Id, a.Code, a.Name, a.LatinName, a.ParentId, a.Security }).ToDictionaryAsync(a => a.Id, ct);
        var root = cards.GetValueOrDefault(accountId) ?? throw RepositoryExtensions.NotFound<Account>();
        await access.EnsureAsync(PermissionSubject.Account, PermissionOperation.Browse, root.Security, ct);
        var ids = (await scope.OfAccountAsync(accountId, ct)).ConvertAll(a => a.Id);

        var posted = (await entryLines.SelectAsync(new EntryReportFilter { Posting = EntryPosting.Posted }, ct)).Where(r => ids.Contains(r.Line.AccountId));
        var previous = from is null ? 0 : (await SumAsync(posted.Where(r => r.EntryDate < from), ct)).Sum(s => s.Debit - s.Credit);
        var lines = await posted.Where(r => (from == null || r.EntryDate >= from) && (to == null || r.EntryDate <= to))
            .OrderBy(r => r.EntryDate).ThenBy(r => r.EntryNumber).ThenBy(r => r.Line.Number)
            .Select(r => new { Date = r.EntryDate, r.EntryId, r.EntryNumber, r.Line.AccountId, r.Line.Debit, r.Line.Credit, r.Line.Notes }).ToListAsync(ct);

        var balance = previous;
        var rows = lines.Select(l => new StatementRow(l.Date, l.EntryId, l.EntryNumber,
            LocalName.Of(cards[l.AccountId].Name, cards[l.AccountId].LatinName), l.Debit, l.Credit, l.Notes,
            balance += l.Debit - l.Credit)).ToList();
        return new AccountStatement(root.Id, root.Code, LocalName.Of(root.Name, root.LatinName), previous, rows, balance);
    }

    // المصدر: prcAccount_getBalance و fnAccount_getBalance و prcGetAccBalance
    public async Task<AccountBalance> GetAccountBalanceAsync(
        Guid accountId, DateTime? from = null, DateTime? to = null, Guid? currencyId = null, Guid? costCenterId = null,
        Guid? contraAccountId = null, bool includeUnposted = false, CancellationToken ct = default)
    {
        var root = await accounts.GetRequiredAsync(accountId, ct);
        await access.EnsureAsync(PermissionSubject.Account, PermissionOperation.Browse, root.Security, ct);
        var accountIds = (await scope.OfAccountAsync(accountId, ct)).ConvertAll(a => a.Id);
        var centerIds = costCenterId is { } center && center != Guid.Empty ? await scope.OfCostCenterAsync(center, ct) : null;
        var currency = currencyId is { } wanted && wanted != Guid.Empty
            ? await currencies.GetRequiredAsync(wanted, ct)
            : await currencies.Query().OrderBy(c => c.Number).FirstOrDefaultAsync(ct)
                ?? throw new DomainException("NotFound", Messages.DefaultCurrencyMissing);

        var posting = new EntryReportFilter { Posting = includeUnposted ? EntryPosting.All : EntryPosting.Posted };
        var query = (await entryLines.SelectAsync(posting, ct, reading: EntryReading.Balances)).Select(r => r.Line)
            .Where(l => accountIds.Contains(l.AccountId))
            .Where(l => (from == null || l.Date >= from) && (to == null || l.Date <= to))
            .Where(l => contraAccountId == null || l.ContraAccountId == contraAccountId);
        if (centerIds is not null)
            query = query.Where(l => centerIds.Contains(l.CostCenterId));
        var lines = await query.GroupBy(l => new { l.CurrencyId, l.CurrencyRate, l.Date })
            .Select(g => new { g.Key, Debit = g.Sum(l => l.Debit), Credit = g.Sum(l => l.Credit) }).ToListAsync(ct);

        var history = await rates.Query().AsNoTracking().Where(r => r.CurrencyId == currency.Id).ToListAsync(ct);
        return new AccountBalance(accountId, currency.Id, CurrencyConverter.RateAt(currency, DateTime.Now, history),
            lines.Sum(l => Convert(l.Debit, l.Key.CurrencyId, l.Key.CurrencyRate, l.Key.Date)),
            lines.Sum(l => Convert(l.Credit, l.Key.CurrencyId, l.Key.CurrencyRate, l.Key.Date)));

        decimal Convert(decimal amount, Guid lineCurrencyId, decimal lineRate, DateTime date) =>
            CurrencyConverter.FromBase(amount, lineCurrencyId, lineRate, currency, date, history);
    }

    // المصدر: prcMaterial_GetStoreQty و prcGetStoreQntByBranch
    public async Task<IReadOnlyList<MaterialQuantityRow>> GetMaterialQuantitiesAsync(
        Guid materialId, Guid? storeId = null, bool byStore = true, bool byExpireDate = false, bool byClass = false,
        bool byCostCenter = false, Guid? branchId = null, bool byBranch = false, CancellationToken ct = default)
    {
        var material = await materials.GetRequiredAsync(materialId, ct);
        await access.EnsureMaterialAsync(material, PermissionOperation.Browse, ct);
        await access.EnsureAsync(PermissionSubject.MaterialBalance, PermissionOperation.Enter, material.Security, ct);
        var seesStore = await access.TreeAsync(PermissionSubject.Store, PermissionOperation.Browse, ct);
        var seesCenter = byCostCenter ? await access.TreeAsync(PermissionSubject.CostCenter, PermissionOperation.Browse, ct) : _ => true;
        var storeIds = storeId is { } store ? await scope.OfStoreAsync(store, ct) : null;
        var moves = await (
            from b in bills.Query().Where(b => b.IsPosted && (branchId == null || b.BranchId == branchId))
            from i in b.Items
            join t in billTypes.Query() on b.BillTypeId equals t.Id
            where i.MaterialId == materialId
            select new
            {
                StoreId = i.StoreId == Guid.Empty ? b.StoreId : i.StoreId,
                CostCenterId = i.CostCenterId == Guid.Empty ? b.CostCenterId : i.CostCenterId,
                b.BranchId, i.ExpireDate, i.ClassName, t.IsInput, Quantity = i.Quantity + i.BonusQuantity
            }).ToListAsync(ct);

        var storeNames = await stores.Query().Select(s => new { s.Id, s.Name, s.LatinName })
            .ToDictionaryAsync(s => s.Id, s => LocalName.Of(s.Name, s.LatinName), ct);
        var centerNames = await costCenters.Query().Select(c => new { c.Id, c.Name, c.LatinName })
            .ToDictionaryAsync(c => c.Id, c => LocalName.Of(c.Name, c.LatinName), ct);
        var branchNames = !byBranch ? [] : await branches.Query().Select(b => new { b.Id, b.Name, b.LatinName })
            .ToDictionaryAsync(b => b.Id, b => LocalName.Of(b.Name, b.LatinName), ct);
        return [.. moves.Where(m => (storeIds is null || storeIds.Contains(m.StoreId)) && seesStore(m.StoreId) && seesCenter(m.CostCenterId))
            .GroupBy(m => (
                Store: byStore ? m.StoreId : (Guid?)null,
                Expire: byExpireDate && material.HasExpireDate ? m.ExpireDate : (DateTime?)null,
                Class: byClass ? m.ClassName : null,
                Center: byCostCenter ? m.CostCenterId : (Guid?)null,
                Branch: byBranch ? m.BranchId : (Guid?)null))
            .Select(g => new MaterialQuantityRow(g.Key.Store, Name(storeNames, g.Key.Store), g.Key.Expire, g.Key.Class,
                g.Key.Center, Name(centerNames, g.Key.Center),
                g.Key.Branch, Name(branchNames, g.Key.Branch), g.Sum(m => m.IsInput ? m.Quantity : -m.Quantity)))
            .Where(r => Math.Abs(r.Quantity) > Tolerance.Quantity)
            .OrderBy(r => r.ExpireDate).ThenBy(r => r.ClassName).ThenBy(r => r.StoreName).ThenBy(r => r.BranchName)];

        static string? Name(Dictionary<Guid, string> names, Guid? id) => id is { } key ? names.GetValueOrDefault(key, "") : null;
    }

    public async Task<IReadOnlyList<StockRow>> GetStockAsync(
        Guid? storeId = null, Guid? materialId = null, Guid? conditionId = null, CancellationToken ct = default)
    {
        await stock.EnsureBalanceAsync(ct);
        var rights = await stock.LoadAsync(ct);
        var (quantityLimit, averageLimit) = (rights.Quantity, rights.Average);
        var seesStore = await access.TreeAsync(PermissionSubject.Store, PermissionOperation.Browse, ct);
        var selected = await access.MaterialsAsync(await conditions.ApplyAsync(materials.Query(), conditionId, ct), PermissionOperation.Browse, ct);
        var storeIds = storeId is { } store ? await scope.OfStoreAsync(store, ct) : [];
        return (await (
            from b in balances.Query().AsNoTracking()
            join m in selected on b.MaterialId equals m.Id
            join s in stores.Query() on b.StoreId equals s.Id
            where b.Quantity != 0 && m.Security <= quantityLimit && (storeId == null || storeIds.Contains(b.StoreId)) && (materialId == null || b.MaterialId == materialId)
            orderby m.Code, s.Code
            select new StockRow(m.Id, m.Code, m.Name, m.Unit1, s.Id, s.Name, b.Quantity,
                m.Security <= averageLimit ? m.AveragePrice : 0)).ToListAsync(ct)).FindAll(r => seesStore(r.StoreId));
    }
}
