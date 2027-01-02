using AlMamoun.Application.Currencies;
using AlMamoun.Contracts.DTOs.Reports;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Accounting.JournalEntries;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Billing.PaymentTerms;
using AlMamoun.Domain.Inventory.Materials;
using AlMamoun.Domain.Inventory.Stores;
using AlMamoun.Kernel.Rules;

namespace AlMamoun.Application.Reports;

/// <summary>
/// المبيعات وأرباحها. المصدر: RepDayBill و RepDayBill_Bu و RepDayBill_BuBi و repDayBillQnt، و repBuProfits و repBuProfitsNoCost و repBuProfitsWithCost
/// و repMatProfit و repProductProfit، و repGetMatprofitsbyBill و repGetStoreSalesCompareStore و RepTotalSalesCost و repSalesManMovement.
/// </summary>
public sealed class SalesReportService(
    IRepository<Bill> bills,
    IRepository<JournalEntrySource> sources,
    IRepository<PaymentTerm> terms,
    IRepository<Account> accounts,
    IRepository<Store> stores,
    StockLines stockLines,
    StockNames names,
    StockPrices stockPrices,
    EntryLines entryLines,
    CardScope scope,
    ReportChecks checks,
    CurrencyService currencies) : ISalesReportService
{
    /// <summary>ما يلزم من رأس الفاتورة ولا يرد في أقلامها. المبالغ بالعملة الأساسية.</summary>
    private sealed record Head
    {
        public Guid Id { get; init; }
        public Guid StoreId { get; init; }
        public Guid CostCenterId { get; init; }
        public Guid AccountId { get; init; }
        public Guid ChequeTypeId { get; init; }
        public Guid CurrencyId { get; init; }
        public decimal CurrencyRate { get; init; }
        public decimal Total { get; init; }
        public decimal Discount { get; init; }
        public decimal Extra { get; init; }
        public decimal Vat { get; init; }
        public decimal SalesTax { get; init; }
        public decimal FirstPayment { get; init; }
        public string Text1 { get; init; } = "";
        public string Text2 { get; init; } = "";
        public string Text3 { get; init; } = "";
        public string Text4 { get; init; } = "";
    }

    // ── الفواتير ─────────────────────────────────────────────────────────────

    public async Task<SalesBillsReport> GetBillsAsync(SalesBillsFilter f, CancellationToken ct = default)
    {
        var (from, to) = StockLines.PeriodOf(f);
        var marks = await checks.LoadAsync(CheckedReport.Bills, f.IsChecked, f.AllUsersChecks, ct);
        var lines = (await stockLines.LoadAsync(f, from, to, ct, by: [StockDimension.Customer])).Lines
            .Where(l => marks.IsWanted(l.BillId) && (f.NumberFrom is null || l.BillNumber >= f.NumberFrom) && (f.NumberTo is null || l.BillNumber <= f.NumberTo));
        var rows = (await BuildAsync(lines, f, f.WithItems, ct)).Where(r => (f.NetFrom is null || r.Net >= f.NetFrom) && (f.NetTo is null || r.Net <= f.NetTo)
            && (f.HasEntry is null || r.HasEntry == f.HasEntry) && (f.ChequeTypeId is null || r.ChequeTypeId == f.ChequeTypeId)).Select(r => r with { Check = marks.Of(r.BillId) }).ToList();
        IReadOnlyList<SalesBillRow> ordered = f.Order switch
        {
            SalesBillOrder.Number => [.. rows.OrderBy(r => r.Number)],
            SalesBillOrder.Customer => [.. rows.OrderBy(r => r.CustomerName, StringComparer.Ordinal)],
            SalesBillOrder.Profit => [.. rows.OrderByDescending(r => r.Profits)],
            SalesBillOrder.Net => [.. rows.OrderByDescending(r => r.Net)],
            _ => rows
        };
        return new SalesBillsReport(ordered, [.. rows.GroupBy(r => r.BillTypeId).Select(g =>
        {
            var first = g.First();
            return new SalesTypeTotal(g.Key, first.BillTypeName, first.Kind, first.IsInput, g.Count(), g.Sum(r => r.Quantity), g.Sum(r => r.Value), g.Sum(r => r.Discount),
                g.Sum(r => r.Extra), g.Sum(r => r.Vat), g.Sum(r => r.SalesTax), g.Sum(r => r.Net), g.Sum(r => r.Cash), g.Sum(r => r.Credit), g.Sum(r => r.Sales), g.Sum(r => r.Cost));
        }).OrderBy(t => t.Kind).ThenBy(t => t.BillTypeName, StringComparer.Ordinal)]);
    }

    /// <summary>فواتير الأقلام بترتيب التاريخ.</summary>
    private async Task<List<SalesBillRow>> BuildAsync(IEnumerable<StockLine> lines, StockReportFilter f, bool withItems, CancellationToken ct)
    {
        var groups = MaterialMoveReportService.InOrder(lines).GroupBy(l => l.BillId).ToList();
        var ids = groups.ConvertAll(g => g.Key);
        var heads = (await bills.Query().IgnoreAutoIncludes().Select(b => new Head
        {
            Id = b.Id, StoreId = b.StoreId, CostCenterId = b.CostCenterId, AccountId = b.CustomerAccountId, ChequeTypeId = b.ChequeTypeId, CurrencyId = b.CurrencyId,
            CurrencyRate = b.CurrencyRate, Total = b.Total, Discount = b.TotalDiscount, Extra = b.TotalExtra, Vat = b.Vat, SalesTax = b.TotalSalesTax, FirstPayment = b.FirstPayment,
            Text1 = b.TextField1, Text2 = b.TextField2, Text3 = b.TextField3, Text4 = b.TextField4
        }).WithIdsAsync(ids, h => h.Id, ct)).ToDictionary(h => h.Id);
        var withEntry = (await sources.Query().Select(s => new { s.SourceId }).WithIdsAsync(ids, s => s.SourceId, ct)).Select(s => s.SourceId).ToHashSet();
        var dues = new Dictionary<Guid, DateTime>();
        foreach (var due in await terms.Query().Where(t => t.OwnerType == PaymentTermOwner.Bill).Select(t => new { t.OwnerId, t.DueDate }).WithIdsAsync(ids, t => t.OwnerId, ct))
            dues[due.OwnerId] = due.DueDate;
        var convert = await currencies.ConverterAsync(f.CurrencyId, ct);
        var loaded = await MaterialMoveReportService.NamesAsync(names, ct);
        var isWhole = !SelectsItems(f);
        var hasTypes = f.BillTypeIds is { Count: > 0 };

        return groups.ConvertAll(g =>
        {
            var (first, head) = (g.First(), heads[g.Key]);
            decimal In(decimal amount) => first.SeesPrices ? convert(amount, head.CurrencyId, head.CurrencyRate, first.Date) : 0;
            // الفاتورة كلها من رأسها، لأن حسمها لا يظهر في أقلامها إذا كانت بلا قيمة
            var (value, discount, extra, vat) = isWhole
                ? (In(head.Total), In(head.Discount), In(head.Extra), In(head.Vat))
                : (g.Sum(l => l.Value), g.Sum(l => l.Discount), g.Sum(l => l.Extra), g.Sum(l => l.Vat));
            var net = value - discount + extra + vat;
            var whole = In(head.Total - head.Discount + head.Extra + head.Vat);
            // ما لا يدخل في الأرباح، مثل المشتريات، لا يُعرض له ربح إلا إذا طُلب نمطه
            var selling = g.Where(l => hasTypes || l.CountsInProfits).ToList();
            var share = isWhole ? 1 : whole == 0 ? 0 : net / whole;
            return new SalesBillRow
            {
                BillId = g.Key, Number = first.BillNumber, Date = first.Date, BillTypeId = first.TypeId, BillTypeName = StockReportService.NameOf(loaded.Types, first.TypeId),
                Kind = first.Kind, IsInput = first.IsInput, IsPosted = first.IsPosted, HasEntry = withEntry.Contains(g.Key), CustomerId = first.CustomerId,
                CustomerName = first.CustomerName, AccountId = head.AccountId, PaymentMethod = first.PaymentMethod, ChequeTypeId = head.ChequeTypeId, StoreId = head.StoreId,
                StoreName = StockReportService.NameOf(loaded.Stores, head.StoreId), CostCenterId = head.CostCenterId,
                CostCenterName = StockReportService.NameOf(loaded.Centers, head.CostCenterId), BranchId = first.BranchId,
                BranchName = StockReportService.NameOf(loaded.Branches, first.BranchId), SalesmanNumber = first.SalesmanNumber, VendorNumber = first.VendorNumber,
                DueDate = dues.TryGetValue(g.Key, out var due) && due != Entity.NoDate ? due : null, Quantity = g.Sum(l => l.Moved / StockLines.FactorOf(f.Unit, l)), Value = value,
                Discount = discount, Extra = extra, Vat = vat, SalesTax = In(head.SalesTax) * share,
                Cash = first.PaymentMethod == PaymentMethod.Cash ? net : In(head.FirstPayment) * share, Sales = selling.Sum(ProfitSum.SalesOf), Cost = selling.Sum(l => l.Cost),
                Notes = first.BillNotes, TextField1 = head.Text1, TextField2 = head.Text2, TextField3 = head.Text3, TextField4 = head.Text4,
                Items = withItems ? [.. g.Select(l => MaterialMoveReportService.ToRow(l, f.Unit, loaded))] : []
            };
        });
    }

    /// <summary>هل في الشروط ما يختار بعض أقلام الفاتورة؟</summary>
    private static bool SelectsItems(StockReportFilter f) =>
        IsSet(f.MaterialId) || IsSet(f.GroupId) || IsSet(f.ConditionId) || f.MaterialType is not null || IsSet(f.StoreId) || IsSet(f.CostCenterId)
        || f.Class is { Length: > 0 } || f.NotesContain is { Length: > 0 } || f.NotesExclude is { Length: > 0 };

    private static bool IsSet(Guid? id) => id is { } value && value != Guid.Empty;

    // ── الأرباح ──────────────────────────────────────────────────────────────

    public async Task<ProfitReport> GetProfitsAsync(ProfitFilter f, CancellationToken ct = default)
    {
        var (from, to) = StockLines.PeriodOf(f);
        var lines = Selling((await stockLines.LoadAsync(f with { Posting = EntryPosting.Posted }, from, to, ct, by: f.By)).Lines, f);
        var keys = await names.KeysAsync(f.By, f.RollUp, ct);
        var rows = new Dictionary<StockKey[], (StockLine First, ProfitSum Sum)>(StockKeys.Comparer.Instance);
        var (total, byMaterial) = (new ProfitSum(), new Dictionary<Guid, decimal>());
        foreach (var l in lines)
        {
            var factor = StockLines.FactorOf(f.Unit, l);
            total.Add(l, factor);
            byMaterial[l.Card.Id] = byMaterial.GetValueOrDefault(l.Card.Id) + (l.IsInput ? -l.Profits : l.Profits);
            foreach (var key in keys.Of(l))
            {
                if (!rows.TryGetValue(key, out var row))
                    rows[key] = row = (l, new ProfitSum());
                row.Sum.Add(l, factor);
            }
        }
        var result = keys.InOrder(rows, r => r.Key).Select(r => new ProfitRow(r.Key, keys.UnitName(f.Unit, r.Value.First), r.Value.Sum.ToTotals(),
            Percent(r.Value.Sum.Sales, total.Sales), Percent(r.Value.Sum.Profits, total.Profits)));
        if (f.OrderByProfit)
            result = result.OrderByDescending(r => r.Totals.Profits);
        return new ProfitReport([.. f.Top > 0 ? result.Take(f.Top) : result], total.ToTotals(), byMaterial.Values.Where(p => p > 0).Sum(), byMaterial.Values.Where(p => p < 0).Sum());
    }

    private static decimal Percent(decimal part, decimal whole) => whole == 0 ? 0 : part / whole * 100;

    /// <summary>الأنماط المطلوبة، وإلا فما يدخل في الأرباح.</summary>
    private static List<StockLine> Selling(List<StockLine> lines, StockReportFilter f) => f.BillTypeIds is { Count: > 0 } ? lines : lines.FindAll(l => l.CountsInProfits);

    // ── نتيجة كل مادة ────────────────────────────────────────────────────────

    public async Task<MaterialResultsReport> GetMaterialResultsAsync(MaterialResultsFilter filter, CancellationToken ct = default)
    {
        var f = filter with { BillTypeIds = null };
        var (from, to) = StockLines.PeriodOf(f);
        var lines = (await stockLines.LoadAsync(f, null, to, ct, reading: StockReading.Balance)).Lines;
        var typeNames = await names.LoadAsync(StockDimension.BillType, ct);
        Func<Guid, Guid, decimal> openingPrice, closingPrice;
        if (from is { } start)
            (openingPrice, closingPrice) = await stockPrices.LoadAsync(f, f.Method, start.AddDays(-1), to, ct);
        else
            openingPrice = closingPrice = await stockPrices.LoadAsync(f, f.Method, to, ct);
        var types = lines.Where(l => from is null || l.Date >= from).DistinctBy(l => l.TypeId).Select(l => new ResultType(l.TypeId, StockReportService.NameOf(typeNames, l.TypeId), l.Kind, l.IsInput))
            .OrderBy(t => t.Kind).ThenBy(t => t.Name, StringComparer.Ordinal).ToList();

        var rows = new List<MaterialResultRow>();
        foreach (var g in lines.GroupBy(l => l.Card).OrderBy(g => g.Key.Code, StringComparer.Ordinal))
        {
            var (card, unit) = (g.Key, StockLines.UnitOf(f.Unit, g.Key));
            var factor = card.UnitFactor(unit);
            var period = g.Where(l => from is null || l.Date >= from).ToLookup(l => l.TypeId);
            // الخدمة لا مخزون لها
            var opening = card.IsService ? 0 : g.Where(l => l.Date < from).Sum(l => l.Signed);
            var closing = card.IsService ? 0 : g.Sum(l => l.Signed);
            if (period.Count == 0 && Math.Abs(closing) <= Tolerance.Quantity)
                continue;
            var (openingValue, closingValue) = (opening * openingPrice(card.Id, Guid.Empty), closing * closingPrice(card.Id, Guid.Empty));
            var cells = types.ConvertAll(t => new ResultCell(period[t.BillTypeId].Sum(l => l.Moved) / factor, period[t.BillTypeId].Sum(l => l.Value - l.Discount + l.Extra)));
            rows.Add(new MaterialResultRow(card.Id, card.Code, StockKeys.NameOf(card), card.UnitName(unit), opening / factor, openingValue, cells, closing / factor, closingValue,
                types.Zip(cells, (t, c) => t.IsInput ? -c.Value : c.Value).Sum() - openingValue + closingValue));
        }
        return new MaterialResultsReport(types, rows, rows.Sum(r => r.OpeningValue), rows.Sum(r => r.ClosingValue), rows.Sum(r => r.Result));
    }

    // ── مبيعات مستودع ────────────────────────────────────────────────────────

    public async Task<IReadOnlyList<StoreSalesRow>> GetStoreSalesAsync(StoreSalesFilter f, CancellationToken ct = default)
    {
        var (from, to) = StockLines.PeriodOf(f);
        await stores.GetRequiredAsync(f.StoreId ?? Guid.Empty, ct);
        await stores.GetRequiredAsync(f.SupplyStoreId ?? Guid.Empty, ct);
        var sold = Selling((await stockLines.LoadAsync(f, from, to, ct, withServices: false)).Lines, f).ToLookup(l => l.Card.Id, l => -l.Signed);
        var (cards, own) = await StockOfAsync(f.StoreId);
        var (_, supply) = await StockOfAsync(f.SupplyStoreId);
        return [.. cards.Values.OrderBy(m => m.Code, StringComparer.Ordinal).Select(m =>
        {
            var unit = StockLines.UnitOf(f.Unit, m);
            var factor = m.UnitFactor(unit);
            return new StoreSalesRow(m.Id, m.Code, StockKeys.NameOf(m), m.UnitName(unit), sold[m.Id].Sum() / factor, own[m.Id].Sum() / factor, supply[m.Id].Sum() / factor);
        }).Where(r => IsAny(r.Sold) ? f.IncludeUnavailable || IsAny(r.SupplyStock) : f.IncludeUnsold && IsAny(r.SupplyStock))];

        static bool IsAny(decimal quantity) => Math.Abs(quantity) > Tolerance.Quantity;

        async Task<(IReadOnlyDictionary<Guid, Material> Cards, ILookup<Guid, decimal> Stock)> StockOfAsync(Guid? storeId)
        {
            var data = await stockLines.LoadAsync(new StockReportFilter
            {
                To = to, MaterialId = f.MaterialId, GroupId = f.GroupId, ConditionId = f.ConditionId, MaterialType = f.MaterialType, StoreId = storeId
            }, null, to, ct, withServices: false, reading: StockReading.Balance);
            return (data.Cards, data.Lines.ToLookup(l => l.Card.Id, l => l.Signed));
        }
    }

    // ── كلفة المبيعات مع المصاريف ────────────────────────────────────────────

    public async Task<SalesCostReport> GetSalesCostAsync(SalesCostFilter f, CancellationToken ct = default)
    {
        var (from, to) = StockLines.PeriodOf(f);
        var account = await accounts.GetRequiredAsync(f.ExpenseAccountId ?? Guid.Empty, ct);
        var accountIds = (await scope.OfAccountAsync(account.Id, ct)).ConvertAll(a => a.Id);
        var expenses = (await EntrySumsAsync(f, from, to, r => r.Where(x => accountIds.Contains(x.Line.AccountId)), ct)).Sum(s => s.Amount);

        var lines = Selling((await stockLines.LoadAsync(f with { Posting = EntryPosting.Posted }, from, to, ct)).Lines, f);
        var rows = lines.GroupBy(l => l.Card).OrderBy(g => g.Key.Code, StringComparer.Ordinal).Select(g =>
        {
            var (card, unit, sum) = (g.Key, StockLines.UnitOf(f.Unit, g.Key), new ProfitSum());
            foreach (var l in g)
                sum.Add(l, card.UnitFactor(unit));
            var totals = sum.ToTotals();
            var weight = f.PriceBasis is { } price ? totals.Quantity * card.SellingPrice(price, unit)
                : f.Basis == CostApportionment.Value ? totals.Sales
                : totals.Quantity * card.ApportionFactor(f.Basis);
            return new SalesCostRow(card.Id, card.Code, StockKeys.NameOf(card), card.UnitName(unit), totals.Quantity, totals.Sales, totals.Cost, weight, 0);
        }).ToList();
        var whole = rows.Sum(r => r.Weight);
        if (whole != 0)
            rows = rows.ConvertAll(r => r with { Expenses = expenses * r.Weight / whole });
        return new SalesCostReport(rows, expenses, whole == 0 ? expenses : 0, rows.Sum(r => r.Sales), rows.Sum(r => r.TotalCost));
    }

    /// <summary>مجموع حركة القيود لكل حساب بعملة التقرير، مدين ناقص دائن.</summary>
    private async Task<List<(Guid AccountId, decimal Amount)>> EntrySumsAsync(
        StockReportFilter f, DateTime? from, DateTime to, Func<IQueryable<EntryRow>, IQueryable<EntryRow>> select, CancellationToken ct)
    {
        var end = EntryLines.NextDay(to);
        var rows = select(await entryLines.SelectAsync(new EntryReportFilter { Posting = f.Posting, CostCenterId = f.CostCenterId, BranchId = f.BranchId }, ct))
            .Where(r => r.Line.Date < end);
        if (from is { } start)
            rows = rows.Where(r => r.Line.Date >= start);
        var convert = await currencies.ConverterAsync(f.CurrencyId, ct);
        return [.. (await EntryLines.SumAsync(rows, ct)).GroupBy(s => s.AccountId)
            .Select(g => (g.Key, g.Sum(s => convert(s.Debit - s.Credit, s.CurrencyId, s.Rate == 0 ? 1 : s.Rate, s.Date))))];
    }

    // ── المندوب ──────────────────────────────────────────────────────────────

    /// <summary>المندوب في الأصل بطاقة توزيع لها مركز كلفة. هنا مركز الكلفة، أو رقم المندوب أو البائع المكتوب في الفواتير والسندات.</summary>
    public async Task<SalesmanReport> GetSalesmanAsync(SalesmanFilter f, CancellationToken ct = default)
    {
        var (from, to) = StockLines.PeriodOf(f);
        var lines = Selling((await stockLines.LoadAsync(f, from, to, ct)).Lines, f);
        var price = await stockPrices.LoadAsync(f, f.Method, to, ct);
        var goods = lines.GroupBy(l => l.Card).OrderBy(g => g.Key.Code, StringComparer.Ordinal).Select(g =>
        {
            var (card, unit, sum) = (g.Key, StockLines.UnitOf(f.Unit, g.Key), new ProfitSum());
            foreach (var l in g)
                sum.Add(l, card.UnitFactor(unit));
            var totals = sum.ToTotals();
            return new SalesmanMaterialRow(card.Id, card.Code, StockKeys.NameOf(card), card.UnitName(unit), totals.Quantity, totals.Bonus, totals.Value,
                totals.Bonus * card.UnitFactor(unit) * price(card.Id, Guid.Empty));
        }).ToList();

        var rows = await BuildAsync(lines, f, false, ct);
        var priced = lines.Where(l => l.SeesPrices).Select(l => l.BillId).ToHashSet();
        var accountCards = await names.LoadAsync(StockDimension.CustomerAccount, ct);
        var customers = await names.LoadAsync(StockDimension.Customer, ct);
        var receipts = await ReceiptsAsync(f, from, to, customers, ct);
        var sales = rows.ToLookup(r => customers.GetValueOrDefault(r.CustomerId)?.ParentId ?? Guid.Empty);
        var byAccount = sales.Select(g => g.Key).Union(receipts.Keys).Select(id => new SalesmanCustomerRow(id, accountCards.GetValueOrDefault(id)?.Code ?? "",
                StockReportService.NameOf(accountCards, id), sales[id].Sum(r => r.IsInput ? -r.Net : r.Net), sales[id].Sum(r => r.IsInput ? -r.Cash : r.Cash), receipts.GetValueOrDefault(id)))
            .OrderBy(r => r.Code, StringComparer.Ordinal).ToList();
        return new SalesmanReport(goods, await AdjustmentsAsync(rows.FindAll(r => priced.Contains(r.BillId)), f, accountCards, ct), byAccount, byAccount.Sum(r => r.Sales), byAccount.Sum(r => r.CashInBills + r.Receipts));
    }

    /// <summary>المقبوض من الزبائن بسندات، حسب الحساب.</summary>
    private async Task<Dictionary<Guid, decimal>> ReceiptsAsync(
        SalesmanFilter f, DateTime? from, DateTime to, IReadOnlyDictionary<Guid, StockNames.Card> customers, CancellationToken ct)
    {
        var owned = f.CustomerId is { } customerId ? [customers.GetValueOrDefault(customerId)?.ParentId ?? Guid.Empty]
            : IsSet(f.AccountId) ? (await scope.OfAccountAsync(f.AccountId!.Value, ct)).ConvertAll(a => a.Id) : null;
        var customerAccounts = customers.Values.Select(c => c.ParentId).ToHashSet();
        var vouchers = sources.Query().Where(s => s.SourceType == JournalEntrySourceType.PaymentVoucher).Select(s => s.JournalEntryId);
        var sums = await EntrySumsAsync(f, from, to, rows =>
        {
            rows = rows.Where(r => vouchers.Contains(r.EntryId));
            if (f.SalesmanNumber is { } number)
                rows = rows.Where(r => r.Line.SalesmanNumber == number);
            if (f.VendorNumber is { } vendor)
                rows = rows.Where(r => r.Line.VendorNumber == vendor);
            return rows;
        }, ct);
        return sums.Where(s => customerAccounts.Contains(s.AccountId) && owned?.Contains(s.AccountId) != false).ToDictionary(s => s.AccountId, s => -s.Amount);
    }

    private async Task<List<SalesmanAdjustmentRow>> AdjustmentsAsync(
        List<SalesBillRow> rows, StockReportFilter f, IReadOnlyDictionary<Guid, StockNames.Card> cards, CancellationToken ct)
    {
        var convert = await currencies.ConverterAsync(f.CurrencyId, ct);
        var byId = rows.ToDictionary(r => r.BillId);
        var totals = new Dictionary<Guid, (decimal Debit, decimal Credit)>();
        foreach (var a in await bills.Query().IgnoreAutoIncludes().SelectMany(b => b.Adjustments).AsNoTracking().WithIdsAsync(byId.Keys, a => a.BillId, ct))
        {
            var bill = byId[a.BillId];
            var (discount, extra) = (In(a.Discount), In(a.Extra));
            var (debit, credit) = totals.GetValueOrDefault(a.AccountId);
            totals[a.AccountId] = bill.IsInput ? (debit + extra, credit + discount) : (debit + discount, credit + extra);

            decimal In(decimal amount) => convert(amount, a.CurrencyId, a.CurrencyRate == 0 ? 1 : a.CurrencyRate, bill.Date);
        }
        return [.. totals.Select(t => new SalesmanAdjustmentRow(t.Key, cards.GetValueOrDefault(t.Key)?.Code ?? "", StockReportService.NameOf(cards, t.Key), t.Value.Debit, t.Value.Credit))
            .OrderBy(r => r.Code, StringComparer.Ordinal)];
    }
}
