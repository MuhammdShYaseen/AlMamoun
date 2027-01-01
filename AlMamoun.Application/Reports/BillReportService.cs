using AlMamoun.Application.Bills;
using AlMamoun.Application.Currencies;
using AlMamoun.Application.JournalEntries;
using AlMamoun.Application.Offers;
using AlMamoun.Application.Security;
using AlMamoun.Contracts.DTOs.Bills;
using AlMamoun.Contracts.DTOs.Reports;
using AlMamoun.Domain.Accounting.JournalEntries;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Billing.LettersOfCredit;
using AlMamoun.Domain.FixedAssets.Assets;
using AlMamoun.Domain.Inventory.Materials;
using AlMamoun.Domain.Offers;

namespace AlMamoun.Application.Reports;

/// <summary>
/// ضريبة الفواتير والسندات والهدايا ومطابقة القيود. المصدر: repCalcBillsTotalVAT و repEntryTax و repBonusMove و repDailyTurnOver و repRelatedBills
/// و repBillEntriesMoveByPrice و repBillEntriesMoveByPrice2.
/// </summary>
public sealed class BillReportService(
    IRepository<Bill> bills,
    IRepository<BillType> billTypes,
    IRepository<BillRelation> relations,
    IRepository<LetterOfCreditBill> letterBills,
    IRepository<MaterialAccounts> materialAccounts,
    IRepository<ContractBillItem> contractItems,
    IRepository<Asset> assets,
    IRepository<JournalEntry> entries,
    IRepository<JournalEntrySource> sources,
    DocumentAccess documents,
    StockLines stockLines,
    StockNames names,
    StockPrices stockPrices,
    EntryLines entryLines,
    ReportLines reportLines,
    AccountTrees trees,
    CardScope scope,
    CurrencyService currencies,
    BillOffers offers,
    Ledger ledger,
    ILetterOfCreditService letters) : IBillReportService
{
    private const int Chunk = 1000;
    /// <summary>فرق التقريب في القيد. ما دونه تطابق.</summary>
    private const decimal Rounding = 0.01m;

    // ── الضريبة ──────────────────────────────────────────────────────────────

    public async Task<VatReport> GetVatAsync(VatFilter f, CancellationToken ct = default)
    {
        var (from, to) = StockLines.PeriodOf(f);
        var types = await billTypes.Query().AsNoTracking().ToDictionaryAsync(t => t.Id, ct);
        var hasTypes = f.BillTypeIds is { Count: > 0 };
        var lines = (await stockLines.LoadAsync(f, from, to, ct, by: f.By)).Lines
            .FindAll(l => (hasTypes || l.Group == BillTypeGroup.Standard) && (l.Vat != 0 ? f.IncludeTaxed : f.IncludeUntaxed));
        var typeNames = await names.LoadAsync(StockDimension.BillType, ct);
        var centers = await names.LoadAsync(StockDimension.CostCenter, ct);
        var rows = MaterialMoveReportService.InOrder(lines).GroupBy(l => l.BillId).Select(g =>
        {
            var l = g.First();
            return new VatBillRow(l.BillId, l.BillNumber, l.TypeId, StockReportService.NameOf(typeNames, l.TypeId), l.Date, l.IsInput, l.CustomerId, l.CustomerName, l.CostCenterId,
                StockReportService.NameOf(centers, l.CostCenterId), l.SalesmanNumber, l.VendorNumber, l.BillNotes, Sum(g));
        }).ToList();

        List<VatGroupRow> groups = [];
        if (f.By is { Count: > 0 })
        {
            var keys = await names.KeysAsync(f.By, false, ct);
            groups = [.. keys.InOrder(lines.GroupBy(l => keys.Of(l).Single(), StockKeys.Comparer.Instance), g => g.Key)
                .Select(g => new VatGroupRow(g.Key, Sum(g.Where(l => l.IsInput)), Sum(g.Where(l => !l.IsInput))))];
        }
        return new VatReport(rows, groups, Sum(lines.Where(l => l.IsInput)), Sum(lines.Where(l => !l.IsInput)));

        VatTotals Sum(IEnumerable<StockLine> selected)
        {
            var all = selected.ToList();
            return new VatTotals(all.Sum(l => l.Value), all.Sum(l => l.Discount), all.Sum(l => l.Extra), all.Sum(l => l.Vat), all.Where(l => l.Vat != 0).Sum(l =>
                l.Value - (types[l.TypeId].TaxBeforeDiscount ? 0 : l.Discount) + (types[l.TypeId].TaxBeforeExtra ? 0 : l.Extra)));
        }
    }

    public async Task<VoucherTaxReport> GetVoucherTaxAsync(EntryReportFilter f, Guid? accountId = null, CancellationToken ct = default)
    {
        var selected = await entryLines.SelectAsync(f, ct);
        var taxed = selected.Where(r => r.Line.ParentVatLineId != Guid.Empty);
        if (f.From is { } from)
            taxed = taxed.Where(r => r.Line.Date >= from);
        if (f.To is { } to)
        {
            var end = EntryLines.NextDay(to);
            taxed = taxed.Where(r => r.Line.Date < end);
        }
        var convert = await currencies.ConverterAsync(f.CurrencyId, ct);
        var taxes = (await taxed.Select(r => r.Line).ToListAsync(ct)).ToLookup(l => l.ParentVatLineId);
        var accountIds = accountId is { } id && id != Guid.Empty ? (await scope.OfAccountAsync(id, ct)).ConvertAll(a => a.Id) : null;
        var nets = new List<EntryRow>();
        foreach (var ids in taxes.Select(g => g.Key).Chunk(Chunk))
            nets.AddRange(await selected.Where(r => ids.Contains(r.Line.Id)).ToListAsync(ct));
        nets = [.. nets.Where(r => accountIds is null || accountIds.Contains(r.Line.AccountId)).OrderBy(r => r.Line.Date).ThenBy(r => r.EntryNumber).ThenBy(r => r.Line.Number)];
        var rows = (await reportLines.BuildAsync(nets, await trees.LoadAsync(ct), convert, ct)).ConvertAll(l => new VoucherTaxRow(l, l.Debit - l.Credit,
            taxes[l.LineId].Sum(t => convert(t.Debit - t.Credit, t.CurrencyId, t.CurrencyRate == 0 ? 1 : t.CurrencyRate, t.Date))));
        return new VoucherTaxReport(rows, rows.Sum(r => r.Amount), rows.Sum(r => r.Tax));
    }

    // ── الهدايا ──────────────────────────────────────────────────────────────

    public async Task<BonusReport> GetBonusesAsync(BonusFilter f, CancellationToken ct = default)
    {
        var (from, to) = StockLines.PeriodOf(f);
        var lines = MaterialMoveReportService.InOrder((await stockLines.LoadAsync(f, from, to, ct, by: f.By)).Lines.Where(l => l.Bonus != 0)).ToList();
        var price = await PriceAsync(f.Pricing, f, f.Method, to, ct);
        var loaded = await MaterialMoveReportService.NamesAsync(names, ct);
        var rows = lines.ConvertAll(l => new BonusRow(MaterialMoveReportService.ToRow(l, f.Unit, loaded), price(l) * StockLines.FactorOf(f.Unit, l)));

        List<BonusGroupRow> groups = [];
        if (f.By is { Count: > 0 })
        {
            var keys = await names.KeysAsync(f.By, f.RollUp, ct);
            groups = [.. keys.InOrder(lines.SelectMany(l => keys.Of(l).Select(k => (Key: k, Line: l))).GroupBy(x => x.Key, x => x.Line, StockKeys.Comparer.Instance), g => g.Key)
                .Select(g => new BonusGroupRow(g.Key, keys.UnitName(f.Unit, g.First()), g.Sum(l => Given(l) / StockLines.FactorOf(f.Unit, l)), g.Sum(l => Given(l) * price(l))))];
        }
        return new BonusReport(rows, groups, rows.Where(r => !r.Line.IsInput).Sum(r => r.Value), rows.Where(r => r.Line.IsInput).Sum(r => r.Value));

        static decimal Given(StockLine l) => l.IsInput ? -l.Bonus : l.Bonus;
    }

    /// <summary>سعر الوحدة الأولى لأي قلم.</summary>
    private async Task<Func<StockLine, decimal>> PriceAsync(LinePricing pricing, StockReportFilter f, InventoryPriceMethod method, DateTime to, CancellationToken ct)
    {
        switch (pricing)
        {
            case LinePricing.CostAtBill:
                return l => l.UnitCost;
            case LinePricing.BillPrice:
                return l => l.Quantity == 0 ? l.BasePrice : (l.Value - l.Discount + l.Extra) / l.Quantity;
            default:
                var price = await stockPrices.LoadAsync(f, method, to, ct);
                return l => price(l.Card.Id, l.StoreId);
        }
    }

    // ── الاعتمادات والفواتير المرتبطة ────────────────────────────────────────

    public async Task<LetterCostReport> GetLetterCostsAsync(StockReportFilter f, CancellationToken ct = default)
    {
        var (from, to) = StockLines.PeriodOf(f);
        var linked = (await letterBills.Query().Select(l => l.BillId).ToListAsync(ct)).ToHashSet();
        var lines = linked.Count == 0 ? [] : MaterialMoveReportService.InOrder((await stockLines.LoadAsync(f, from, to, ct)).Lines.Where(l => l.SeesPrices && linked.Contains(l.BillId)));
        var typeNames = await names.LoadAsync(StockDimension.BillType, ct);
        var rows = new List<LetterCostRow>();
        foreach (var l in lines.DistinctBy(l => l.BillId))
            rows.Add(new LetterCostRow(l.Date, l.TypeId, StockReportService.NameOf(typeNames, l.TypeId), l.CustomerId, l.CustomerName, await letters.GetBillAsync(l.BillId, ct)));
        return new LetterCostReport(rows, [.. rows.SelectMany(r => r.Details.Costs).GroupBy(c => c.FieldId).Select(g => new LetterCostTotal(g.Key, g.First().FieldName, g.Sum(c => c.Value)))]);
    }

    public async Task<IReadOnlyList<RelatedBillsRow>> GetRelatedAsync(RelatedBillsFilter f, CancellationToken ct = default)
    {
        var query = (await documents.VisibleAsync(bills.Query(), ct)).AsNoTracking().IgnoreAutoIncludes().Where(b => relations.Query().Any(r => r.BillId == b.Id || r.RelatedBillId == b.Id));
        if (f.BillTypeId is { } typeId)
            query = query.Where(b => b.BillTypeId == typeId);
        if (f.Number is { } number)
            query = query.Where(b => b.Number == number);
        if (f.BranchId is { } branchId)
            query = query.Where(b => b.BranchId == branchId);
        if (f.NotesContain is { Length: > 0 } wanted)
            query = query.Where(b => b.Notes.Contains(wanted));
        if (f.From is { } from)
            query = query.Where(b => b.Date >= from);
        if (f.To is { } to)
        {
            var end = EntryLines.NextDay(to);
            query = query.Where(b => b.Date < end);
        }
        var found = await query.OrderBy(b => b.Date).ThenBy(b => b.Number).Select(BillService.ToSummary).ToListAsync(ct);
        var links = (await relations.Query().Select(r => new { r.BillId, r.RelatedBillId }).ToListAsync(ct))
            .SelectMany(r => new[] { (From: r.BillId, To: r.RelatedBillId), (From: r.RelatedBillId, To: r.BillId) }).Distinct().ToLookup(r => r.From, r => r.To);
        var all = found.ToDictionary(b => b.Id);
        foreach (var ids in found.SelectMany(b => links[b.Id]).Where(id => !all.ContainsKey(id)).Distinct().ToList().Chunk(Chunk))
            foreach (var bill in await (await documents.VisibleAsync(bills.Query(), ct)).AsNoTracking().IgnoreAutoIncludes().Where(b => ids.Contains(b.Id)).Select(BillService.ToSummary).ToListAsync(ct))
                all[bill.Id] = bill;
        foreach (var id in await documents.WithoutPricesAsync(all.Keys, ct))
            all[id] = all[id] with { Total = 0, TotalDiscount = 0, TotalExtra = 0, Vat = 0 };
        var typeNames = await names.LoadAsync(StockDimension.BillType, ct);
        return found.ConvertAll(b => new RelatedBillsRow(all[b.Id], StockReportService.NameOf(typeNames, b.BillTypeId),
            [.. links[b.Id].Where(all.ContainsKey).Select(id => all[id]).OrderBy(r => r.Date).ThenBy(r => r.Number)
                .Select(r => new RelatedBillRow(r, StockReportService.NameOf(typeNames, r.BillTypeId)))]));
    }

    // ── مطابقة القيود ────────────────────────────────────────────────────────

    /// <summary>الأصل يعرف سطر القلم من اسم مادته في البيان. هنا من ربط السطر بالقلم، فلا يتأثر بتعديل الاسم.</summary>
    public async Task<IReadOnlyList<BillEntryCheckRow>> CheckEntriesAsync(BillEntryCheckFilter f, CancellationToken ct = default)
    {
        var (from, to) = StockLines.PeriodOf(f);
        var types = await billTypes.Query().AsNoTracking().ToDictionaryAsync(t => t.Id, ct);
        var data = await stockLines.LoadAsync(f, from, to, ct);
        var groups = MaterialMoveReportService.InOrder(data.Lines.Where(l => l.SeesPrices && types[l.TypeId].Records(f.Account))).GroupBy(l => l.BillId).ToList();
        var pricing = f.Pricing ?? (f.Account == CheckedAccount.Material ? LinePricing.BillPrice : LinePricing.CostAtBill);
        var price = await PriceAsync(pricing, f, f.Method, to, ct);
        var accountOf = await AccountsAsync(f.Account, groups, data.Cards, types, ct);
        var entered = await EnteredAsync(groups.ConvertAll(g => g.Key), f.CurrencyId, ct);
        var tree = await trees.LoadAsync(ct);
        var typeNames = await names.LoadAsync(StockDimension.BillType, ct);

        var result = new List<BillEntryCheckRow>();
        foreach (var g in groups)
        {
            var (first, type) = (g.First(), types[g.First().TypeId]);
            var isDetailed = !type.ShortEntry;
            // جهة سطر الحساب المطلوب. ما على الجهة الأخرى من الحساب نفسه حسم أو غيره
            var side = f.Account == CheckedAccount.Material ? type.Direction : -type.Direction;
            var own = entered[g.Key].ToList();
            // القيد قد يجمع أقلام المادة الواحدة على أحدها، فالمطابقة لكل مادة لا لكل قلم
            var items = g.GroupBy(l => (l.Card, Unit: StockReportService.LineUnit(f.Unit, l), AccountId: accountOf(l))).Select(x =>
            {
                var quantity = x.Sum(l => QuantityOf(l, type) / StockLines.FactorOf(f.Unit, l));
                // القيد يسجل القيمة قبل الحسم، والحسم على حسابه
                var expected = x.Sum(l => QuantityOf(l, type) * (pricing == LinePricing.BillPrice ? l.BasePrice : price(l)));
                var ids = x.Select(l => l.Item!.Id).ToHashSet();
                return new BillEntryCheckItem(x.Key.Card.Id, x.Key.Card.Code, StockKeys.NameOf(x.Key.Card), x.Key.Unit, x.Key.AccountId, tree.NameOf(x.Key.AccountId), quantity,
                    quantity == 0 ? 0 : expected / quantity, expected,
                    isDetailed ? own.Where(e => ids.Contains(e.ItemId) && e.AccountId == x.Key.AccountId && e.Amount * side > 0).Sum(e => e.Amount * side) : null);
            }).Where(i => i.Quantity != 0).ToList();
            if (items.Count == 0)
                continue;
            var accountIds = items.Select(i => i.AccountId).ToHashSet();
            var row = new BillEntryCheckRow(g.Key, first.BillNumber, first.TypeId, StockReportService.NameOf(typeNames, first.TypeId), first.Date, own.Count > 0, isDetailed,
                items.Sum(i => i.Expected), isDetailed ? items.Sum(i => i.Entered ?? 0) : own.Where(e => accountIds.Contains(e.AccountId) && e.Amount * side > 0).Sum(e => e.Amount * side), items);
            if (!f.OnlyDifferent || Math.Abs(row.Difference) > Rounding || items.Exists(i => Math.Abs(i.Difference ?? 0) > Rounding))
                result.Add(row);
        }
        return result;

        decimal QuantityOf(StockLine l, BillType type) => f.Account == CheckedAccount.Bonus ? l.Bonus : l.Quantity + (type.ConsideredGiftsOfSales ? l.Bonus : 0);
    }

    /// <summary>الحساب الذي يُسجّل عليه كل قلم، بالقواعد نفسها التي تولّد القيد.</summary>
    private async Task<Func<StockLine, Guid>> AccountsAsync(
        CheckedAccount account, List<IGrouping<Guid, StockLine>> groups, IReadOnlyDictionary<Guid, Material> cards, Dictionary<Guid, BillType> types, CancellationToken ct)
    {
        var special = (await materialAccounts.Query().AsNoTracking().Where(a => a.Type != MaterialAccountsOwner.Computed).ToListAsync(ct)).DistinctBy(a => (a.BillTypeId, a.ObjectId)).ToDictionary(a => (a.BillTypeId, a.ObjectId));
        var assetAccounts = (await assets.Query().Select(a => new { a.ParentId, a.AccountId }).ToListAsync(ct)).DistinctBy(a => a.ParentId).ToDictionary(a => a.ParentId, a => a.AccountId);
        var inContracts = (await contractItems.Query().Select(c => c.BillItemId).ToListAsync(ct)).ToHashSet();
        var heads = new Dictionary<Guid, Bill>();
        foreach (var ids in groups.Select(g => g.Key).Chunk(Chunk))
            foreach (var bill in await bills.Query().IgnoreAutoIncludes().AsNoTracking().Where(b => ids.Contains(b.Id)).ToListAsync(ct))
                heads[bill.Id] = bill;
        var ofOffers = new Dictionary<Guid, BillItemOffer>();
        foreach (var g in groups.Where(g => g.Any(l => l.Item!.SpecialOfferId != Guid.Empty || inContracts.Contains(l.Item.Id))))
            foreach (var (itemId, offer) in await offers.GetAccountsAsync(await bills.GetRequiredAsync(g.Key, ct), ct))
                ofOffers[itemId] = offer;

        var generator = new BillEntryGenerator(id => cards[id], (typeId, id) => special.GetValueOrDefault((typeId, id)), (await ledger.LoadAsync([], [], [], ct)).Distribution,
            id => cards[id].Type == MaterialType.Asset ? assetAccounts.GetValueOrDefault(id) : Guid.Empty, i => ofOffers.GetValueOrDefault(i.Id));
        return l => generator.AccountOf(account, l.Item!, heads[l.BillId], types[l.TypeId]);
    }

    /// <summary>أسطر قيود الفواتير بعملة التقرير، مدين ناقص دائن.</summary>
    private async Task<ILookup<Guid, (Guid ItemId, Guid AccountId, decimal Amount)>> EnteredAsync(List<Guid> billIds, Guid? currencyId, CancellationToken ct)
    {
        var convert = await currencies.ConverterAsync(currencyId, ct);
        var result = new List<(Guid BillId, (Guid, Guid, decimal) Line)>();
        foreach (var ids in billIds.Chunk(Chunk))
            result.AddRange((await (
                from s in sources.Query()
                join e in entries.Query().IgnoreAutoIncludes() on s.JournalEntryId equals e.Id
                from l in e.Lines
                where s.SourceType == JournalEntrySourceType.Bill && ids.Contains(s.SourceId)
                select new { s.SourceId, l.BillItemId, l.AccountId, l.Debit, l.Credit, l.CurrencyId, l.CurrencyRate, l.Date }).ToListAsync(ct))
                .Select(l => (l.SourceId, (l.BillItemId, l.AccountId, convert(l.Debit - l.Credit, l.CurrencyId, l.CurrencyRate == 0 ? 1 : l.CurrencyRate, l.Date)))));
        return result.ToLookup(r => r.BillId, r => r.Line);
    }
}
