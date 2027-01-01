using AlMamoun.Application.Bills;
using AlMamoun.Application.Budgets;
using AlMamoun.Application.Messaging;
using AlMamoun.Application.Security;
using AlMamoun.Application.Settings;
using AlMamoun.Contracts.DTOs.Bills;
using AlMamoun.Contracts.DTOs.Orders;
using AlMamoun.Domain.Accounting.Accounts;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Customers;
using AlMamoun.Domain.Inventory.Materials;
using AlMamoun.Domain.Orders;
using AlMamoun.Kernel.Rules;

namespace AlMamoun.Application.Orders;

/// <summary>
/// طلبيات البيع والشراء. الطلبية فاتورة لا تُرحّل ولا قيد لها، معها معلومات إضافية وحركات كمياتها بين الحالات.
/// </summary>
public sealed class OrderService(
    IRepository<Bill> bills,
    IRepository<BillType> types,
    IRepository<OrderInfo> infos,
    IRepository<OrderItemMovement> movements,
    IRepository<OrderRelation> relations,
    IRepository<OrderDocument> documents,
    IRepository<OrderTypeDocument> typeDocuments,
    IRepository<OrderDocumentAchievement> achievements,
    IRepository<Customer> customers,
    IRepository<Account> accounts,
    IRepository<PurchasePlan> plans,
    IRepository<OrderApprover> approvers,
    IRepository<OrderApprovalDecision> decisions,
    OrderTracker tracker,
    OrderApprovals approvals,
    OrderDues dues,
    OrderRecords records,
    OrderMessages messages,
    BillService billService,
    BillCopyService billCopies,
    BillStock stock,
    ConditionFilter conditions,
    BranchAccess branches,
    BudgetGuard budgets,
    DocumentAccess access,
    IUnitOfWork unitOfWork) : IOrderService
{
    // ── القراءة ──────────────────────────────────────────────────────────────

    // المصدر: prcGetOrdersList
    public async Task<PagedResult<OrderSummary>> GetListAsync(OrderFilter filter, int page = 1, int pageSize = 100, CancellationToken ct = default)
    {
        var f = filter;
        var orderTypes = types.Query().Where(t => (t.Group == BillTypeGroup.SalesOrder && f.Direction != OrderDirection.Purchase)
            || (t.Group == BillTypeGroup.PurchaseOrder && f.Direction != OrderDirection.Sales));
        var query = bills.Query().AsNoTracking().IgnoreAutoIncludes()
            .Where(b => orderTypes.Any(t => t.Id == b.BillTypeId) && (f.OrderTypeId == null || b.BillTypeId == f.OrderTypeId))
            .Where(b => f.CustomerId == null || b.CustomerId == f.CustomerId)
            .Where(b => (f.From == null || b.Date >= f.From) && (f.To == null || b.Date <= f.To))
            .Where(b => (f.Number == null || b.Number == f.Number) && (f.BranchId == null || b.BranchId == f.BranchId));
        if (f.Status is { } status)
        {
            var (finished, isCancelled) = ((int)status, status == OrderStatus.Cancelled);
            var wanted = infos.Query().Where(i => isCancelled
                ? i.CancelledFlag != "" && i.CancelledFlag != "0"
                : i.Finished == finished && (i.CancelledFlag == "" || i.CancelledFlag == "0")).Select(i => i.OrderId);
            query = query.Where(b => wanted.Contains(b.Id));
        }
        if (f.StateId is { } stateId)
            query = query.Where(b => movements.Query().Where(m => m.OrderId == b.Id && m.OrderStateId == stateId).Sum(m => m.Quantity) > Tolerance.Quantity);
        if (f.AwaitingUserId is { } userId)
        {
            var open = infos.Query().Where(i => i.Finished == 0 && (i.CancelledFlag == "" || i.CancelledFlag == "0")).Select(i => i.OrderId);
            var waiting = approvers.Query().Where(a => a.UserId == userId && !decisions.Query().Where(d => d.ParentId == a.Id)
                .OrderByDescending(d => d.OperationTime).ThenByDescending(d => d.Number).Select(d => d.IsApproved).FirstOrDefault()).Select(a => a.OrderId);
            query = query.Where(b => open.Contains(b.Id) && waiting.Contains(b.Id));
        }
        query = await access.VisibleAsync(await conditions.ApplyAsync(query, f.ConditionId, ct, SavedConditionKind.Order), ct);

        var found = await query.OrderByDescending(b => b.Date).ThenByDescending(b => b.Number).Select(b => new
        {
            b.Id, b.Number, b.Date, b.BillTypeId, b.CustomerId, b.CustomerName, Net = b.Total - b.TotalDiscount + b.TotalExtra + b.Vat, b.BranchId, b.Notes
        }).ToPagedAsync(page, pageSize, ct);
        var ids = found.Items.Select(b => b.Id).ToList();
        var hidden = await access.WithoutPricesAsync(ids, ct);
        var infoOf = (await infos.Query().AsNoTracking().Where(i => ids.Contains(i.OrderId)).ToListAsync(ct)).ToLookup(i => i.OrderId);
        var typeOf = await types.LoadRequiredAsync(found.Items.Select(b => b.BillTypeId), ct);
        var stateOf = await approvals.StatesOfAsync(found.Items.ToDictionary(b => b.Id, b => typeOf[b.BillTypeId].OrderDirection), ct);
        return new PagedResult<OrderSummary>([.. found.Items.Select(b =>
        {
            var info = infoOf[b.Id].FirstOrDefault();
            return new OrderSummary(b.Id, b.Number, b.Date, b.BillTypeId, typeOf[b.BillTypeId].OrderDirection, b.CustomerId, b.CustomerName, hidden.Contains(b.Id) ? 0 : b.Net,
                info?.Status ?? OrderStatus.Active, stateOf[b.Id], info?.AgreedDeliveryDate, b.BranchId, b.Notes);
        })], found.TotalCount, found.Page, found.PageSize);
    }

    // المصدر: GetOrderItemsDetailes و GetRemainedQtyOfOrder و vwOrderInformation
    public async Task<OrderDetails> GetAsync(Guid id, CancellationToken ct = default)
    {
        var t = await tracker.GetAsync(id, ct, DocumentAccess.BrowseOf);
        var materials = await stock.LoadMaterialsAsync(t.Order, ct);
        var parentId = await relations.Query().Where(r => r.OrderId == id).Select(r => (Guid?)r.ParentOrderId).FirstOrDefaultAsync(ct);
        var used = t.Progress.Lines.SelectMany(l => l.ByState.Keys).ToHashSet();
        return new OrderDetails(await billService.GetAsync(id, ct), t.Type.OrderDirection, t.Info.Status,
            await approvals.StateOfAsync(id, t.Type.OrderDirection, ct),
            t.Info.FinishDate == Entity.NoDate ? null : t.Info.FinishDate, ToResponse(t.Info, t.Order), parentId,
            [.. t.Flow.Steps.Select(s => OrderStateService.ToResponse(s.State))],
            [.. t.Progress.Lines.Select(l =>
            {
                var factor = FactorOf(l.Item, materials[l.Item.MaterialId]);
                return new OrderItemProgressResponse(l.Item.Number, l.Item.MaterialId, l.Item.Quantity / factor, l.Billed / factor,
                    t.Progress.Achieved(l) / factor, l.Divided / factor, l.Item.BonusQuantity / factor, l.BonusPosted / factor,
                    [.. l.ByState.Where(s => Math.Abs(s.Value) > Tolerance.Quantity)
                        .Select(s => new OrderStateQuantity(s.Key, s.Value / factor, t.Progress.AvailableIn(l, s.Key) / factor))]);
            })],
            await GetDocumentsAsync(t, ct));
    }

    /// <summary>كم وحدة أولى في وحدة القلم.</summary>
    internal static decimal FactorOf(BillItem item, Material material) =>
        item.QuantityInUnit(material) is var quantity && quantity == 0 ? 1 : item.Quantity / quantity;

    private async Task<IReadOnlyList<OrderDocumentStatus>> GetDocumentsAsync(OrderTracker.Tracked t, CancellationToken ct)
    {
        var required = await typeDocuments.Query().Where(d => d.TypeId == t.Type.Id && d.Selected != 0).Select(d => d.DocumentId).ToListAsync(ct);
        var done = (await achievements.Query().AsNoTracking().Where(a => a.OrderId == t.Order.Id).ToListAsync(ct))
            .DistinctBy(a => a.DocumentId).ToDictionary(a => a.DocumentId);
        var ids = required.Concat(done.Keys).ToList();
        return [.. (await documents.Query().AsNoTracking().Where(d => ids.Contains(d.Id)).OrderBy(d => d.Number).ToListAsync(ct)).Select(d =>
            new OrderDocumentStatus(d.Id, LocalName.Of(d.Name, d.LatinName), required.Contains(d.Id), done.GetValueOrDefault(d.Id) is { Achieved: not 0 },
                done.GetValueOrDefault(d.Id)?.Path ?? ""))];
    }

    // المصدر: fnGetOrderOrigin و prcOrdersTree
    public async Task<OrderNode> GetTreeAsync(Guid id, CancellationToken ct = default)
    {
        await tracker.GetAsync(id, ct, DocumentAccess.BrowseOf);
        var seen = new HashSet<Guid> { id };
        var root = id;
        while (await relations.Query().Where(r => r.OrderId == root).Select(r => r.ParentOrderId).FirstOrDefaultAsync(ct) is var parentId
            && parentId != Guid.Empty && seen.Add(parentId) && await bills.Query().AnyAsync(b => b.Id == parentId, ct))
            root = parentId;

        var links = new List<(Guid ParentId, Guid Id)>();
        seen = [root];
        for (List<Guid> level = [root]; level.Count > 0;)
        {
            var next = await relations.Query().Where(r => level.Contains(r.ParentOrderId)).Select(r => new { r.ParentOrderId, r.OrderId }).ToListAsync(ct);
            level = [];
            foreach (var link in next.Where(l => seen.Add(l.OrderId)))
            {
                links.Add((link.ParentOrderId, link.OrderId));
                level.Add(link.OrderId);
            }
        }
        var cards = await bills.Query().AsNoTracking().IgnoreAutoIncludes().Where(b => seen.Contains(b.Id)).ToDictionaryAsync(b => b.Id, ct);
        var typeOf = await types.LoadRequiredAsync(cards.Values.Select(b => b.BillTypeId), ct);
        var infoOf = (await infos.Query().AsNoTracking().Where(i => seen.Contains(i.OrderId)).ToListAsync(ct)).ToLookup(i => i.OrderId);
        var children = links.Where(l => cards.ContainsKey(l.Id)).ToLookup(l => l.ParentId, l => l.Id);
        return NodeOf(root);

        OrderNode NodeOf(Guid orderId)
        {
            var (order, type) = (cards[orderId], typeOf[cards[orderId].BillTypeId]);
            return new OrderNode(order.Id, order.Number, order.Date, type.Id, LocalName.Of(type.Name, type.LatinName), order.CustomerName,
                infoOf[orderId].FirstOrDefault()?.Status ?? OrderStatus.Active, [.. children[orderId].Select(NodeOf).OrderBy(n => n.Number)]);
        }
    }

    // ── الحفظ والحذف ─────────────────────────────────────────────────────────

    public Task<SaveResult> CreateAsync(OrderRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var type = await types.GetRequiredAsync(request.Order.BillTypeId, ct);
            var (order, warnings) = await AddAsync(request, ct, prices: (await billService.RulesForNewAsync(type, request.Order.Security, ct)).Prices);
            return new SaveResult(order.Id, order.Number, warnings);
        }, ct);

    /// <summary>يعمل داخل IUnitOfWork.ExecuteAsync، ويستعمله أيضاً توليد طلبيات الشراء من الخطط.</summary>
    /// <param name="priceSource">سعر القلم الذي لم يُرسل سعره، بدل السعر الافتراضي في النمط.</param>
    internal async Task<(Bill Order, IReadOnlyList<DomainWarning> Warnings)> AddAsync(
        OrderRequest request, CancellationToken ct, EntryPriceSource? priceSource = null, BillService.PriceGuard? prices = null)
    {
        var type = await types.GetRequiredAsync(request.Order.BillTypeId, ct);
        type.EnsureIsOrder();
        EnsureItemsSuit(request.Order);
        var order = await billService.AddAsync(type, request.Order, null, ct, priceSource, isOrder: true, prices);
        var info = new OrderInfo(order, type);
        Apply(info, order, request.Info);
        await infos.AddAsync(info, ct);
        await StartAsync(order, ct);
        await approvals.StartAsync(order, type, ct);
        await messages.SendAsync(order, type, OrderMessageEvent.New, ct);
        return (order, await CheckLimitAsync(order, type, ct));
    }

    public Task<SaveResult> UpdateAsync(Guid id, OrderRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var t = await tracker.GetAsync(id, ct);
            var (order, type) = (t.Order, t.Type);
            t.Info.EnsureActive();
            EnsureItemsSuit(request.Order);
            var rules = await billService.RulesForChangeAsync(order, type, request.Order.Security, ct);
            await EnsureApprovalAllowsChangeAsync(t, ct);
            if (t.Progress.IsMoved || await relations.Query().AnyAsync(r => r.ParentOrderId == id, ct))
                throw new DomainException("OrderMoved", Messages.OrderAlreadyMoved, order.Number);
            if (await plans.Query().FirstOrDefaultAsync(p => p.Items.Any(i => i.SalesOrderId == id), ct) is { } plan)
                throw new DomainException("OrderInPlan", Messages.OrderInPurchasePlan, order.Number, plan.Code);

            var branchId = await branches.ResolveAsync(request.Order.BranchId, order.BranchId, ct);
            int? newNumber = branchId == order.BranchId ? null : await billService.NextNumberAsync(type.Id, branchId, ct);
            movements.RemoveRange(t.Movements);
            await billService.ClearAsync(order, type, ct);
            await billService.RefillAsync(order, type, rules.Keep(request.Order), branchId, newNumber, ct, rules.Prices);
            Apply(t.Info, order, request.Info);
            await StartAsync(order, ct);
            await dues.FollowAsync(order, t.Info, ct);
            await approvals.CancelAllAsync(id, ct);
            await tracker.EnsureParentCoversAsync(id, ct);
            await messages.SendAsync(order, type, OrderMessageEvent.Edit, ct);
            return new SaveResult(id, order.Number, await CheckLimitAsync(order, type, ct));
        }, ct);

    public Task UpdateInfoAsync(Guid id, OrderInfoRequest request, CancellationToken ct = default) =>
        ChangeAsync(id, async t =>
        {
            t.Info.EnsureActive();
            await EnsureApprovalAllowsChangeAsync(t, ct);
            Apply(t.Info, t.Order, request);
            await messages.SendAsync(t.Order, t.Type, OrderMessageEvent.Edit, ct);
        }, ct);

    /// <summary>المصدر: trg_bu000_CheckConstraints_orders.</summary>
    private async Task EnsureApprovalAllowsChangeAsync(OrderTracker.Tracked t, CancellationToken ct) =>
        OrderApprovalPolicy.EnsureCanModify(await approvals.StateOfAsync(t.Order.Id, t.Type.OrderDirection, ct),
            await access.IsAllowedAsync(PermissionSubject.ModifyApprovedOrder, ct));

    public Task UpdateDocumentsAsync(Guid id, IReadOnlyList<OrderDocumentUpdate> updates, CancellationToken ct = default) =>
        ChangeAsync(id, async t =>
        {
            var known = await typeDocuments.Query().Where(d => d.TypeId == t.Type.Id && d.Selected != 0).Select(d => d.DocumentId).ToListAsync(ct);
            var done = await achievements.Query().Where(a => a.OrderId == id).ToListAsync(ct);
            foreach (var update in updates)
            {
                var record = done.Find(a => a.DocumentId == update.DocumentId);
                if (record is null)
                {
                    if (!known.Contains(update.DocumentId))
                        throw new DomainException("OrderDocument", Messages.OrderDocumentUnknown);
                    done.Add(record = new OrderDocumentAchievement(id, update.DocumentId));
                    await achievements.AddAsync(record, ct);
                }
                record.Update(typeId: t.Type.Id, achieved: update.IsAchieved ? 1 : 0, path: update.Path);
            }
        }, ct);

    // المصدر: prcOrderCopyDividedOrder
    public Task<SaveResult> DivideAsync(Guid id, OrderDivideRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var t = await tracker.GetAsync(id, ct, DocumentAccess.ModifyOf);
            t.Info.EnsureActive();
            if (t.Type.NoDivideOrder)
                throw new DomainException("OrderCommand", Messages.OrderCommandNotAllowed, t.Type.Name);
            var type = request.OrderTypeId is { } typeId ? await types.GetRequiredAsync(typeId, ct) : t.Type;
            type.EnsureIsOrder();
            if (type.OrderDirection != t.Type.OrderDirection)
                throw new DomainException("OrderDirection", Messages.OrderDirectionDiffers, type.Name);

            var materials = await stock.LoadMaterialsAsync(t.Order, ct);
            var parts = PartsOf(t, t.Flow.Initial?.Id ?? Guid.Empty, request.Items, materials, isBill: false, withBonus: true)
                .ToDictionary(p => p.Line.Item.Id, p => ((decimal, decimal)?)(p.Quantity, p.Bonus));
            var customer = request.CustomerId is { } customerId && customerId != Guid.Empty ? await customers.GetRequiredAsync(customerId, ct) : null;
            var target = new Bill.CollectionTarget(customer?.Id, customer?.CustomerName,
                t.Order.PaymentMethod == PaymentMethod.Cash ? null : customer?.AccountId, request.StoreId);
            var order = Bill.FromOrder(t.Order, type, request.Date ?? DateTime.Today, parts, m => materials[m], target, out var taken);
            order.Update(notes: request.Notes ?? NoteOf(t));
            await billCopies.SaveGeneratedAsync(order, t.Order, type, taken, _ => [], ct);

            await infos.AddAsync(OrderInfo.ForDivided(order, type, order.Date), ct);
            await relations.AddAsync(new OrderRelation(order, t.Order), ct);
            await StartAsync(order, ct);
            await approvals.StartAsync(order, type, ct);
            await messages.SendAsync(order, type, OrderMessageEvent.New, ct);
            return new SaveResult(order.Id, order.Number, []);
        }, ct);

    // المصدر: prcCanFinishMainOrder
    public Task FinishAsync(Guid id, CancellationToken ct = default) =>
        ChangeAsync(id, t =>
        {
            var covered = t.ChildItems.GroupBy(i => i.MaterialId).ToDictionary(g => g.Key, g => g.Sum(i => i.Quantity));
            if (t.ChildItems.Count > 0 && t.Progress.Lines.GroupBy(l => l.Item.MaterialId).Any(g =>
                    covered.GetValueOrDefault(g.Key) + g.Sum(l => l.Billed) < g.Sum(l => l.Item.Quantity) - Tolerance.Quantity))
                throw new DomainException("OrderNotCovered", Messages.OrderNotCovered, t.Order.Number);
            t.Info.Finish(DateTime.Today);
            return messages.SendAsync(t.Order, t.Type, OrderMessageEvent.Close, ct);
        }, ct);

    public Task CancelAsync(Guid id, CancellationToken ct = default) =>
        ChangeAsync(id, t =>
        {
            t.Info.Cancel();
            return messages.SendAsync(t.Order, t.Type, OrderMessageEvent.Cancel, ct);
        }, ct);

    public Task ReopenAsync(Guid id, CancellationToken ct = default) =>
        ChangeAsync(id, async t =>
        {
            t.Info.Reopen();
            await unitOfWork.SaveChangesAsync(ct);
            await tracker.EnsureParentCoversAsync(id, ct);
        }, ct);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) =>
        ChangeAsync(id, async t =>
        {
            if (await relations.Query().AnyAsync(r => r.ParentOrderId == id, ct))
                throw new DomainException("OrderHasChildren", Messages.OrderHasChildren, t.Order.Number);
            if (t.Movements.Any(m => m.BillId != Guid.Empty))
                throw new DomainException("OrderHasBills", Messages.OrderHasBills, t.Order.Number);
            OrderApprovalPolicy.EnsureCanDelete(await approvals.StateOfAsync(id, t.Type.OrderDirection, ct),
                await access.IsAllowedAsync(PermissionSubject.DeleteApprovedOrder, ct));
            await billService.RemoveAsync(t.Order, t.Type, isGeneratedFromAssembly: false, ct);
            await records.RemoveAsync(id, ct);
            await messages.SendAsync(t.Order, t.Type, OrderMessageEvent.Delete, ct);
        }, ct, DocumentAccess.DeleteOf);

    // ── أدوات ────────────────────────────────────────────────────────────────

    /// <param name="operation">تعديل الطلبية إذا لم تُمرَّر غيرها.</param>
    private Task ChangeAsync(Guid id, Func<OrderTracker.Tracked, Task> change, CancellationToken ct, Func<Bill, PermissionOperation>? operation = null) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            await change(await tracker.GetAsync(id, ct, operation ?? DocumentAccess.ModifyOf));
            return true;
        }, ct);

    private static void EnsureItemsSuit(BillRequest order)
    {
        if (order.Items.Any(i => i.SerialNumbers.Count > 0))
            throw new DomainException("OrderSerials", Messages.OrderSerialsNotAllowed);
        if (order.Items.Any(i => i.Quantity <= 0))
            throw new DomainException("Quantity", Messages.OrderItemQuantityRequired);
    }

    /// <summary>يضع كل كميات الطلبية في الحالة الأولى.</summary>
    private async Task StartAsync(Bill order, CancellationToken ct)
    {
        await unitOfWork.SaveChangesAsync(ct);
        var t = await tracker.GetAsync(order.Id, ct);
        var initial = t.Flow.Initial ?? throw new DomainException("OrderTypeStates", Messages.OrderTypeStatesInvalid, t.Type.Name);
        await movements.AddRangeAsync(order.Items.Select(i => OrderItemMovement.Start(i.Id, order.Id, initial.Id, i.Quantity, order.Date)), ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    // المصدر: prcOrders_CheckAccountBudget. سقف الدائن يُقارن هنا بالرصيد الدائن، والأصل يقارنه بالمدين
    private async Task<IReadOnlyList<DomainWarning>> CheckLimitAsync(Bill order, BillType type, CancellationToken ct)
    {
        if (order.PaymentMethod == PaymentMethod.Cash || await accounts.GetByIdAsync(order.CustomerAccountId, ct) is not { } account)
            return [];
        var total = order.NetTotal;
        var warning = type.OrderDirection == OrderDirection.Sales ? account.CheckLimit(total, 0) : account.CheckLimit(0, total);
        return [.. warning is null ? [] : new[] { warning }, .. await budgets.CheckOrderAsync(order, type, ct)];
    }

    internal static string NoteOf(OrderTracker.Tracked t) =>
        string.Format(Messages.NoteBillGenerated, LocalName.Of(t.Type.Name, t.Type.LatinName), t.Order.Number);

    /// <summary>كمية وهدايا مأخوذة من قلم، بالوحدة الأولى.</summary>
    /// <param name="Sent">ما أرسله المستخدم، أو null إذا أُخذ كل المتاح.</param>
    internal sealed record Part(OrderProgress.Line Line, decimal Quantity, decimal Bonus, OrderItemPart? Sent);

    /// <param name="requested">null تعني كل المتاح في الحالة.</param>
    /// <param name="isBill">ما سيخرج بفاتورة لا يزيد على ما لم يُسلّم بعد.</param>
    internal static IReadOnlyList<Part> PartsOf(
        OrderTracker.Tracked t, Guid stateId, IReadOnlyList<OrderItemPart>? requested, IReadOnlyDictionary<Guid, Material> materials, bool isBill, bool withBonus)
    {
        var parts = new List<Part>();
        if (requested is null)
            parts.AddRange(t.Progress.Lines.Where(l => AvailableOf(l) > Tolerance.Quantity).Select(l => new Part(l, AvailableOf(l), withBonus ? l.BonusLeft : 0, null)));
        foreach (var part in requested ?? [])
        {
            var line = t.Progress.Lines.FirstOrDefault(l => l.Item.Number == part.Number && parts.All(p => p.Line != l))
                ?? throw new DomainException("BillItem", Messages.BillItemNotFound, part.Number, t.Order.Number);
            var material = materials[line.Item.MaterialId];
            var factor = FactorOf(line.Item, material);
            material.EnsureQuantity(part.Quantity);
            if (part.BonusQuantity != 0)
            {
                material.EnsureQuantity(part.BonusQuantity);
                if (!withBonus)
                    throw new DomainException("OrderBonus", Messages.OrderBonusNeedsBill);
            }
            parts.Add(new Part(line, Take(part.Quantity, AvailableOf(line)), Take(part.BonusQuantity, line.BonusLeft), part));

            // فرق التقريب لا يترك كسراً في الحالة
            decimal Take(decimal wanted, decimal available) =>
                wanted * factor > available + Tolerance.Quantity
                    ? throw new DomainException("OrderQuantity", Messages.OrderQuantityExceeded, part.Number, available / factor, wanted)
                    : Math.Abs(wanted * factor - available) <= Tolerance.Quantity ? available : wanted * factor;
        }
        return parts.Count > 0 ? parts : throw new DomainException("OrderNothingLeft", Messages.OrderNothingLeft, t.Order.Number);

        decimal AvailableOf(OrderProgress.Line line) =>
            t.Progress.AvailableIn(line, stateId) is var available && isBill ? Math.Min(available, line.Unbilled) : available;
    }

    private static void Apply(OrderInfo info, Bill order, OrderInfoRequest? r)
    {
        if (r is null)
            return;
        info.SetDates(order.Date, r.SuggestedShippingDate, r.SuggestedArrivalDate, r.SuggestedDeliveryDate, r.AgreedShippingDate, r.AgreedArrivalDate,
            r.AgreedDeliveryDate, r.ApprovalDate, r.ExpectedDeliveryDate);
        info.Update(shippingCondition: r.ShippingCondition, shippingType: r.ShippingType, shippingCompany: r.ShippingCompany,
            deliveryConditions: r.DeliveryConditions, arrivalPosition: r.ArrivalPosition, bank: r.Bank, accountNumber: r.AccountNumber,
            creditNumber: r.CreditNumber, expectedDate: r.ExpectedDate);
        order.Update(textField1: r.TextField1, textField2: r.TextField2, textField3: r.TextField3, textField4: r.TextField4);
    }

    private static OrderInfoResponse ToResponse(OrderInfo i, Bill order) => new(
        i.SuggestedShippingDate, i.SuggestedArrivalDate, i.SuggestedDeliveryDate, i.AgreedShippingDate, i.AgreedArrivalDate, i.AgreedDeliveryDate,
        i.ApprovalDate, i.ExpectedDeliveryDate, i.ExpectedDate == Entity.NoDate ? null : i.ExpectedDate, i.ShippingCondition, i.ShippingType,
        i.ShippingCompany, i.DeliveryConditions, i.ArrivalPosition, i.Bank, i.AccountNumber, i.CreditNumber, order.TextField1, order.TextField2,
        order.TextField3, order.TextField4);
}
