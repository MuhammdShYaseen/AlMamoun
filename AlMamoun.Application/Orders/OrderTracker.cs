using AlMamoun.Application.Security;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Orders;

namespace AlMamoun.Application.Orders;

/// <summary>يحمّل الطلبيات مع حالاتها وحركاتها وما قُسّم منها، ويحسب أين وصلت كمياتها.</summary>
public sealed class OrderTracker(
    IRepository<Bill> bills,
    IRepository<BillType> types,
    IRepository<OrderInfo> infos,
    IRepository<OrderState> states,
    IRepository<OrderTypeState> typeStates,
    IRepository<OrderItemMovement> movements,
    IRepository<OrderRelation> relations,
    IRepository<OrderSchedule> schedules,
    DocumentAccess access)
{
    /// <param name="Flow">الحالات التي تمر بها الطلبية: حالات جدولها الزمني، أو كل حالات النمط. المصدر: GetOrderStates.</param>
    /// <param name="TypeFlow">كل حالات النمط.</param>
    /// <param name="ChildItems">أقلام الطلبيات المقسّمة منها، دون الملغاة.</param>
    internal sealed record Tracked(
        Bill Order, BillType Type, OrderInfo Info, OrderStateFlow Flow, OrderProgress Progress, IReadOnlyList<OrderItemMovement> Movements,
        IReadOnlyList<BillItem> ChildItems, OrderStateFlow TypeFlow, OrderSchedule? Schedule);

    /// <param name="operations">الصلاحيات المطلوبة على الطلبية، مثل DocumentAccess.BrowseOf. إذا لم تُمرَّر فمن يستدعيها يفحصها.</param>
    internal async Task<Tracked> GetAsync(Guid id, CancellationToken ct, params Func<Bill, PermissionOperation>[] operations)
    {
        var order = await bills.GetRequiredAsync(id, ct);
        var orderType = await types.GetRequiredAsync(order.BillTypeId, ct);
        orderType.EnsureIsOrder();
        foreach (var operation in operations)
            await access.EnsureAsync(orderType, operation(order), order.Security, ct);
        return (await LoadAsync([order], ct))[0];
    }

    internal async Task<IReadOnlyList<Tracked>> LoadAsync(IReadOnlyCollection<Bill> orders, CancellationToken ct)
    {
        var ids = orders.Select(o => o.Id).ToList();
        var typeOf = await types.LoadRequiredAsync(orders.Select(o => o.BillTypeId), ct);
        var typeIds = typeOf.Keys.ToList();
        var stateOf = await states.Query().ToDictionaryAsync(s => s.Id, ct);
        var links = (await typeStates.Query().Where(s => typeIds.Contains(s.OrderTypeId)).ToListAsync(ct)).ToLookup(s => s.OrderTypeId);
        var infoOf = (await infos.Query().Where(i => ids.Contains(i.OrderId)).ToListAsync(ct)).DistinctBy(i => i.OrderId).ToDictionary(i => i.OrderId);
        var moves = (await movements.Query().Where(m => ids.Contains(m.OrderId)).ToListAsync(ct)).ToLookup(m => m.OrderId);

        var scheduleOf = (await schedules.Query().Where(s => ids.Contains(s.OrderId)).ToListAsync(ct)).ToLookup(s => s.OrderId);

        var open = infos.Query().Where(i => i.CancelledFlag == "" || i.CancelledFlag == "0").Select(i => i.OrderId);
        var children = await relations.Query().Where(r => ids.Contains(r.ParentOrderId) && open.Contains(r.OrderId))
            .Select(r => new { r.OrderId, r.ParentOrderId }).ToListAsync(ct);
        var childIds = children.Select(c => c.OrderId).ToList();
        var childOf = childIds.Count == 0 ? [] : await bills.Query().Where(b => childIds.Contains(b.Id)).ToDictionaryAsync(b => b.Id, ct);

        var result = new List<Tracked>();
        foreach (var order in orders)
        {
            var type = typeOf[order.BillTypeId];
            if (!infoOf.TryGetValue(order.Id, out var info))
                await infos.AddAsync(info = new OrderInfo(order, type), ct);
            var typeFlow = new OrderStateFlow(stateOf.Values, links[type.Id]);
            var schedule = scheduleOf[order.Id].FirstOrDefault();
            var flow = type.IsTimeScheduleEnabled && schedule is { Items.Count: > 0 }
                ? new OrderStateFlow(stateOf.Values, links[type.Id].Where(l => schedule.Items.Any(i => i.StateId == l.OrderStateId)))
                : typeFlow;
            var own = moves[order.Id].ToList();
            var childItems = children.Where(c => c.ParentOrderId == order.Id && childOf.ContainsKey(c.OrderId))
                .SelectMany(c => childOf[c.OrderId].Items).ToList();
            result.Add(new Tracked(order, type, info, flow, new OrderProgress(order, flow, own, stateOf.GetValueOrDefault, childItems), own, childItems, typeFlow, schedule));
        }
        return result;
    }

    /// <summary>يرمي خطأ إذا كانت الطلبيات المقسّمة تأخذ من الأصل أكثر مما بقي فيه. يُستدعى بعد الحفظ.</summary>
    internal async Task EnsureParentCoversAsync(Guid orderId, CancellationToken ct)
    {
        var parentId = await relations.Query().Where(r => r.OrderId == orderId).Select(r => r.ParentOrderId).FirstOrDefaultAsync(ct);
        if (parentId != Guid.Empty && await bills.GetByIdAsync(parentId, ct) is { } parent && (await LoadAsync([parent], ct))[0].Progress.IsOverDivided)
            throw new DomainException("OrderParent", Messages.OrderParentExceeded);
    }
}
