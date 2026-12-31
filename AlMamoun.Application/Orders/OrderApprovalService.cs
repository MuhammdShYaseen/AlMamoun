using AlMamoun.Application.Security;
using AlMamoun.Contracts.DTOs.Orders;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Billing.BillTypes;
using AlMamoun.Domain.Orders;
using AlMamoun.Domain.Security;
using AlMamoun.Domain.Settings;

namespace AlMamoun.Application.Orders;

/// <summary>الموافقات على الطلبيات.</summary>
public sealed class OrderApprovalService(
    IRepository<Bill> bills,
    IRepository<BillType> types,
    IRepository<OrderInfo> infos,
    IRepository<OrderTypeApprover> typeApprovers,
    IRepository<OrderManagerApproval> managerApprovals,
    IRepository<OrderAlternativeUser> cards,
    IRepository<User> users,
    IRepository<Option> options,
    OrderTracker tracker,
    OrderApprovals approvals,
    ICurrentUser currentUser,
    IUnitOfWork unitOfWork) : IOrderApprovalService
{
    private static OrderAlternativeKind ManagerKind(OrderDirection direction) =>
        direction == OrderDirection.Sales ? OrderAlternativeKind.SalesManager : OrderAlternativeKind.PurchaseManager;

    // المصدر: repOrderApprovals و prcOrderGetAlternativeUsers
    public async Task<OrderApprovalsResponse> GetAsync(Guid orderId, CancellationToken ct = default)
    {
        var t = await tracker.GetAsync(orderId, ct, DocumentAccess.BrowseOf);
        var loaded = await approvals.LoadAsync(orderId, ct);
        var managerId = await approvals.ManagerOfAsync(t.Type.OrderDirection, ct);
        var allCards = await cards.Query().AsNoTracking().OrderBy(c => c.Number).ToListAsync(ct);
        var nameOf = await users.Query().Select(u => new { u.Id, u.LoginName }).ToDictionaryAsync(u => u.Id, u => u.LoginName, ct);
        string Name(Guid id) => nameOf.GetValueOrDefault(id, "");

        var rows = new List<OrderApprovalResponse>();
        var manager = loaded.Managers.FirstOrDefault();
        if (managerId != Guid.Empty && (loaded.Approvers.Count > 0 || manager is not null))
            rows.Add(ToRow(manager?.Id ?? Guid.Empty, managerId, 0, ManagerKind(t.Type.OrderDirection)));
        rows.AddRange(loaded.Approvers.Select(a => ToRow(a.Id, a.UserId, a.Number, OrderAlternativeKind.Approver)));

        var ownerOf = loaded.Approvers.Select(a => (a.Id, a.UserId, IsManager: false))
            .Concat(loaded.Managers.Select(m => (m.Id, m.UserId, IsManager: true)));
        return new OrderApprovalsResponse(loaded.StateFor(managerId), rows,
            [.. ownerOf.SelectMany(o => loaded.Decisions[o.Id].Select(d => (o, d))).OrderByDescending(x => x.d.OperationTime).ThenByDescending(x => x.d.Number)
                // السطر الأول لكل موافقة يعني أنها طُلبت، لا أن صاحبها رفض
                .Where(x => x.d.IsApproved || x.d.Number > 1)
                .Select(x => new OrderDecisionResponse(x.d.OperationTime, x.o.IsManager, x.o.UserId, x.d.UserId, Name(x.d.UserId), x.d.IsApproved, x.d.ComputerName))]);

        OrderApprovalResponse ToRow(Guid id, Guid ownerId, int order, OrderAlternativeKind kind)
        {
            var last = OrderApprovalPolicy.Last(loaded.Decisions[id]) is { } d && (d.IsApproved || d.Number > 1) ? d : null;
            return new OrderApprovalResponse(kind != OrderAlternativeKind.Approver, order, ownerId, Name(ownerId), last?.IsApproved ?? false,
                last?.OperationTime, last?.UserId, last is null ? "" : Name(last.UserId), last is not null && last.AlternativeCardId != Guid.Empty,
                [.. allCards.Where(c => c.CanReplace(ownerId, kind, t.Type.Id, DateTime.Now)).Select(c => new OrderUserName(c.AlternativeUserId, Name(c.AlternativeUserId)))]);
        }
    }

    // المصدر: prcInsertOrderApprovalState و prcOrderInsertUserApprovalState و prcSetOrderManagerApprovals
    public Task<OrderApprovalState> DecideAsync(Guid orderId, OrderApprovalRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var t = await tracker.GetAsync(orderId, ct);
            t.Info.EnsureActive();
            var userId = currentUser.UserId != Guid.Empty ? currentUser.UserId : request.UserId ?? Guid.Empty;
            if (userId == Guid.Empty)
                throw new DomainException("Required", Messages.ValueRequired, nameof(request.UserId));
            var user = await users.GetRequiredAsync(userId, ct);

            var loaded = await approvals.LoadAsync(orderId, ct);
            var now = DateTime.Now;
            var ownCards = await cards.Query().Where(c => c.AlternativeUserId == userId).OrderBy(c => c.Number).ToListAsync(ct);
            if (request.AsManager)
                await DecideAsManagerAsync(t, loaded, request, user, ownCards, now, ct);
            else
                await DecideAsApproverAsync(t, loaded, request, user, ownCards, now, ct);
            await unitOfWork.SaveChangesAsync(ct);
            return await approvals.StateOfAsync(orderId, t.Type.OrderDirection, ct);
        }, ct);

    private async Task DecideAsApproverAsync(
        OrderTracker.Tracked t, OrderApprovals.Loaded loaded, OrderApprovalRequest request, User user, List<OrderAlternativeUser> ownCards, DateTime now, CancellationToken ct)
    {
        var allowed = loaded.Approvers.Where(a => request.ForUserId is null || a.UserId == request.ForUserId)
            .Select(a => (Approver: a, IsOwn: a.UserId == user.Id, Card: ownCards.Find(c => c.CanReplace(a.UserId, OrderAlternativeKind.Approver, t.Type.Id, now))))
            .Where(a => a.IsOwn || a.Card is not null).OrderByDescending(a => a.IsOwn).ThenBy(a => a.Approver.Number).ToList();
        if (allowed.Count == 0)
            throw new DomainException("OrderApprover", Messages.OrderApproverNotFound, user.LoginName);
        var (approver, isOwn, card) = allowed.Find(a => loaded.IsApproved(a.Approver.Id) != request.IsApproved);
        if (approver is null)
            throw new DomainException("OrderDecision", Messages.OrderDecisionUnchanged);

        // من يلغي موافقته يلغي ما بُني عليها
        if (!request.IsApproved && !await options.IsOnAsync(OptionNames.LaterApprovalsAreKept, ct))
        {
            var since = OrderApprovalPolicy.Last(loaded.Decisions[approver.Id])!.OperationTime;
            foreach (var later in loaded.Approvers.Where(a => a.Id != approver.Id
                && OrderApprovalPolicy.Last(loaded.Decisions[a.Id]) is { IsApproved: true } last && last.OperationTime > since))
                await approvals.DecideAsync(loaded, later.Id, user.Id, false, Guid.Empty, now, ct);
        }
        await approvals.DecideAsync(loaded, approver.Id, user.Id, request.IsApproved, isOwn ? Guid.Empty : card!.Id, now, ct);
    }

    private async Task DecideAsManagerAsync(
        OrderTracker.Tracked t, OrderApprovals.Loaded loaded, OrderApprovalRequest request, User user, List<OrderAlternativeUser> ownCards, DateTime now, CancellationToken ct)
    {
        var managerId = await approvals.ManagerOfAsync(t.Type.OrderDirection, ct);
        if (managerId == Guid.Empty)
            throw new DomainException("OrderManager", Messages.OrderManagerNotSet);
        var card = managerId == user.Id ? null
            : ownCards.Find(c => c.CanReplace(managerId, ManagerKind(t.Type.OrderDirection), t.Type.Id, now))
                ?? throw new DomainException("OrderApprover", Messages.OrderApproverNotFound, user.LoginName);
        var approval = loaded.Managers.FirstOrDefault();
        if ((approval is not null && loaded.IsApproved(approval.Id)) == request.IsApproved)
            throw new DomainException("OrderDecision", Messages.OrderDecisionUnchanged);
        if (approval is null)
            await managerApprovals.AddAsync(approval = new OrderManagerApproval(t.Order.Id, managerId, now), ct);
        await approvals.DecideAsync(loaded, approval.Id, user.Id, request.IsApproved, card?.Id ?? Guid.Empty, now, ct);
    }

    // المصدر: prcOrder_ResetApprovals و prcOrder_SaveApprovals
    public Task ResetAsync(Guid orderId, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var t = await tracker.GetAsync(orderId, ct, DocumentAccess.ModifyOf);
            t.Info.EnsureActive();
            await RestartAsync(t.Order, t.Type, await approvals.LoadAsync(orderId, ct), ct);
            return true;
        }, ct);

    private async Task RestartAsync(Bill order, BillType type, OrderApprovals.Loaded loaded, CancellationToken ct)
    {
        approvals.Remove(loaded, loaded.Approvers, withManagers: true);
        await approvals.StartAsync(order, type, ct);
    }

    // المصدر: prcOrders_CheckApprovals و fnOrderAreApprovalsAsType
    public Task<int> SyncAsync(OrderApprovalSyncRequest request, CancellationToken ct = default) =>
        unitOfWork.ExecuteAsync(async () =>
        {
            var (typeId, from, to) = (request.OrderTypeId, request.From, request.To);
            if (typeId is { } id)
                (await types.GetRequiredAsync(id, ct)).EnsureIsOrder();
            var open = infos.Query().Where(i => i.Finished == 0 && (i.CancelledFlag == "" || i.CancelledFlag == "0")).Select(i => i.OrderId);
            var orders = await bills.Query().Where(b => open.Contains(b.Id) && (typeId == null || b.BillTypeId == typeId)
                && (from == null || b.Date >= from) && (to == null || b.Date <= to)).ToListAsync(ct);
            var typeOf = await types.LoadRequiredAsync(orders.Select(o => o.BillTypeId), ct);
            var requiredOf = (await typeApprovers.Query().ToListAsync(ct)).OrderBy(a => a.Order).ToLookup(a => a.OrderTypeId);
            var loadedOf = await approvals.LoadAsync(orders.ConvertAll(o => o.Id), ct);
            var stateOf = await approvals.StatesOfAsync(orders.ToDictionary(o => o.Id, o => typeOf[o.BillTypeId].OrderDirection), ct);

            var changed = 0;
            foreach (var order in orders)
            {
                var (type, loaded, required) = (typeOf[order.BillTypeId], loadedOf[order.Id], requiredOf[order.BillTypeId].ToList());
                var isIncluded = stateOf[order.Id] switch
                {
                    OrderApprovalState.NotRequired => request.IncludeMissing,
                    OrderApprovalState.NotApproved => request.IncludeNotApproved,
                    OrderApprovalState.PartiallyApproved => request.IncludePartiallyApproved,
                    _ => false
                };
                if (!isIncluded || loaded.Approvers.Select(a => (a.UserId, a.Number)).SequenceEqual(required.Select(r => (r.UserId, r.Order))))
                    continue;
                changed++;
                if (stateOf[order.Id] != OrderApprovalState.PartiallyApproved || !request.KeepsApprovals)
                {
                    await RestartAsync(order, type, loaded, ct);
                    continue;
                }
                approvals.Remove(loaded, loaded.Approvers.Where(a => required.All(r => r.UserId != a.UserId)));
                foreach (var approver in required)
                    if (loaded.Approvers.FirstOrDefault(a => a.UserId == approver.UserId) is { } kept)
                        kept.MoveTo(approver.Order);
                    else
                        await approvals.AddAsync(order.Id, approver, ct);
            }
            return changed;
        }, ct);
}
