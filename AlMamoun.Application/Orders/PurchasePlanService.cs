using AlMamoun.Application.Currencies;
using AlMamoun.Application.Materials;
using AlMamoun.Contracts.DTOs.Bills;
using AlMamoun.Contracts.DTOs.Materials;
using AlMamoun.Contracts.DTOs.Orders;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Customers;
using AlMamoun.Domain.Inventory.Materials;
using AlMamoun.Domain.Inventory.Stores;
using AlMamoun.Domain.Orders;
using AlMamoun.Domain.Settings;
using AlMamoun.Kernel.Rules;

namespace AlMamoun.Application.Orders;

/// <summary>خطط الشراء. المصدر: prcCalculateUnavailableQuantity و repPrepareOrders و vwPPOrderBiItems.</summary>
public sealed class PurchasePlanService(
    IRepository<PurchasePlan> plans,
    IRepository<Bill> bills,
    IRepository<BillType> types,
    IRepository<OrderInfo> infos,
    IRepository<Customer> customers,
    IRepository<Material> materials,
    IRepository<StoreBalance> balances,
    IRepository<Option> options,
    OrderTracker tracker,
    OrderApprovals approvals,
    OrderService orders,
    MaterialSelector materialSelector,
    CardScope scope,
    CurrencyService currencies,
    IUnitOfWork unitOfWork) : IPurchasePlanService
{
    private static decimal RemainingOf(OrderTracker.Tracked t, OrderProgress.Line line) =>
        Math.Max(0, line.Item.Quantity - line.Divided - t.Progress.Achieved(line));

    // ── القراءة ──────────────────────────────────────────────────────────────

    public async Task<IReadOnlyList<PurchaseCandidate>> GetCandidatesAsync(PurchaseCandidateFilter filter, CancellationToken ct = default)
    {
        var f = filter;
        var tracked = (await LoadOpenAsync(BillTypeGroup.SalesOrder, null, ct)).Where(t => !t.Type.NoPrepareCmd).ToList();
        var stateOf = await approvals.StatesOfAsync(tracked.ToDictionary(t => t.Order.Id, _ => OrderDirection.Sales), ct);
        var planned = (await plans.Query().AsNoTracking().ToListAsync(ct)).SelectMany(p => p.Items).Select(i => i.OrderItemId).ToHashSet();
        var wanted = f.MaterialGroupId is null ? null
            : (await (await materialSelector.SelectAsync(new MaterialFilter { GroupId = f.MaterialGroupId }, ct)).Select(m => m.Id).ToListAsync(ct)).ToHashSet();
        var storeIds = f.StoreId is { } storeId ? await scope.OfStoreAsync(storeId, ct) : null;

        var lines = tracked
            .Where(t => stateOf[t.Order.Id] is OrderApprovalState.FullyApproved or OrderApprovalState.NotRequired)
            .Where(t => (f.OrderTypeId is null || t.Type.Id == f.OrderTypeId) && (f.CustomerId is null || t.Order.CustomerId == f.CustomerId)
                && (f.From is null || t.Order.Date >= f.From) && (f.To is null || t.Order.Date <= f.To))
            .SelectMany(t => t.Progress.Lines.Select(l => (Tracked: t, Line: l)))
            .Where(x => !planned.Contains(x.Line.Item.Id) && RemainingOf(x.Tracked, x.Line) > Tolerance.Quantity
                && (f.MaterialId is null || x.Line.Item.MaterialId == f.MaterialId) && wanted?.Contains(x.Line.Item.MaterialId) != false
                && storeIds?.Contains(x.Tracked.Order.StoreOf(x.Line.Item)) != false).ToList();
        var materialIds = lines.Select(x => x.Line.Item.MaterialId).Distinct().ToList();
        var cards = await materials.LoadRequiredAsync(materialIds, ct);
        var needOf = await NeedsAsync(materialIds, Guid.Empty, perStore: false, ct);
        var stockOf = await StockAsync(materialIds, ct);
        return [.. lines.Select(x =>
        {
            var (order, item, material) = (x.Tracked.Order, x.Line.Item, cards[x.Line.Item.MaterialId]);
            return new PurchaseCandidate(order.Id, order.Number, LocalName.Of(x.Tracked.Type.Name, x.Tracked.Type.LatinName), order.Date, order.CustomerName, item.Number,
                material.Id, material.Code, LocalName.Of(material.Name, material.LatinName), order.StoreOf(item), item.Quantity, RemainingOf(x.Tracked, x.Line),
                stockOf.Where(s => s.Key.MaterialId == material.Id).Sum(s => s.Value), needOf(material.Id, Guid.Empty).Shortage, x.Tracked.Info.AgreedDeliveryDate);
        }).OrderBy(c => c.MaterialCode, StringComparer.Ordinal).ThenBy(c => c.Date).ThenBy(c => c.OrderNumber)];
    }

    public async Task<IReadOnlyList<PurchasePlanSummary>> GetAllAsync(
        Guid? supplierId = null, bool? isOrdered = null, Guid? salesOrderId = null, CancellationToken ct = default) =>
        await ToSummariesAsync(await plans.Query().AsNoTracking()
            .Where(p => (supplierId == null || p.SupplierCustomerId == supplierId) && (isOrdered == null || (p.PurchaseOrderId != Guid.Empty) == isOrdered)
                && (salesOrderId == null || p.Items.Any(i => i.SalesOrderId == salesOrderId)))
            .OrderByDescending(p => p.Number).ToListAsync(ct), ct);

    public async Task<PurchasePlanDetails> GetAsync(Guid id, CancellationToken ct = default)
    {
        var plan = await plans.GetRequiredAsync(id, ct);
        var orderIds = plan.Items.Select(i => i.SalesOrderId).Distinct().ToList();
        var orderOf = await bills.Query().AsNoTracking().Where(b => orderIds.Contains(b.Id)).ToDictionaryAsync(b => b.Id, ct);
        var cards = await materials.LoadRequiredAsync(plan.Items.Select(i => i.MaterialId), ct);
        return new PurchasePlanDetails((await ToSummariesAsync([plan], ct))[0], plan.CurrencyId, plan.CurrencyRate, [.. plan.Items.Select(i =>
        {
            var order = orderOf.GetValueOrDefault(i.SalesOrderId);
            var item = order?.Items.FirstOrDefault(x => x.Id == i.OrderItemId);
            var material = cards[i.MaterialId];
            return new PurchasePlanItemResponse(i.SalesOrderId, order?.Number ?? 0, order?.CustomerName ?? "", item?.Number ?? 0, material.Id, material.Code,
                LocalName.Of(material.Name, material.LatinName), item?.Quantity ?? 0, i.Quantity, i.PreparationDate);
        }).OrderBy(i => i.OrderNumber).ThenBy(i => i.ItemNumber)]);
    }

    private async Task<IReadOnlyList<PurchasePlanSummary>> ToSummariesAsync(IReadOnlyList<PurchasePlan> found, CancellationToken ct)
    {
        var (supplierIds, typeIds, orderIds) = (found.Select(p => p.SupplierCustomerId).ToList(), found.Select(p => p.OrderTypeId).ToList(), found.Select(p => p.PurchaseOrderId).ToList());
        var supplierOf = await customers.Query().Where(c => supplierIds.Contains(c.Id)).Select(c => new { c.Id, c.CustomerName }).ToDictionaryAsync(c => c.Id, c => c.CustomerName, ct);
        var typeOf = await types.Query().Where(t => typeIds.Contains(t.Id)).Select(t => new { t.Id, t.Name, t.LatinName }).ToDictionaryAsync(t => t.Id, t => LocalName.Of(t.Name, t.LatinName), ct);
        var numberOf = await bills.Query().Where(b => orderIds.Contains(b.Id)).Select(b => new { b.Id, b.Number }).ToDictionaryAsync(b => b.Id, b => (int?)b.Number, ct);
        return [.. found.Select(p => new PurchasePlanSummary(p.Id, p.Number, p.Code, p.Date, p.SupplierCustomerId, supplierOf.GetValueOrDefault(p.SupplierCustomerId, ""),
            p.OrderTypeId, typeOf.GetValueOrDefault(p.OrderTypeId, ""), p.OnlyShortage, p.Items.Count, p.IsOrdered ? p.PurchaseOrderId : null,
            numberOf.GetValueOrDefault(p.PurchaseOrderId), p.Notes))];
    }

    // ── الحفظ والحذف ─────────────────────────────────────────────────────────

    public Task<Guid> CreateAsync(PurchasePlanRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var plan = new PurchasePlan(await plans.Query().NextNumberAsync(p => p.Number, ct));
            await ApplyAsync(plan, request with { Date = request.Date ?? DateTime.Today, CurrencyId = request.CurrencyId ?? Guid.Empty, Items = request.Items ?? [] }, ct);
            await plans.AddAsync(plan, ct);
            return plan.Id;
        }, ct);

    public Task UpdateAsync(Guid id, PurchasePlanRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await ApplyAsync(await plans.GetRequiredAsync(id, ct), request, ct);
            return true;
        }, ct);

    private async Task ApplyAsync(PurchasePlan plan, PurchasePlanRequest r, CancellationToken ct)
    {
        plan.EnsureNotOrdered();
        if (r.SupplierId is { } supplierId)
            await customers.GetRequiredAsync(supplierId, ct);
        if (r.OrderTypeId is { } typeId)
        {
            var type = await types.GetRequiredAsync(typeId, ct);
            type.EnsureIsOrder();
            if (type.OrderDirection != OrderDirection.Purchase)
                throw new DomainException("OrderDirection", Messages.PurchasePlanTypeInvalid, type.Name);
        }
        (Guid Id, decimal Rate)? currency = r.CurrencyId is null && r.CurrencyRate is null ? null
            : await currencies.ResolveAsync(r.CurrencyId ?? plan.CurrencyId, r.CurrencyRate, r.Date ?? plan.Date, ct);
        plan.Update(r.Code, r.SupplierId, r.Date, currency?.Id, currency?.Rate, r.Notes, r.OrderTypeId, r.OnlyShortage);

        if (r.Items is not null)
        {
            var loaded = await LoadLinesAsync(plan, r.Items, ct);
            plan.SetItems(loaded.Select(x => new PurchasePlanItem(x.Tracked.Order.Id, x.Line.Item.Id, x.Line.Item.MaterialId, x.Sent.PreparationDate ?? x.Tracked.Info.AgreedDeliveryDate)));
            await CalculateAsync(plan, r.PerStore, ct);
            foreach (var (item, sent) in plan.Items.Zip(loaded, (item, x) => (item, x.Sent)))
                if (sent.Quantity is { } quantity)
                    item.SetQuantity(quantity);
        }
        else if (r.OnlyShortage is not null)
            await CalculateAsync(plan, r.PerStore, ct);
    }

    /// <summary>أقلام الطلبيات المطلوبة، بعد فحص أنها تقبل التحضير وليست في خطة أخرى.</summary>
    private async Task<List<(OrderTracker.Tracked Tracked, OrderProgress.Line Line, PurchasePlanLine Sent)>> LoadLinesAsync(
        PurchasePlan plan, IReadOnlyList<PurchasePlanLine> requested, CancellationToken ct)
    {
        var loaded = (await tracker.LoadAsync([.. (await bills.LoadRequiredAsync(requested.Select(i => i.OrderId), ct)).Values], ct)).ToDictionary(t => t.Order.Id);
        var stateOf = await approvals.StatesOfAsync(loaded.ToDictionary(t => t.Key, t => t.Value.Type.OrderDirection), ct);
        foreach (var t in loaded.Values)
        {
            t.Type.EnsureIsOrder();
            t.Info.EnsureActive();
            if (t.Type.OrderDirection != OrderDirection.Sales || t.Type.NoPrepareCmd)
                throw new DomainException("OrderCommand", Messages.OrderCommandNotAllowed, t.Type.Name);
            OrderApprovalPolicy.EnsureCanDeliver(stateOf[t.Order.Id], t.Order.Number);
        }
        var result = requested.Select(sent =>
        {
            var t = loaded[sent.OrderId];
            var line = t.Progress.Lines.FirstOrDefault(l => l.Item.Number == sent.ItemNumber)
                ?? throw new DomainException("BillItem", Messages.BillItemNotFound, sent.ItemNumber, t.Order.Number);
            return RemainingOf(t, line) > Tolerance.Quantity ? (t, line, sent) : throw new DomainException("OrderNothingLeft", Messages.OrderItemNothingLeft, sent.ItemNumber, t.Order.Number);
        }).ToList();
        var itemIds = result.ConvertAll(x => x.line.Item.Id);
        var planId = plan.Id;
        var other = await plans.Query().FirstOrDefaultAsync(p => p.Id != planId && p.Items.Any(i => itemIds.Contains(i.OrderItemId)), ct);
        return other is null ? result : throw new DomainException("PlanItem", Messages.PurchasePlanItemElsewhere, other.Code);
    }

    public Task RecalculateAsync(Guid id, bool perStore = false, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var plan = await plans.GetRequiredAsync(id, ct);
            plan.EnsureNotOrdered();
            await CalculateAsync(plan, perStore, ct);
            return true;
        }, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var plan = await plans.GetRequiredAsync(id, ct);
            plan.EnsureNotOrdered();
            plans.Remove(plan);
            return true;
        }, ct);

    // ── حساب الكميات ─────────────────────────────────────────────────────────

    private async Task CalculateAsync(PurchasePlan plan, bool perStore, CancellationToken ct)
    {
        var orderIds = plan.Items.Select(i => i.SalesOrderId).Distinct().ToList();
        var lineOf = (await tracker.LoadAsync(await bills.Query().Where(b => orderIds.Contains(b.Id)).ToListAsync(ct), ct))
            .SelectMany(t => t.Progress.Lines.Select(l => (l.Item.Id, StoreId: t.Order.StoreOf(l.Item), Remaining: t.Info.IsActive ? RemainingOf(t, l) : 0,
                t.Order.Date, t.Order.Number, ItemNumber: l.Item.Number))).ToDictionary(x => x.Id);
        var needOf = plan.OnlyShortage ? await NeedsAsync([.. plan.Items.Select(i => i.MaterialId).Distinct()], plan.Id, perStore, ct) : null;
        // المتوفر للأقرب موعداً، فالنقص على من بعده
        foreach (var (item, line) in plan.Items.Select(i => (Item: i, Line: lineOf.GetValueOrDefault(i.OrderItemId)))
            .OrderByDescending(x => x.Item.PreparationDate).ThenByDescending(x => (x.Line.Date, x.Line.Number, x.Line.ItemNumber)))
        {
            item.SetQuantity(needOf is null ? line.Remaining : needOf(item.MaterialId, perStore ? line.StoreId : Guid.Empty).TakeFor(line.Remaining));
        }
    }

    /// <summary>ما ينقص من كل مادة، في كل المستودعات أو في كل مستودع وحده.</summary>
    /// <param name="exceptPlanId">الخطة التي تُحسب الآن، فلا تُعدّ كمياتها السابقة متوفرة.</param>
    private async Task<Func<Guid, Guid, MaterialNeed>> NeedsAsync(IReadOnlyCollection<Guid> materialIds, Guid exceptPlanId, bool perStore, CancellationToken ct)
    {
        var sales = (await LoadOpenAsync(BillTypeGroup.SalesOrder, materialIds, ct)).Where(t => !t.Type.NoPrepareCmd).ToList();
        var sourceIds = (await options.OfFile().Where(o => o.Name.StartsWith(OptionNames.PreparationSources)).Select(o => o.Value).ToListAsync(ct))
            .Select(OptionReader.ToGuid).Where(id => id != Guid.Empty).ToHashSet();
        // دون تحديد مصادر تُحسب كل طلبيات الشراء، والأصل لا يحسب منها شيئاً فيشتري ما طُلب أصلاً
        var purchases = (await LoadOpenAsync(BillTypeGroup.PurchaseOrder, materialIds, ct)).Where(t => sourceIds.Count == 0 || sourceIds.Contains(t.Type.Id));

        var totals = new Dictionary<(Guid MaterialId, Guid StoreId), (decimal Demand, decimal Supply)>();
        foreach (var t in sales)
            foreach (var line in t.Progress.Lines)
                Add(line.Item.MaterialId, t.Order.StoreOf(line.Item), RemainingOf(t, line), 0);
        foreach (var t in purchases)
            foreach (var line in t.Progress.Lines)
                Add(line.Item.MaterialId, t.Order.StoreOf(line.Item), 0, RemainingOf(t, line));
        foreach (var ((materialId, storeId), quantity) in await StockAsync(materialIds, ct))
            Add(materialId, storeId, 0, quantity);
        // ما في خطط لم تُولَّد طلبيتها سيُشترى، والمستودع من قلم طلبيته
        var storeOf = sales.SelectMany(t => t.Progress.Lines.Select(l => (l.Item.Id, StoreId: t.Order.StoreOf(l.Item)))).ToDictionary(x => x.Id, x => x.StoreId);
        foreach (var item in (await plans.Query().AsNoTracking().Where(p => p.PurchaseOrderId == Guid.Empty && p.Id != exceptPlanId).ToListAsync(ct)).SelectMany(p => p.Items))
            if (storeOf.TryGetValue(item.OrderItemId, out var storeId))
                Add(item.MaterialId, storeId, 0, item.Quantity);

        var needs = new Dictionary<(Guid, Guid), MaterialNeed>();
        return (materialId, storeId) =>
        {
            if (!needs.TryGetValue((materialId, storeId), out var need))
            {
                var (demand, supply) = totals.GetValueOrDefault((materialId, storeId));
                needs[(materialId, storeId)] = need = new MaterialNeed(demand, supply);
            }
            return need;
        };

        void Add(Guid materialId, Guid storeId, decimal demand, decimal supply)
        {
            var key = (materialId, perStore ? storeId : Guid.Empty);
            var (oldDemand, oldSupply) = totals.GetValueOrDefault(key);
            totals[key] = (oldDemand + demand, oldSupply + supply);
        }
    }

    private async Task<Dictionary<(Guid MaterialId, Guid StoreId), decimal>> StockAsync(IReadOnlyCollection<Guid> materialIds, CancellationToken ct) =>
        (await balances.Query().AsNoTracking().Where(b => materialIds.Contains(b.MaterialId)).ToListAsync(ct))
            .GroupBy(b => (b.MaterialId, b.StoreId)).ToDictionary(g => g.Key, g => g.Sum(b => b.Quantity));

    /// <param name="materialIds">الطلبيات التي فيها إحدى هذه المواد، أو null لكل المفتوحة.</param>
    private async Task<IReadOnlyList<OrderTracker.Tracked>> LoadOpenAsync(BillTypeGroup group, IReadOnlyCollection<Guid>? materialIds, CancellationToken ct)
    {
        var typeIds = types.Query().Where(t => t.Group == group).Select(t => t.Id);
        var open = infos.Query().Where(i => i.Finished == 0 && (i.CancelledFlag == "" || i.CancelledFlag == "0")).Select(i => i.OrderId);
        var query = bills.Query().Where(b => typeIds.Contains(b.BillTypeId) && open.Contains(b.Id));
        if (materialIds is not null)
            query = query.Where(b => b.Items.Any(i => materialIds.Contains(i.MaterialId)));
        return await tracker.LoadAsync(await query.ToListAsync(ct), ct);
    }

    // ── طلبية الشراء ─────────────────────────────────────────────────────────

    public Task<SaveResult> GenerateOrderAsync(Guid id, PurchasePlanOrderRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var plan = await plans.GetRequiredAsync(id, ct);
            plan.EnsureNotOrdered();
            var wanted = plan.Items.Where(i => i.Quantity > Tolerance.Quantity).ToList();
            if (wanted.Count == 0)
                throw new DomainException("PlanItems", Messages.PurchasePlanNothingToBuy, plan.Code);

            var type = await types.GetRequiredAsync(plan.OrderTypeId, ct);
            var orderOf = await bills.LoadRequiredAsync(wanted.Select(i => i.SalesOrderId), ct);
            var codeOf = (await materials.LoadRequiredAsync(wanted.Select(i => i.MaterialId), ct)).ToDictionary(m => m.Key, m => m.Value.Code);
            var priceOf = request.Prices.DistinctBy(p => p.MaterialId).ToDictionary(p => p.MaterialId, p => p.Price);
            var items = wanted.Select(i =>
            {
                var order = orderOf[i.SalesOrderId];
                var item = order.Items.FirstOrDefault(x => x.Id == i.OrderItemId);
                return (i.MaterialId, i.Quantity, Class: item?.ClassName ?? "", StoreId: request.StoreId ?? (item is null ? order.StoreId : order.StoreOf(item)));
            }).GroupBy(i => (i.MaterialId, i.Class, i.StoreId)).OrderBy(g => codeOf[g.Key.MaterialId], StringComparer.Ordinal).ThenBy(g => g.Key.Class, StringComparer.Ordinal).Select(g => new BillItemRequest
            {
                MaterialId = g.Key.MaterialId, Class = g.Key.Class, StoreId = g.Key.StoreId, Quantity = g.Sum(i => i.Quantity),
                Price = priceOf.TryGetValue(g.Key.MaterialId, out var price) ? price : null
            }).ToList();
            var (order, warnings) = await orders.AddAsync(new OrderRequest
            {
                Order = new BillRequest
                {
                    BillTypeId = type.Id, Date = request.Date ?? DateTime.Today, CustomerId = plan.SupplierCustomerId, PaymentMethod = request.PaymentMethod,
                    CurrencyId = plan.CurrencyId, CurrencyRate = plan.CurrencyRate, StoreId = request.StoreId,
                    Notes = string.Format(Messages.NoteOrderFromPlan, plan.Code), Items = items
                }
            }, ct, type.DefaultPrice is EntryPriceSource.None or 0 ? EntryPriceSource.LastPrice : null);
            plan.SetPurchaseOrder(order.Id);
            return new SaveResult(order.Id, order.Number, warnings);
        }, ct);
}
