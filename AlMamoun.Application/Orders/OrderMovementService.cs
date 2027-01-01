using AlMamoun.Application.Bills;
using AlMamoun.Application.Messaging;
using AlMamoun.Application.Offers;
using AlMamoun.Application.Security;
using AlMamoun.Application.Settings;
using AlMamoun.Application.Stores;
using AlMamoun.Contracts.DTOs.Orders;
using AlMamoun.Contracts.DTOs.Stores;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Inventory.Materials;
using AlMamoun.Domain.Inventory.Stores;
using AlMamoun.Domain.Manufacturing.Operations;
using AlMamoun.Domain.Orders;
using AlMamoun.Kernel.Rules;

namespace AlMamoun.Application.Orders;

/// <summary>نقل كميات الطلبيات بين حالاتها، وتوليد الفواتير والمناقلات منها.</summary>
public sealed class OrderMovementService(
    IRepository<Bill> bills,
    IRepository<BillType> types,
    IRepository<OrderInfo> infos,
    IRepository<OrderState> states,
    IRepository<OrderItemMovement> movements,
    IRepository<StoreTransferType> transferTypes,
    IRepository<ManufacturingOperation> manufacturing,
    IRepository<Store> stores,
    IRepository<StoreBalance> balances,
    IRepository<Material> materials,
    OrderTracker tracker,
    OrderApprovals approvals,
    OrderMessages messages,
    BillService billService,
    BillCopyService billCopies,
    StoreTransferService transfers,
    BillStock stock,
    CardAccess access,
    DocumentAccess documents,
    StockAccess goods,
    BillOffers offers,
    MainCards mainCards,
    IUnitOfWork unitOfWork) : IOrderMovementService
{
    public async Task<IReadOnlyList<OrderMovementResponse>> GetListAsync(Guid orderId, CancellationToken ct = default)
    {
        var t = await tracker.GetAsync(orderId, ct, DocumentAccess.BrowseOf);
        var cards = await stock.LoadMaterialsAsync(t.Order, ct);
        var itemOf = t.Order.Items.ToDictionary(i => i.Id);
        var pairs = PairsOf(t.Movements).Where(p => itemOf.ContainsKey(p.From.OrderItemId)).ToList();
        var billIds = pairs.Select(p => p.To.BillId).Distinct().ToList();
        var numberOf = await bills.Query().Where(b => billIds.Contains(b.Id)).Select(b => new { b.Id, b.Number }).ToDictionaryAsync(b => b.Id, b => (int?)b.Number, ct);
        return [.. pairs.OrderBy(p => p.To.Date).ThenBy(p => itemOf[p.To.OrderItemId].Number).ThenBy(p => p.To.Number).Select(p =>
        {
            var item = itemOf[p.To.OrderItemId];
            var factor = OrderService.FactorOf(item, cards[item.MaterialId]);
            return new OrderMovementResponse(p.To.Date, item.Number, item.MaterialId, p.To.Quantity / factor, p.To.BonusPostedQuantity / factor,
                p.From.OrderStateId, p.To.OrderStateId, p.To.BillId == Guid.Empty ? null : p.To.BillId, numberOf.GetValueOrDefault(p.To.BillId), p.To.Notes);
        })];
    }

    private static IEnumerable<(OrderItemMovement From, OrderItemMovement To)> PairsOf(IEnumerable<OrderItemMovement> all) =>
        all.GroupBy(m => m.OrderItemId).SelectMany(g =>
        {
            var rows = g.OrderBy(m => m.Number).ToList();
            return rows.Zip(rows.Skip(1)).Where(p => p.First.IsPairOf(p.Second));
        });

    // ── النقل ────────────────────────────────────────────────────────────────

    public Task<OrderMoveResult> MoveAsync(Guid orderId, OrderMoveRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var t = await tracker.GetAsync(orderId, ct, _ => PermissionOperation.Post);
            var (order, type) = (t.Order, t.Type);
            t.Info.EnsureActive();
            var to = t.Flow.Require(request.ToStateId, type.Name);
            var from = request.FromStateId is null && t.Flow.Initial is { } initial ? initial : t.Flow.Require(request.FromStateId ?? Guid.Empty, type.Name);
            t.Flow.EnsureCanMove(from, to);
            if (type.NoPostCmd || (type.NoGenerateCmd && to.Operation != OrderStateOperation.None))
                throw new DomainException("OrderCommand", Messages.OrderCommandNotAllowed, type.Name);
            OrderApprovalPolicy.EnsureCanDeliver(await approvals.StateOfAsync(orderId, type.OrderDirection, ct), order.Number);
            var date = request.Date ?? DateTime.Today;
            if (date.Date < order.Date.Date)
                throw new DomainException("OrderDate", Messages.OrderDateTooEarly, to.Name);
            if (to.Operation == OrderStateOperation.None && request.Items?.Any(i => i.SerialNumbers.Count > 0) == true)
                throw new DomainException("OrderSerials", Messages.OrderSerialsNotAllowed);

            var cards = await stock.LoadMaterialsAsync(order, ct);
            var isBill = to.Operation == OrderStateOperation.Bill;
            var parts = OrderService.PartsOf(t, from.Id,
                request.Items?.Select(i => new OrderItemPart { Number = i.Number, Quantity = i.Quantity, BonusQuantity = i.BonusQuantity }).ToList(),
                cards, isBill, withBonus: isBill);
            var generated = to.Operation switch
            {
                OrderStateOperation.Bill => await GenerateBillAsync(t, to, request, date, parts, cards, ct),
                OrderStateOperation.Transfer => await GenerateTransferAsync(t, to, request, date, parts, cards, ct),
                _ => new Generated(Guid.Empty, null, null, null, [])
            };

            foreach (var part in parts)
                await movements.AddRangeAsync(OrderItemMovement.Move(part.Line.LastNumber + 1, part.Line.Item.Id, orderId, from.Id, to.Id,
                    part.Quantity, part.Bonus, date, generated.LinkId, request.Notes), ct);
            await unitOfWork.SaveChangesAsync(ct);
            var after = await tracker.GetAsync(orderId, ct);
            after.Info.FollowQuantities(after.Progress.IsComplete, date);
            if (!after.Info.IsActive)
                await messages.SendAsync(order, type, OrderMessageEvent.Close, ct);
            return new OrderMoveResult(generated.BillId, generated.TransferId, generated.Number, after.Info.Status, generated.Warnings);
        }, ct);

    /// <param name="LinkId">ما يُكتب في الحركة: الفاتورة، أو فاتورة إخراج المناقلة.</param>
    private sealed record Generated(Guid LinkId, Guid? BillId, Guid? TransferId, int? Number, IReadOnlyList<DomainWarning> Warnings);

    private async Task<BillType> GeneratedTypeAsync(OrderState state, Guid? requested, CancellationToken ct)
    {
        var typeId = requested ?? state.GeneratedTypeId;
        if (typeId == Guid.Empty)
            throw new DomainException("OrderGeneratedType", Messages.OrderGeneratedTypeRequired, state.Name);
        var type = await types.GetRequiredAsync(typeId, ct);
        state.EnsureCanGenerate(type);
        return type;
    }

    private async Task<Generated> GenerateBillAsync(
        OrderTracker.Tracked t, OrderState state, OrderMoveRequest request, DateTime date, IReadOnlyList<OrderService.Part> parts,
        Dictionary<Guid, Material> cards, CancellationToken ct)
    {
        var (order, type) = (t.Order, await GeneratedTypeAsync(state, request.GeneratedTypeId, ct));
        if (request.StoreId is { } storeId)
        {
            (await stores.GetRequiredAsync(storeId, ct)).EnsureHoldsMaterials();
            await mainCards.EnsureStoresAllowedAsync([storeId], ct);
        }
        // الطلبية النقدية على صندوق نمطها، وفاتورتها على صندوق نمط الفاتورة
        Guid? cashId = order.PaymentMethod == PaymentMethod.Cash && order.CustomerAccountId == t.Type.DefaultCashAccountId ? type.DefaultCashAccountId : null;
        var bill = Bill.FromOrder(order, type, date, parts.ToDictionary(p => p.Line.Item.Id, p => ((decimal, decimal)?)(p.Quantity, p.Bonus)),
            id => cards[id], new Bill.CollectionTarget(AccountId: cashId, StoreId: request.StoreId), out var taken);
        bill.Update(notes: request.Notes ?? OrderService.NoteOf(t));

        var sent = request.Items?.ToDictionary(i => i.Number) ?? [];
        foreach (var (source, item) in taken)
            if (sent.GetValueOrDefault(source.Number)?.ExpireDate is { } expireDate)
                bill.AssignExpireDates(item.Id, [(expireDate, item.Quantity + item.BonusQuantity)]);
        await billCopies.SaveGeneratedAsync(bill, order, type, taken, i => sent.GetValueOrDefault(i.Number)?.SerialNumbers ?? [], ct);

        var contracts = await offers.GetContractsAsync(order.Items.Select(i => i.Id), ct);
        foreach (var (source, item) in taken)
            if (contracts.TryGetValue(source.Id, out var contract))
                await offers.AddContractAsync(item, contract.ContractItemId, contract.Discount * item.Quantity / source.Quantity, ct);
        return new Generated(bill.Id, bill.Id, null, bill.Number, await billService.CompleteAsync(bill, type, ct));
    }

    private async Task<Generated> GenerateTransferAsync(
        OrderTracker.Tracked t, OrderState state, OrderMoveRequest request, DateTime date, IReadOnlyList<OrderService.Part> parts,
        Dictionary<Guid, Material> cards, CancellationToken ct)
    {
        var (order, outType) = (t.Order, await GeneratedTypeAsync(state, request.GeneratedTypeId, ct));
        var transferType = await transferTypes.Query().FirstOrDefaultAsync(x => x.OutTypeId == outType.Id, ct)
            ?? throw RepositoryExtensions.NotFound<StoreTransferType>();
        var sent = request.Items?.ToDictionary(i => i.Number) ?? [];
        var (result, outBillId) = await transfers.AddAsync(new StoreTransferRequest
        {
            TypeId = transferType.Id, Date = date, FromStoreId = request.StoreId ?? order.StoreId, ToStoreId = request.ToStoreId,
            BranchId = order.BranchId == Guid.Empty ? null : order.BranchId, Notes = request.Notes ?? OrderService.NoteOf(t),
            Items = [.. parts.Select(p =>
            {
                var (item, material) = (p.Line.Item, cards[p.Line.Item.MaterialId]);
                return new StoreTransferItemRequest
                {
                    MaterialId = item.MaterialId, Quantity = p.Quantity / OrderService.FactorOf(item, material), Unit = item.Unit,
                    UnitFactor = material.HasVariableFactor(item.Unit) ? item.UnitFactor(material) : null,
                    FromStoreId = request.StoreId ?? order.StoreOf(item), Class = item.ClassName, Notes = item.Notes,
                    ExpireDate = sent.GetValueOrDefault(item.Number)?.ExpireDate ?? (item.ExpireDate == Entity.NoDate ? null : item.ExpireDate),
                    SerialNumbers = sent.GetValueOrDefault(item.Number)?.SerialNumbers ?? []
                };
            })]
        }, ct);
        return new Generated(outBillId, null, result.Id, result.Number, result.Warnings);
    }

    // ── طلبيات مادة ──────────────────────────────────────────────────────────

    // المصدر: prcOrderedMatInfo. ما قُسّم إلى طلبية أخرى يُحسب فيها وحدها، والأصل يحسبه مرتين
    public async Task<IReadOnlyList<OrderedMaterialRow>> GetMaterialAsync(Guid materialId, MaterialUnit? unit = null, CancellationToken ct = default)
    {
        var material = await materials.GetRequiredAsync(materialId, ct);
        await access.EnsureMaterialAsync(material, PermissionOperation.Browse, ct);
        var rights = await goods.LoadAsync(ct);
        var seesStore = await access.TreeAsync(PermissionSubject.Store, PermissionOperation.Browse, ct);
        var factor = material.UnitFactor(unit ?? material.MainUnit);
        var finished = (int)OrderStatus.Finished;
        var open = infos.Query().Where(i => i.Finished != finished && (i.CancelledFlag == "" || i.CancelledFlag == "0")).Select(i => i.OrderId);
        var orderTypes = types.Query().Where(t => t.Group == BillTypeGroup.SalesOrder || t.Group == BillTypeGroup.PurchaseOrder).Select(t => t.Id);
        var orders = await (await documents.VisibleAsync(bills.Query(), ct)).Where(b => orderTypes.Contains(b.BillTypeId) && open.Contains(b.Id) && b.Items.Any(i => i.MaterialId == materialId)).ToListAsync(ct);
        var lines = (await tracker.LoadAsync(orders, ct)).SelectMany(t => t.Progress.Lines.Where(l => l.Item.MaterialId == materialId).Select(l =>
            (StoreId: t.Order.StoreOf(l.Item), t.Type.OrderDirection, Ordered: l.Item.Quantity - l.Divided, l.Billed))).ToLookup(l => l.StoreId);
        var stockOf = (await balances.Query().AsNoTracking().Where(b => b.MaterialId == materialId && b.StoreId != Guid.Empty).ToListAsync(ct))
            .GroupBy(b => b.StoreId).ToDictionary(g => g.Key, g => rights.QuantityOf(material, g.Sum(b => b.Quantity)));
        var names = await stores.Query().Select(s => new { s.Id, s.Code, s.Name, s.LatinName }).ToDictionaryAsync(s => s.Id, ct);

        return [.. lines.Select(g => g.Key).Union(stockOf.Keys).Where(seesStore).OrderBy(id => names.GetValueOrDefault(id)?.Code, StringComparer.Ordinal).Select(id =>
        {
            var onHand = stockOf.GetValueOrDefault(id) / factor;
            var (bought, received) = Sum(OrderDirection.Purchase);
            var (sold, delivered) = Sum(OrderDirection.Sales);
            var name = names.GetValueOrDefault(id);
            return new OrderedMaterialRow(id, name is null ? "" : LocalName.Of(name.Name, name.LatinName), onHand, bought, received, bought - received,
                sold, delivered, sold - delivered, onHand + bought - received - (sold - delivered));

            (decimal Ordered, decimal Billed) Sum(OrderDirection direction)
            {
                var own = lines[id].Where(l => l.OrderDirection == direction).ToList();
                return (own.Sum(l => l.Ordered) / factor, own.Sum(l => l.Billed) / factor);
            }
        }).Where(r => r is not { Stock: 0, PurchaseOrdered: 0, SalesOrdered: 0 })];
    }

    // ── الإصلاح ──────────────────────────────────────────────────────────────

    // المصدر: prcMaintainOrders و prcFixOriTable و prcFixAutoFinishedOrders
    public Task<OrderRepairResult> RepairAsync(CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var all = await movements.Query().ToListAsync(ct);
            var used = all.Where(m => m.BillId != Guid.Empty).Select(m => m.BillId).Distinct().ToList();
            var foundBills = (await bills.Query().Where(b => used.Contains(b.Id)).Select(b => b.Id).ToListAsync(ct)).ToHashSet();
            var foundOperations = (await manufacturing.Query().Where(o => used.Contains(o.Id)).Select(o => o.Id).ToListAsync(ct)).ToHashSet();
            var operationOf = await states.Query().ToDictionaryAsync(s => s.Id, s => s.Operation, ct);

            var pairs = PairsOf(all).ToList();
            var paired = pairs.SelectMany(p => new[] { p.From, p.To }).ToHashSet();
            var lost = all.Where(m => (m.Number != 0 && !paired.Contains(m)) || (!m.IsRecycled && m.BillId != Guid.Empty
                && !foundBills.Contains(m.BillId) && !foundOperations.Contains(m.BillId))).ToHashSet();
            // نقل إلى التصنيع بلا عملية تصنيع
            foreach (var (from, to) in pairs.Where(p => !p.From.IsRecycled && p.To.BillId == Guid.Empty
                && operationOf.GetValueOrDefault(p.To.OrderStateId) == OrderStateOperation.Manufacturing))
                lost.UnionWith([from, to]);
            movements.RemoveRange(lost);
            await unitOfWork.SaveChangesAsync(ct);

            var completed = (int)OrderStatus.Completed;
            var orders = await bills.Query().Where(b => infos.Query().Any(i => i.OrderId == b.Id && i.Finished == completed)).ToListAsync(ct);
            var reopened = 0;
            foreach (var t in await tracker.LoadAsync(orders, ct))
            {
                t.Info.FollowQuantities(t.Progress.IsComplete, DateTime.Today);
                reopened += t.Info.IsActive ? 1 : 0;
            }
            return new OrderRepairResult(lost.Count, reopened);
        }, ct);
}
