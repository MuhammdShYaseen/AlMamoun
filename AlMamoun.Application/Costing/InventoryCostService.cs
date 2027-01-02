using AlMamoun.Application.Bills;
using AlMamoun.Application.Currencies;
using AlMamoun.Application.Materials;
using AlMamoun.Application.Security;
using AlMamoun.Contracts.DTOs.Costing;
using AlMamoun.Contracts.DTOs.Materials;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Inventory.Costing;
using AlMamoun.Domain.Inventory.Materials;
using AlMamoun.Domain.Inventory.Stores;
using AlMamoun.Kernel.Rules;

namespace AlMamoun.Application.Costing;

/// <summary>
/// تقييم المخزون بكل طرق التسعير، وكلفة الإخراج. المصدر: prcCallPricesProcs2 و prcGetAvgPrice و prcGetLastPrice و prcGetMaxPrice
/// و prcGetLastPriceNewEquation
/// و prcGetFirstInFirstOutPrise و repFirstInFirstOut و prcMatHistoricalCost.
/// </summary>
public sealed class InventoryCostService(
    IRepository<Material> materials,
    IRepository<MaterialOutBalanceAveragePrice> periodPrices,
    IRepository<Store> stores,
    IRepository<Bill> bills,
    IRepository<BillType> types,
    IRepository<StoreTransfer> transfers,
    StockMovements stockMovements,
    CardAccess access,
    StockAccess stock,
    MaterialSelector selector,
    CardScope scope,
    CurrencyService currencies,
    BillService billService,
    IUnitOfWork unitOfWork) : IInventoryCostService
{
    // ── التقييم ──────────────────────────────────────────────────────────────

    public async Task<InventoryValuation> GetValuationAsync(InventoryValuationFilter filter, CancellationToken ct = default)
    {
        await stock.EnsureBalanceAsync(ct);
        return await ValueAsync(filter, ct);
    }

    /// <summary>للتقارير التي تأخذ الأسعار وحدها: لا يلزمها أن يرى المستخدم الأرصدة، وتبقى الأسعار حسب صلاحياته.</summary>
    /// <param name="known">حركات المواد نفسها حتى يوم لا يسبق filter.To، إذا قُرئت من قبل.</param>
    internal async Task<InventoryValuation> ValueAsync(InventoryValuationFilter filter, CancellationToken ct, ILookup<Guid, StockMovement>? known = null)
    {
        var to = filter.To ?? DateTime.Today;
        var cards = await SelectAsync(filter.MaterialId, filter.GroupId, filter.ConditionId, ct, visibleOnly: true);
        var rights = await stock.LoadAsync(ct);
        var seesStore = await access.TreeAsync(PermissionSubject.Store, PermissionOperation.Browse, ct);
        var movements = known ?? await stockMovements.LoadAsync(cards, filter.From, to, ct);
        var end = to.Date.AddDays(1);
        var storeIds = filter.StoreId is { } storeId ? await scope.OfStoreAsync(storeId, ct) : null;
        var costCenterIds = filter.CostCenterId is { } costCenterId ? await scope.OfCostCenterAsync(costCenterId, ct) : null;
        var periods = filter.Method == InventoryPriceMethod.PeriodAverage
            ? await periodPrices.Query().AsNoTracking().Where(p => p.StartDate <= to.Date && p.EndDate >= to.Date)
                .ToDictionaryAsync(p => p.MaterialId, p => p.Price, ct)
            : [];
        var names = filter.ByStore
            ? await stores.Query().Select(s => new { s.Id, s.Name, s.LatinName }).ToDictionaryAsync(s => s.Id, s => LocalName.Of(s.Name, s.LatinName), ct)
            : [];
        var (currencyId, rate) = await currencies.ResolveAsync(filter.CurrencyId, null, to, ct);

        var rates = new Dictionary<(Guid, DateTime), decimal>();
        var rows = new List<InventoryValuationRow>();
        foreach (var card in cards.Values.OrderBy(m => m.Code))
        {
            var all = movements[card.Id].Where(rights.SeesBranch).Where(m => known is null || m.Date < end)
                .Where(m => costCenterIds is null || costCenterIds.Contains(m.CostCenterId))
                .Where(m => filter.BillTypeIds is not { Count: > 0 } typeIds || typeIds.Contains(m.BillTypeId)).ToList();
            var inStores = all.FindAll(m => (storeIds is null || storeIds.Contains(m.StoreId)) && seesStore(m.StoreId));
            if (!filter.ByStore)
                await AddRowAsync(card, null, all, inStores);
            else
                foreach (var store in inStores.GroupBy(m => m.StoreId).OrderBy(g => names.GetValueOrDefault(g.Key)))
                    await AddRowAsync(card, store.Key, filter.CostPerStore ? [.. store.Select(m => m.AsReceived())] : all, [.. store]);
        }
        return new InventoryValuation(currencyId, rate, rows);

        async Task<decimal> RateAsync(Guid currency, DateTime date) =>
            rates.TryGetValue((currency, date), out var known) ? known : rates[(currency, date)] = (await currencies.ResolveAsync(currency, null, date, ct)).Rate;

        async Task AddRowAsync(Material card, Guid? store, List<StockMovement> costed, List<StockMovement> counted)
        {
            var quantity = counted.Sum(m => m.Direction * m.Moved);
            costed = rights.Priced(costed);
            if (Math.Abs(quantity) <= Tolerance.Quantity && !filter.IncludeEmpty)
                return;
            var priced = costed.Where(m => m.AffectsLastPrice && m.UnitPrice != 0).OrderBy(m => m.Date).ThenBy(m => m.SortFlag)
                .ThenBy(m => m.BillNumber).ThenBy(m => m.ItemNumber).ToList();
            var last = priced.LastOrDefault();
            var (average, fifo) = (rights.AverageOf(card, AverageCost.Of(costed)), FifoCost.OfRemaining(costed));
            var (lastPrice, lastNet) = (rights.LastPriceOf(card, last?.UnitPrice ?? 0), last is null ? 0 : rights.LastPriceOf(card, last.UnitPrice - last.UnitDiscount + last.UnitExtra));
            var lastRate = last is null || filter.CurrencyId is null ? rate : await RateAsync(currencyId, last.Date);
            var max = priced.Where(m => m.IsInput).Select(m => m.UnitPrice).DefaultIfEmpty().Max();
            var price = filter.Method switch
            {
                InventoryPriceMethod.Average => average / rate,
                InventoryPriceMethod.Fifo => fifo / rate,
                InventoryPriceMethod.LastPrice => lastPrice / lastRate,
                InventoryPriceMethod.LastPriceNet => lastNet / lastRate,
                InventoryPriceMethod.MaxPrice => max / rate,
                InventoryPriceMethod.PeriodAverage => rights.AverageOf(card, periods.GetValueOrDefault(card.Id)) / rate,
                InventoryPriceMethod.PurchaseAverage => rights.AverageOf(card, AverageCost.OfPurchases(costed)) / rate,
                InventoryPriceMethod.LastPriceAtCurrentRate => last is null
                    ? 0
                    : lastPrice / await RateAsync(card.CurrencyId, last.Date) * await RateAsync(card.CurrencyId, to) / rate,
                _ => card.SellingPrice(Enum.Parse<MaterialPriceType>(filter.Method.ToString()), MaterialUnit.First) / rate
            };
            rows.Add(new InventoryValuationRow(card.Id, card.Code, LocalName.Of(card.Name, card.LatinName), card.Unit1, store,
                store is { } id ? names.GetValueOrDefault(id, "") : null, quantity, average / rate, fifo / rate, lastPrice / lastRate, lastNet / lastRate,
                last?.Date, max / rate, price));
        }
    }

    public async Task<HistoricalCost> GetHistoricalCostAsync(Guid materialId, int days = 30, CancellationToken ct = default)
    {
        var card = await materials.GetRequiredAsync(materialId, ct);
        await access.EnsureMaterialAsync(card, PermissionOperation.Browse, ct);
        var rights = await stock.LoadAsync(ct);
        var movements = await stockMovements.LoadAsync(new Dictionary<Guid, Material> { [materialId] = card }, null, DateTime.Today, ct);
        var (price, isOutOfRange) = AverageCost.Historical(rights.Priced(movements[materialId]), DateTime.Today.AddDays(-Math.Max(days, 0)));
        return new HistoricalCost(rights.AverageOf(card, price), isOutOfRange);
    }

    // ── كلفة الإخراج ─────────────────────────────────────────────────────────

    public async Task<IReadOnlyList<StockIssueRow>> GetIssuesAsync(StockIssueFilter filter, CancellationToken ct = default)
    {
        var cards = await SelectAsync(filter.MaterialId, filter.GroupId, filter.ConditionId, ct, visibleOnly: true);
        var typeIds = filter.BillTypeIds is { Count: > 0 } given ? given : null;
        var storeIds = filter.StoreId is { } storeId ? await scope.OfStoreAsync(storeId, ct) : null;
        var rights = await stock.LoadAsync(ct);
        var names = await types.Query().Select(t => new { t.Id, t.Name, t.LatinName }).ToDictionaryAsync(t => t.Id, t => LocalName.Of(t.Name, t.LatinName), ct);
        return
        [
            .. from issue in await IssuesAsync(cards, filter.From ?? DateTime.MinValue, filter.To ?? DateTime.Today, ct)
               let m = issue.Movement
               where rights.CanBrowse(m) && (typeIds is null || typeIds.Contains(m.BillTypeId)) && (storeIds is null || storeIds.Contains(m.StoreId))
               orderby m.Date, m.SortFlag, m.BillNumber, m.ItemNumber
               let card = cards[m.MaterialId]
               let seesCost = rights.Bills.SeesPrices(m.BillTypeId, m.Security)
               select new StockIssueRow(m.BillId, m.BillNumber, m.BillTypeId, names[m.BillTypeId], m.Date, card.Id, card.Code,
                   LocalName.Of(card.Name, card.LatinName), m.StoreId, m.Moved, seesCost ? issue.UnitCost : 0, seesCost ? issue.TotalCost : 0, issue.Shortage)
        ];
    }

    public Task<RepriceIssuesResult> RepriceIssuesAsync(RepriceIssuesRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            if (request.Factor <= 0)
                throw new DomainException("NotPositive", Messages.ValueNotPositive, nameof(request.Factor));
            foreach (var type in (await types.LoadRequiredAsync(request.BillTypeIds, ct)).Values)
                type.EnsureCanReprice();
            var cards = await SelectAsync(request.MaterialId, request.GroupId, request.ConditionId, ct);
            var issues = (await IssuesAsync(cards, request.From, request.To, ct)).FindAll(i => request.BillTypeIds.Contains(i.Movement.BillTypeId));
            if (issues.Find(i => i.Shortage > Tolerance.Quantity) is { } missing)
                throw new DomainException("FifoShortage", Messages.FifoShortage, cards[missing.Movement.MaterialId], missing.Movement.BillNumber);

            var billIds = issues.Select(i => i.Movement.BillId).Distinct().ToList();
            var paired = await transfers.Query().Where(t => billIds.Contains(t.OutBillId)).ToDictionaryAsync(t => t.OutBillId, t => t.InBillId, ct);
            var loaded = await bills.LoadRequiredAsync(billIds.Concat(paired.Values), ct);
            var allTypes = await types.LoadRequiredAsync(loaded.Values.Select(b => b.BillTypeId), ct);
            var allCards = await materials.LoadRequiredAsync(loaded.Values.SelectMany(b => b.Items).Select(i => i.MaterialId), ct);
            var warnings = new List<DomainWarning>();
            foreach (var group in issues.GroupBy(i => i.Movement.BillId))
            {
                var costs = group.ToDictionary(i => i.Movement.ItemId, i => i.UnitCost);
                var bill = loaded[group.Key];
                await RepriceAsync(bill, costs);
                // المستودع المستلم يأخذ السعر نفسه
                if (paired.TryGetValue(bill.Id, out var inBillId))
                    await RepriceAsync(loaded[inBillId], loaded[inBillId].Items
                        .Join(bill.Items.Where(i => costs.ContainsKey(i.Id)), i => i.Number, o => o.Number, (i, o) => (i.Id, Cost: costs[o.Id]))
                        .ToDictionary(x => x.Id, x => x.Cost));
            }
            return new RepriceIssuesResult(loaded.Count, issues.Count, warnings);

            async Task RepriceAsync(Bill bill, Dictionary<Guid, decimal> costs)
            {
                var type = allTypes[bill.BillTypeId];
                bill.Reprice(type, costs, request.Factor, id => allCards[id]);
                warnings.AddRange(await billService.RefreshEntryAsync(bill, type, ct));
            }
        }, ct);

    /// <summary>كلفة ما خرج في الفترة. الطبقات تُبنى من أول فاتورة.</summary>
    private async Task<List<StockIssue>> IssuesAsync(Dictionary<Guid, Material> cards, DateTime from, DateTime to, CancellationToken ct) =>
        [.. (await stockMovements.LoadAsync(cards, null, to, ct)).SelectMany(g => FifoCost.Issues(g)).Where(i => i.Movement.Date >= from.Date)];

    /// <summary>حركات ما يختاره الشرط، لحساب أسعاره في أكثر من يوم بقراءة واحدة.</summary>
    internal async Task<ILookup<Guid, StockMovement>> MovementsAsync(InventoryValuationFilter filter, DateTime to, CancellationToken ct) =>
        await stockMovements.LoadAsync(await SelectAsync(filter.MaterialId, filter.GroupId, filter.ConditionId, ct, visibleOnly: true), null, to, ct);

    private async Task<Dictionary<Guid, Material>> SelectAsync(Guid? materialId, Guid? groupId, Guid? conditionId, CancellationToken ct, bool visibleOnly = false)
    {
        var selected = await selector.SelectAsync(new MaterialFilter
        {
            GroupId = groupId, ConditionId = conditionId, MaterialIds = materialId is { } id ? [id] : null
        }, ct);
        if (visibleOnly)
            selected = await access.MaterialsAsync(selected, PermissionOperation.Browse, ct);
        return await selected.Where(m => m.Type != MaterialType.Service).AsNoTracking().ToDictionaryAsync(m => m.Id, ct);
    }
}
