using AlMamoun.Application.Materials;
using AlMamoun.Application.Security;
using AlMamoun.Contracts.DTOs.Materials;
using AlMamoun.Contracts.DTOs.Reports;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Customers;
using AlMamoun.Domain.Inventory.Costing;
using AlMamoun.Domain.Inventory.Materials;
using AlMamoun.Domain.Inventory.Stores;
using AlMamoun.Domain.Orders;
using AlMamoun.Domain.Settings;
using AlMamoun.Kernel.Rules;

namespace AlMamoun.Application.Reports;

/// <summary>
/// تقارير المواد المطلوبة. المصدر: CustMatOrder و OrderMatsDetailes، و TotalOrderMatInStore و repOrdersPlanningMaterialsWithBorders، و PrcGetCommingOrders،
/// و repOrdersPreparationMove و repOrderPreparation.
/// </summary>
public sealed class OrderMaterialReportService(
    IRepository<StoreBalance> balances,
    IRepository<PurchasePlan> plans,
    IRepository<Bill> bills,
    IRepository<Customer> customers,
    IRepository<Option> options,
    MaterialSelector materials,
    OrderLines orderLines,
    CardAccess access,
    DocumentAccess documents,
    StockAccess stock,
    StockNames names,
    CardScope scope) : IOrderMaterialReportService
{
    // ── المطلوب ──────────────────────────────────────────────────────────────

    public async Task<OrderDemandReport> GetDemandAsync(OrderDemandFilter f, CancellationToken ct = default)
    {
        var lines = await orderLines.LoadAsync(f, ct);
        var keys = await names.KeysAsync(f.By, f.RollUp, ct);
        var groups = new Dictionary<StockKey[], List<OrderLine>>(StockKeys.Comparer.Instance);
        foreach (var line in lines)
            foreach (var key in keys.Of(line.Stock))
            {
                if (!groups.TryGetValue(key, out var own))
                    groups[key] = own = [];
                own.Add(line);
            }
        return new OrderDemandReport(await orderLines.StatesAsync(lines, ct), [.. keys.InOrder(groups, g => g.Key).Select(g =>
        {
            var (own, quantity, fulfilled) = (g.Value, g.Value.Sum(l => l.Quantity), g.Value.Sum(l => l.Fulfilled));
            return new OrderDemandRow(g.Key, keys.UnitName(f.Unit, own[0].Stock), own.Select(l => l.Stock.BillId).Distinct().Count(), quantity, own.Sum(l => l.Stock.Bonus / l.Factor),
                fulfilled, own.Sum(l => l.Divided), own.Sum(l => l.Remaining), OrderReportService.Percent(fulfilled, own.Sum(l => l.Own)), own.Sum(l => l.Net),
                own.Sum(l => l.ValueOf(l.Remaining)), OrderReportService.StatesOf(own));
        })]);
    }

    // ── الأثر على المخزون ────────────────────────────────────────────────────

    public async Task<IReadOnlyList<OrderStockRow>> GetStockAsync(OrderStockFilter f, CancellationToken ct = default)
    {
        await stock.EnsureBalanceAsync(ct);
        var limit = (await stock.LoadAsync(ct)).Quantity;
        var seesStore = await access.TreeAsync(PermissionSubject.Store, PermissionOperation.Browse, ct);
        var lines = (await orderLines.LoadAsync(f with { Statuses = [OrderStatus.Active] }, ct)).Where(l => seesStore(l.Stock.StoreId)).ToLookup(l => (l.Stock.Card.Id, f.PerStore ? l.Stock.StoreId : Guid.Empty));
        var cards = await (await access.MaterialsAsync(await materials.SelectAsync(new MaterialFilter
        {
            MaterialIds = f.MaterialId is { } id && id != Guid.Empty ? [id] : null, GroupId = f.GroupId, ConditionId = f.ConditionId
        }, ct), PermissionOperation.Browse, ct)).AsNoTracking().Where(m => m.Security <= limit && m.Type != MaterialType.Service).ToDictionaryAsync(m => m.Id, ct);
        var storeIds = f.StoreId is { } storeId && storeId != Guid.Empty ? await scope.OfStoreAsync(storeId, ct) : null;
        var stockOf = (await balances.Query().AsNoTracking().ToListAsync(ct)).Where(b => cards.ContainsKey(b.MaterialId) && seesStore(b.StoreId) && storeIds?.Contains(b.StoreId) != false)
            .GroupBy(b => (b.MaterialId, f.PerStore ? b.StoreId : Guid.Empty)).ToDictionary(g => g.Key, g => g.Sum(b => b.Quantity));
        var stores = f.PerStore ? await names.LoadAsync(StockDimension.Store, ct) : null;

        var wanted = lines.Select(g => g.Key);
        if (f.IncludeUnordered)
            wanted = wanted.Concat(stockOf.Keys).Concat(f.PerStore ? [] : cards.Keys.Select(m => (m, Guid.Empty)));
        var result = new List<OrderStockRow>();
        foreach (var key in wanted.Distinct().Where(k => cards.ContainsKey(k.Item1)))
        {
            var card = cards[key.Item1];
            var unit = f.Unit == ReportUnit.Billed ? card.MainUnit : StockLines.UnitOf(f.Unit, card);
            var factor = card.UnitFactor(unit);
            var (purchases, sales) = (Of(key, OrderDirection.Purchase, factor), Of(key, OrderDirection.Sales, factor));
            var stock = stockOf.GetValueOrDefault(key) / factor;
            var after = stock + purchases.Remaining - sales.Remaining;
            var limits = new StockLimits(card.LowLimit / factor, card.HighLimit / factor, card.OrderLimit / factor);
            if ((f.ShortOnly && after >= -Tolerance.Quantity) || limits.Excess(f.Check, after, f.MinQuantity, f.MaxQuantity) is not { } difference)
                continue;
            result.Add(new OrderStockRow(card.Id, card.Code, StockKeys.NameOf(card), card.GroupId, card.UnitName(unit), stores is null ? null : key.Item2,
                stores is null ? null : StockReportService.NameOf(stores, key.Item2), purchases, sales, stock, after, Math.Max(0, -after), limits.Low, limits.High, limits.Order, difference));
        }
        return [.. result.OrderBy(r => r.Code, StringComparer.Ordinal).ThenBy(r => r.StoreName, StringComparer.CurrentCulture)];

        OrderedAmount Of((Guid, Guid) key, OrderDirection direction, decimal factor)
        {
            // وحدة القلم قد تختلف عن وحدة السطر
            var own = lines[key].Where(l => l.Tracked.Type.OrderDirection == direction).ToList();
            return new OrderedAmount(own.Sum(l => l.Own * l.Factor) / factor, own.Sum(l => l.Fulfilled * l.Factor) / factor, own.Sum(l => l.Remaining * l.Factor) / factor);
        }
    }

    // ── الواردة ──────────────────────────────────────────────────────────────

    public async Task<OrderArrivalsReport> GetArrivalsAsync(OrderArrivalsFilter f, CancellationToken ct = default)
    {
        if (f is not { DueFrom: { } from, DueTo: { } to })
            throw new DomainException("Period", Messages.ReportPeriodRequired);
        var periods = ReportPeriods.Split(f.Period, from, to, await options.GetFirstDayOfWeekAsync(ct));
        var lines = await orderLines.LoadAsync(f with { Direction = f.Direction ?? OrderDirection.Purchase, Statuses = [OrderStatus.Active] }, ct);
        return new OrderArrivalsReport([.. periods.Select((p, i) => new MovementPeriod(i + 1, p.Start, p.End))],
            [.. lines.GroupBy(l => (l.Stock.Card, Unit: StockReportService.LineUnit(f.Unit, l.Stock))).OrderBy(g => g.Key.Card.Code, StringComparer.Ordinal).Select(g =>
            {
                var due = g.Select(l => (Date: l.Tracked.Info.AgreedDeliveryDate.Date, l.Remaining)).ToList();
                return new OrderArrivalRow(g.Key.Card.Id, g.Key.Card.Code, StockKeys.NameOf(g.Key.Card), g.Key.Unit, g.Sum(l => l.Own), g.Sum(l => l.Fulfilled), g.Sum(l => l.Remaining),
                    due.Where(d => d.Date < periods[0].Start).Sum(d => d.Remaining), [.. periods.Select(p => due.Where(d => p.Includes(d.Date)).Sum(d => d.Remaining))],
                    due.Where(d => d.Date > periods[^1].End).Sum(d => d.Remaining));
            })]);
    }

    // ── خطط الشراء ───────────────────────────────────────────────────────────

    public async Task<IReadOnlyList<PlannedPurchaseRow>> GetPlannedPurchasesAsync(PlannedPurchasesFilter f, CancellationToken ct = default)
    {
        var selected = plans.Query().AsNoTracking().Where(p => (f.PlanId == null || p.Id == f.PlanId) && (f.SupplierId == null || p.SupplierCustomerId == f.SupplierId)
            && (f.IsOrdered == null || (p.PurchaseOrderId != Guid.Empty) == f.IsOrdered));
        if (f.From?.Date is { } from)
            selected = selected.Where(p => p.Date >= from);
        if (f.To is { } to)
        {
            var end = EntryLines.NextDay(to);
            selected = selected.Where(p => p.Date < end);
        }
        var found = await selected.OrderBy(p => p.Date).ThenBy(p => p.Number).ToListAsync(ct);
        var cards = await (await access.MaterialsAsync(
            await materials.SelectAsync(new MaterialFilter { MaterialIds = f.MaterialId is { } id ? [id] : null, GroupId = f.GroupId }, ct), PermissionOperation.Browse, ct)).AsNoTracking().ToDictionaryAsync(m => m.Id, ct);
        var orderIds = found.SelectMany(p => p.Items.Select(i => i.SalesOrderId).Append(p.PurchaseOrderId)).Distinct().ToList();
        var orderOf = await (await documents.VisibleAsync(bills.Query(), ct)).AsNoTracking().Where(b => orderIds.Contains(b.Id)).ToDictionaryAsync(b => b.Id, ct);
        var supplierIds = found.Select(p => p.SupplierCustomerId).Distinct().ToList();
        var supplierOf = await customers.Query().Where(c => supplierIds.Contains(c.Id)).Select(c => new { c.Id, c.CustomerName, c.LatinName })
            .ToDictionaryAsync(c => c.Id, c => LocalName.Of(c.CustomerName, c.LatinName), ct);

        var rows = found.SelectMany(p => p.Items.Where(i => cards.ContainsKey(i.MaterialId) && (f.SalesOrderId is null || i.SalesOrderId == f.SalesOrderId)).Select(i =>
        {
            var (card, order, purchase) = (cards[i.MaterialId], orderOf.GetValueOrDefault(i.SalesOrderId), orderOf.GetValueOrDefault(p.PurchaseOrderId));
            var item = order?.Items.FirstOrDefault(x => x.Id == i.OrderItemId);
            var unit = f.Unit == ReportUnit.Billed && item is not null ? item.Unit : StockLines.UnitOf(f.Unit == ReportUnit.Billed ? ReportUnit.Default : f.Unit, card);
            var factor = card.UnitFactor(unit);
            return new PlannedPurchaseRow(p.Id, p.Number, p.Code, p.Date, p.SupplierCustomerId, supplierOf.GetValueOrDefault(p.SupplierCustomerId, ""), card.Id, card.Code,
                StockKeys.NameOf(card), card.UnitName(unit), i.Quantity / factor, (item?.Quantity ?? 0) / factor, i.SalesOrderId, order?.Number, order?.CustomerName ?? "", i.PreparationDate,
                p.PurchaseOrderId, purchase?.Number, purchase?.Date);
        })).ToList();
        return !f.Merge ? rows : [.. rows.GroupBy(r => (r.SupplierId, r.MaterialId, r.Unit)).Select(g => g.First() with
        {
            PlanId = Guid.Empty, PlanNumber = 0, PlanCode = "", PlanDate = null, Quantity = g.Sum(r => r.Quantity), SalesQuantity = g.Sum(r => r.SalesQuantity), SalesOrderId = Guid.Empty,
            SalesOrderNumber = null, CustomerName = "", PreparationDate = null, PurchaseOrderId = Guid.Empty, PurchaseOrderNumber = null, PurchaseOrderDate = null
        }).OrderBy(r => r.SupplierName, StringComparer.CurrentCulture).ThenBy(r => r.Code, StringComparer.Ordinal)];
    }
}
