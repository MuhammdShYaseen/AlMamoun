using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Orders;
using AlMamoun.Domain.Settings;

namespace AlMamoun.Application.Orders;

/// <summary>موافقات الطلبيات كما تستعملها خدمات الطلبيات. لا يحفظ بنفسه.</summary>
public sealed class OrderApprovals(
    IRepository<OrderTypeApprover> typeApprovers,
    IRepository<OrderApprover> approvers,
    IRepository<OrderManagerApproval> managerApprovals,
    IRepository<OrderApprovalDecision> decisions,
    IRepository<Option> options,
    ICurrentUser currentUser)
{
    /// <summary>موافقات طلبية وقرارات كل منها.</summary>
    internal sealed record Loaded(
        IReadOnlyList<OrderApprover> Approvers, IReadOnlyList<OrderManagerApproval> Managers, ILookup<Guid, OrderApprovalDecision> Decisions)
    {
        public bool IsApproved(Guid parentId) => OrderApprovalPolicy.IsApproved(Decisions[parentId]);

        /// <param name="managerId">موافقة المدير لا تُعتمد إذا لم يعد في الخيارات مدير. المصدر: fnOrderApprovalState.</param>
        public OrderApprovalState StateFor(Guid managerId) => OrderApprovalPolicy.GetState(
            Approvers.Count, Approvers.Count(a => IsApproved(a.Id)), managerId != Guid.Empty && Managers.Any(m => IsApproved(m.Id)));
    }

    internal Task<Guid> ManagerOfAsync(OrderDirection direction, CancellationToken ct) =>
        options.GetGuidAsync(direction == OrderDirection.Sales ? OptionNames.SalesManager : OptionNames.PurchaseManager, ct);

    internal async Task<Loaded> LoadAsync(Guid orderId, CancellationToken ct) => (await LoadAsync([orderId], ct))[orderId];

    internal async Task<Dictionary<Guid, Loaded>> LoadAsync(IReadOnlyCollection<Guid> orderIds, CancellationToken ct)
    {
        var own = (await approvers.Query().Where(a => orderIds.Contains(a.OrderId)).OrderBy(a => a.Number).ToListAsync(ct)).ToLookup(a => a.OrderId);
        var managers = (await managerApprovals.Query().Where(a => orderIds.Contains(a.OrderId)).ToListAsync(ct)).ToLookup(a => a.OrderId);
        var parentIds = own.SelectMany(g => g).Select(a => a.Id).Concat(managers.SelectMany(g => g).Select(a => a.Id)).ToList();
        var made = (await decisions.Query().Where(d => parentIds.Contains(d.ParentId)).ToListAsync(ct)).ToLookup(d => d.ParentId);
        return orderIds.Distinct().ToDictionary(id => id, id => new Loaded([.. own[id]], [.. managers[id]], made));
    }

    internal async Task<Dictionary<Guid, OrderApprovalState>> StatesOfAsync(IReadOnlyDictionary<Guid, OrderDirection> orders, CancellationToken ct)
    {
        var loaded = await LoadAsync([.. orders.Keys], ct);
        var managerOf = new Dictionary<OrderDirection, Guid>();
        foreach (var direction in orders.Values.Distinct())
            managerOf[direction] = await ManagerOfAsync(direction, ct);
        return orders.ToDictionary(o => o.Key, o => loaded[o.Key].StateFor(managerOf[o.Value]));
    }

    internal async Task<OrderApprovalState> StateOfAsync(Guid orderId, OrderDirection direction, CancellationToken ct) =>
        (await StatesOfAsync(new Dictionary<Guid, OrderDirection> { [orderId] = direction }, ct))[orderId];

    /// <summary>يطلب من الطلبية موافقي نمطها. المصدر: prcOrdersSaveNewOrderApprovals.</summary>
    internal async Task StartAsync(Bill order, BillType type, CancellationToken ct)
    {
        var required = await typeApprovers.Query().Where(a => a.OrderTypeId == type.Id).OrderBy(a => a.Order).ToListAsync(ct);
        foreach (var approver in required)
            await AddAsync(order.Id, approver, ct);
        if (required.Count > 0 && await ManagerOfAsync(type.OrderDirection, ct) is var managerId && managerId != Guid.Empty)
            await managerApprovals.AddAsync(new OrderManagerApproval(order.Id, managerId, DateTime.Now), ct);
    }

    internal async Task AddAsync(Guid orderId, OrderTypeApprover required, CancellationToken ct)
    {
        var approver = new OrderApprover(orderId, required.UserId, required.Order);
        await approvers.AddAsync(approver, ct);
        await decisions.AddAsync(new OrderApprovalDecision(approver.Id, required.UserId, false, DateTime.Now, Environment.MachineName), ct);
    }

    internal void Remove(Loaded loaded, IEnumerable<OrderApprover> removed, bool withManagers = false)
    {
        var ownApprovers = removed.ToList();
        var ownManagers = withManagers ? loaded.Managers : [];
        foreach (var id in ownApprovers.Select(a => a.Id).Concat(ownManagers.Select(m => m.Id)))
            decisions.RemoveRange(loaded.Decisions[id]);
        approvers.RemoveRange(ownApprovers);
        managerApprovals.RemoveRange(ownManagers);
    }

    /// <summary>يلغي كل الموافقات، لأن الطلبية لم تعد كما وافقوا عليها. المصدر: prcOrder_CancelAllApprovals.</summary>
    internal async Task CancelAllAsync(Guid orderId, CancellationToken ct)
    {
        var loaded = await LoadAsync(orderId, ct);
        foreach (var (id, ownerId) in loaded.Approvers.Select(a => (a.Id, a.UserId)).Concat(loaded.Managers.Select(m => (m.Id, m.UserId))))
            if (loaded.IsApproved(id))
                await DecideAsync(loaded, id, currentUser.UserId == Guid.Empty ? ownerId : currentUser.UserId, false, Guid.Empty, DateTime.Now, ct);
    }

    internal Task DecideAsync(Loaded loaded, Guid parentId, Guid userId, bool isApproved, Guid cardId, DateTime time, CancellationToken ct) =>
        decisions.AddAsync(new OrderApprovalDecision(parentId, userId, isApproved, time, Environment.MachineName,
            loaded.Decisions[parentId].Select(d => d.Number).DefaultIfEmpty().Max() + 1, cardId), ct);
}
