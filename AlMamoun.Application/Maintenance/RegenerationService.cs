using System.Globalization;
using AlMamoun.Application.Bills;
using AlMamoun.Application.Cheques;
using AlMamoun.Application.Closing;
using AlMamoun.Application.Currencies;
using AlMamoun.Application.Customers;
using AlMamoun.Application.JournalEntries;
using AlMamoun.Application.Materials;
using AlMamoun.Application.Payments;
using AlMamoun.Application.Reports;
using AlMamoun.Application.Vouchers;
using AlMamoun.Contracts.DTOs.Maintenance;
using AlMamoun.Contracts.DTOs.Materials;
using AlMamoun.Domain.Accounting.JournalEntries;
using AlMamoun.Domain.Accounting.Payments;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Cheques;
using AlMamoun.Domain.Inventory.Materials;
using AlMamoun.Domain.Inventory.Stores;
using AlMamoun.Domain.Settings;

namespace AlMamoun.Application.Maintenance;

/// <summary>
/// إعادة ترحيل الفواتير وتسعيرها وتوليد القيود. المصدر: prcBill_rePost و prcBill_rePrice و prcBill_reGenEntry و prcGenEntriesPrepare و prcReGenEntrys_Py
/// و prcNote_reGenEntry.
/// </summary>
public sealed class RegenerationService(
    IRepository<Bill> bills,
    IRepository<BillType> billTypes,
    IRepository<PaymentVoucher> vouchers,
    IRepository<Cheque> cheques,
    IRepository<ChequeType> chequeTypes,
    IRepository<JournalEntrySource> sources,
    IRepository<StoreTransfer> transfers,
    IRepository<Material> materials,
    IRepository<MaterialOutBalanceAveragePrice> periodPrices,
    IRepository<MaintenanceLog> logs,
    BillService billService,
    BillLetterCosts letterCosts,
    BillLoyalty loyalty,
    BillTerms billTerms,
    VoucherService voucherService,
    ChequeService chequeService,
    Ledger ledger,
    DocumentLock documentLock,
    MaterialSelector selector,
    CardScope scope,
    CurrencyService currencies,
    StockRebuilder stock,
    ReportLines reportLines,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : IRegenerationService
{
    private sealed record Document(Guid Id, Guid TypeId, int Number, DateTime Date);

    // ── المخزون ──────────────────────────────────────────────────────────────

    public Task<StockRebuildResult> CheckStockAsync(bool resetsUnmovedPrices = false, CancellationToken ct = default) => stock.CheckAsync(resetsUnmovedPrices, ct);

    public Task<StockRebuildResult> RebuildStockAsync(bool resetsUnmovedPrices = false, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var started = DateTime.Now;
            var result = await stock.ApplyAsync(resetsUnmovedPrices, ct);
            var log = MaintenanceLogs.Create(MaintenanceOperation.RebuildStock, started, currentUser.UserId);
            foreach (var d in result.Materials)
                log.Add(MaintenanceSeverity.Corrected, d.MaterialId, MaintenanceLogs.MaterialSource, string.Create(CultureInfo.InvariantCulture,
                    $"{d.Code}-{d.Name} qty {d.Quantity}:{d.StoredQuantity} avgPrice {d.AveragePrice}:{d.StoredAveragePrice}"));
            foreach (var s in result.Shortages)
                log.Add(MaintenanceSeverity.Problem, s.BillId, MaintenanceLogs.BillSource, string.Create(CultureInfo.InvariantCulture, $"Neg out Quantity:{s.Quantity} {s.MaterialName}"));
            await logs.AddAsync(log, ct);
            return result;
        }, ct);

    // ── القيود ───────────────────────────────────────────────────────────────

    public async Task<RegenerationResult> RegenerateBillEntriesAsync(DocumentSelection request, CancellationToken ct = default)
    {
        var (first, next, typeIds) = Range(request);
        // الأنماط التي لا تولّد قيداً آلياً يُعاد ما وُلّد منها يدوياً
        var documents = await (
            from b in bills.Query().Where(b => (first == null || b.Date >= first) && (next == null || b.Date < next))
            join t in billTypes.Query() on b.BillTypeId equals t.Id
            where !t.NoEntry && t.Group != BillTypeGroup.SalesOrder && t.Group != BillTypeGroup.PurchaseOrder && (typeIds == null || typeIds.Contains(t.Id))
                && (t.AutoEntry || sources.Query().Any(s => s.SourceId == b.Id && s.SourceType == JournalEntrySourceType.Bill))
            orderby b.Date, t.SortFlag, b.Number
            select new Document(b.Id, t.Id, b.Number, b.Date)).ToListAsync(ct);
        return await RegenerateAsync(documents, JournalEntrySourceType.Bill, async d =>
        {
            var bill = await bills.GetRequiredAsync(d.Id, ct);
            return await billService.ReplaceEntryAsync(bill, await billTypes.GetRequiredAsync(d.TypeId, ct), ct);
        }, ct);
    }

    public async Task<RegenerationResult> RegenerateVoucherEntriesAsync(DocumentSelection request, CancellationToken ct = default)
    {
        var (first, next, typeIds) = Range(request);
        // السند الذي لا حساب رئيسياً له قيده هو أسطره نفسها
        var documents = await vouchers.Query().Where(v => v.AccountId != Guid.Empty && (first == null || v.Date >= first) && (next == null || v.Date < next)
                && (typeIds == null || typeIds.Contains(v.TypeId)) && sources.Query().Any(s => s.SourceId == v.Id && s.SourceType == JournalEntrySourceType.PaymentVoucher))
            .OrderBy(v => v.TypeId).ThenBy(v => v.Number).Select(v => new Document(v.Id, v.TypeId, v.Number, v.Date)).ToListAsync(ct);
        return await RegenerateAsync(documents, JournalEntrySourceType.PaymentVoucher, d => voucherService.RegenerateAsync(d.Id, ct), ct);
    }

    public async Task<RegenerationResult> RegenerateChequeEntriesAsync(DocumentSelection request, CancellationToken ct = default)
    {
        var (first, next, typeIds) = Range(request);
        var documents = await cheques.Query().IgnoreAutoIncludes().Where(c => (first == null || c.Date >= first) && (next == null || c.Date < next)
                && (typeIds == null || typeIds.Contains(c.ChequeTypeId)) && sources.Query().Any(s => s.SourceId == c.Id && s.SourceType == JournalEntrySourceType.Cheque))
            .OrderBy(c => c.Date).ThenBy(c => c.Number).Select(c => new Document(c.Id, c.ChequeTypeId, c.Number, c.Date)).ToListAsync(ct);
        return await RegenerateAsync(documents, JournalEntrySourceType.Cheque, async d =>
        {
            var cheque = await cheques.GetRequiredAsync(d.Id, ct);
            return (await chequeService.ReissueAsync(cheque, await chequeTypes.GetRequiredAsync(d.TypeId, ct), ct)).Warnings;
        }, ct);
    }

    private static (DateTime? From, DateTime? Next, List<Guid>? TypeIds) Range(DocumentSelection request) =>
        (request.From?.Date, request.To?.Date.AddDays(1), request.TypeIds is { Count: > 0 } ids ? [.. ids] : null);

    /// <summary>كل مستند في عملية وحده. القيد الذي كان مرحّلاً يعود مرحّلاً، ولو كان نمطه لا يرحّل آلياً.</summary>
    private async Task<RegenerationResult> RegenerateAsync(
        List<Document> documents, JournalEntrySourceType sourceType, Func<Document, Task<IReadOnlyList<DomainWarning>>> regenerate, CancellationToken ct)
    {
        var started = DateTime.Now;
        var warnings = new List<DomainWarning>();
        var skipped = new List<SkippedDocument>();
        var typeNames = await TypeNamesAsync(ct);
        foreach (var d in documents)
            try
            {
                warnings.AddRange(await unitOfWork.ExecuteAsync(async () =>
                {
                    var wasPosted = (await ledger.GetByDocumentAsync(d.Id, ct, sourceType)).Exists(e => e.IsPosted);
                    var own = (await regenerate(d)).ToList();
                    await unitOfWork.SaveChangesAsync(ct);
                    if (wasPosted)
                        foreach (var entry in (await ledger.GetByDocumentAsync(d.Id, ct, sourceType)).Where(e => !e.IsPosted))
                            own.AddRange(await ledger.PostAsync(entry, ct));
                    return own;
                }, ct));
            }
            catch (DomainException e) when (e.Code is not ("Busy" or "DatabaseNotPrepared"))
            {
                skipped.Add(new SkippedDocument(d.Id, d.TypeId, typeNames.GetValueOrDefault(d.TypeId, ""), d.Number, d.Date, e.Message));
            }

        var count = documents.Count - skipped.Count;
        if (count > 0)
            await unitOfWork.ExecuteAsync(async () =>
            {
                await logs.AddAsync(MaintenanceLogs.Create(MaintenanceOperation.RegenerateEntries, started, currentUser.UserId, $"{sourceType}: {count}"), ct);
                return true;
            }, ct);
        return new RegenerationResult(count, skipped, Distinct(warnings));
    }

    internal static List<DomainWarning> Distinct(IEnumerable<DomainWarning> warnings) => [.. warnings.DistinctBy(w => (w.Code, w.Message))];

    private async Task<Dictionary<Guid, string>> TypeNamesAsync(CancellationToken ct)
    {
        var (documents, papers) = await reportLines.TypeNamesAsync(ct);
        foreach (var (id, name) in papers)
            documents[id] = name;
        return documents;
    }

    // ── التسعير ──────────────────────────────────────────────────────────────

    public Task<BillRepricingResult> RepriceBillsAsync(BillRepricingRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            if (request.TypeIds is not { Count: > 0 })
                throw new DomainException("BillTypes", Messages.BillTypesRequired);
            if (request.Percent <= 0)
                throw new DomainException("NotPositive", Messages.ValueNotPositive, nameof(request.Percent));
            var started = DateTime.Now;
            var types = await billTypes.LoadRequiredAsync(request.TypeIds, ct);
            foreach (var type in types.Values.Where(t => t.IsOrder))
                BillService.EnsureOrdinary(type);

            var cards = await (await selector.SelectAsync(new MaterialFilter { GroupId = request.GroupId, MaterialIds = request.MaterialId is { } materialId ? [materialId] : null }, ct))
                .AsNoTracking().ToDictionaryAsync(m => m.Id, ct);
            var selected = await SelectAsync(request, ct);
            var storeIds = request.StoreId is { } storeId ? await scope.OfStoreAsync(storeId, ct) : null;
            var prices = await PricesAsync(request, cards, selected, types, i => storeIds is null || storeIds.Contains(i), ct);

            // المناقلة فاتورتان بسعر واحد
            var ids = prices.Keys.ToList();
            foreach (var pair in await transfers.Query().Where(t => ids.Contains(t.OutBillId) || ids.Contains(t.InBillId)).ToListAsync(ct))
            {
                var (source, other) = prices.ContainsKey(pair.OutBillId) ? (pair.OutBillId, pair.InBillId) : (pair.InBillId, pair.OutBillId);
                var otherBill = selected.GetValueOrDefault(other) ?? await bills.GetRequiredAsync(other, ct);
                selected[other] = otherBill;
                types.TryAdd(otherBill.BillTypeId, await billTypes.GetRequiredAsync(otherBill.BillTypeId, ct));
                var byNumber = selected[source].Items.Where(i => prices[source].ContainsKey(i.Id)).ToDictionary(i => i.Number, i => prices[source][i.Id]);
                prices[other] = otherBill.Items.Where(i => byNumber.ContainsKey(i.Number)).ToDictionary(i => i.Id, i => byNumber[i.Number]);
            }

            var allCards = await materials.LoadRequiredAsync(prices.Keys.SelectMany(id => selected[id].Items).Select(i => i.MaterialId), ct);
            var typeNames = await TypeNamesAsync(ct);
            var skipped = new List<SkippedDocument>();
            var changed = new List<Bill>();
            var rules = new Bill.RepricingRules(request.KeepsDiscountAmounts, request.ClearsDiscounts, request.ClearsExtras);
            foreach (var bill in prices.Keys.Select(id => selected[id]).OrderBy(b => b.Date).ThenBy(b => b.Number))
            {
                var type = types[bill.BillTypeId];
                try
                {
                    await documentLock.EnsureOpenAsync(bill.Date, type, ct);
                    await billService.EnsureNotGeneratedAsync(bill.Id, ct);
                    // إضافات الأقلام فيها حصص من كلف الاعتماد
                    if (await letterCosts.IsLinkedAsync(bill.Id, ct))
                        throw new DomainException("LetterOfCreditBill", Messages.BillLinkedToLetterOfCredit, bill.Number);
                }
                catch (DomainException e)
                {
                    skipped.Add(new SkippedDocument(bill.Id, type.Id, typeNames.GetValueOrDefault(type.Id, ""), bill.Number, bill.Date, e.Message));
                    continue;
                }
                bill.ChangePrices(type, prices[bill.Id], rules, id => allCards[id]);
                await loyalty.FollowAsync(bill, type, ct);
                await billTerms.FollowAsync(bill, type, null, ct);
                changed.Add(bill);
            }

            await unitOfWork.SaveChangesAsync(ct);
            var rebuilt = await stock.ApplyAsync(resets: false, ct);
            await unitOfWork.SaveChangesAsync(ct);
            var warnings = await billService.InOrderAsync(changed.Select<Bill, Func<Task<IReadOnlyList<DomainWarning>>>>(b =>
                () => billService.RefreshEntryAsync(b, types[b.BillTypeId], ct)), ct);

            var log = MaintenanceLogs.Create(MaintenanceOperation.RepriceBills, started, currentUser.UserId, string.Create(CultureInfo.InvariantCulture,
                $"FromDate:{request.From:yyyy-MM-dd} ToDate:{request.To:yyyy-MM-dd} PriceType:{(request.UsesPeriodAverage ? "PeriodAverage" : request.PriceType)} Percent:{request.Percent}"));
            foreach (var bill in changed)
                log.Add(MaintenanceSeverity.Changed, bill.Id, MaintenanceLogs.BillSource, $"{typeNames.GetValueOrDefault(bill.BillTypeId)}:{bill.Number}");
            await logs.AddAsync(log, ct);
            return new BillRepricingResult(changed.Count, changed.Sum(b => prices[b.Id].Count), rebuilt, skipped, Distinct(warnings));
        }, ct);

    private async Task<Dictionary<Guid, Bill>> SelectAsync(BillRepricingRequest r, CancellationToken ct)
    {
        var (first, next, typeIds) = Range(r);
        var query = bills.Query().Where(b => typeIds!.Contains(b.BillTypeId) && (first == null || b.Date >= first) && (next == null || b.Date < next)
            && (r.SalesmanNumber == null || b.SalesmanNumber == r.SalesmanNumber) && (r.VendorNumber == null || b.VendorNumber == r.VendorNumber));
        if (r.CostCenterId is { } costCenterId)
        {
            var costCenterIds = await scope.OfCostCenterAsync(costCenterId, ct);
            query = query.Where(b => costCenterIds.Contains(b.CostCenterId));
        }
        return await query.ToDictionaryAsync(b => b.Id, ct);
    }

    /// <summary>السعر الجديد لكل قلم بوحدته، بالعملة الأساسية ودون ضريبة.</summary>
    private async Task<Dictionary<Guid, Dictionary<Guid, decimal>>> PricesAsync(
        BillRepricingRequest r, Dictionary<Guid, Material> cards, Dictionary<Guid, Bill> selected, Dictionary<Guid, BillType> types, Func<Guid, bool> isInStore, CancellationToken ct)
    {
        var usesCost = !r.UsesPeriodAverage && r.PriceType == MaterialPriceType.Cost;
        var costs = usesCost ? await stock.LoadCostsAsync(cards, ct) : [];
        var cardIds = cards.Keys.ToList();
        var periods = (r.UsesPeriodAverage ? await periodPrices.Query().AsNoTracking().Where(p => cardIds.Contains(p.MaterialId)).ToListAsync(ct) : []).ToLookup(p => p.MaterialId);
        var rates = new Dictionary<(Guid, DateTime), decimal>();
        var result = new Dictionary<Guid, Dictionary<Guid, decimal>>();
        foreach (var bill in selected.Values)
        {
            var type = types[bill.BillTypeId];
            var prices = new Dictionary<Guid, decimal>();
            foreach (var item in bill.Items.Where(i => i.Quantity > 0 && cards.ContainsKey(i.MaterialId) && isInStore(bill.StoreOf(i))))
            {
                var price = await PriceOfAsync(bill, item, type, cards[item.MaterialId]) * r.Percent / 100;
                if (price != 0 || r.AllowsZeroPrices)
                    prices[item.Id] = price;
            }
            if (prices.Count > 0)
                result[bill.Id] = prices;
        }
        return result;

        async Task<decimal> PriceOfAsync(Bill bill, BillItem item, BillType type, Material card)
        {
            if (usesCost)
                return costs.GetValueOrDefault(item.Id, card.AveragePrice) * item.UnitFactor(card);
            if (r.UsesPeriodAverage)
                return (periods[card.Id].FirstOrDefault(p => p.StartDate <= bill.Date && p.EndDate >= bill.Date.Date)?.Price ?? 0) * item.UnitFactor(card);
            var price = r.PriceType == MaterialPriceType.LastPrice ? card.LastPrice * item.UnitFactor(card)
                : card.HasVariableFactor(item.Unit) ? card.SellingPrice(r.PriceType, MaterialUnit.First) * item.UnitFactor(card) : card.SellingPrice(r.PriceType, item.Unit);
            // سعر البطاقة بعملتها اليوم، والفاتورة بسعر العملة في يومها
            if (card.CurrencyRate != 0 && card.CurrencyRate != 1)
                price *= await RateAsync(card.CurrencyId, bill.Date) / card.CurrencyRate;
            return type.VatSystem == VatSystem.Included ? price / (1 + item.VatRatio / 100) : price;
        }

        async Task<decimal> RateAsync(Guid currencyId, DateTime date) =>
            rates.TryGetValue((currencyId, date), out var known) ? known : rates[(currencyId, date)] = (await currencies.ResolveAsync(currencyId, null, date, ct)).Rate;
    }
}
