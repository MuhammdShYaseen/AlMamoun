using AlMamoun.Domain.Accounting.Payments;
using AlMamoun.Domain.Orders;

namespace AlMamoun.Application.Orders;

/// <summary>كل ما يُحذف مع الطلبية. المصدر: trg_bu000_DeleteOrderLinks و trg_OrAddInfo000_delete وأخواتهما.</summary>
public sealed class OrderRecords(
    IRepository<OrderInfo> infos,
    IRepository<OrderItemMovement> movements,
    IRepository<OrderDocumentAchievement> achievements,
    IRepository<OrderRelation> relations,
    IRepository<OrderPayment> payments,
    IRepository<OrderApprover> approvers,
    IRepository<OrderManagerApproval> managerApprovals,
    IRepository<OrderApprovalDecision> decisions,
    IRepository<OrderSchedule> schedules,
    IRepository<OrderStateDelay> delays,
    IRepository<PurchasePlan> plans,
    IRepository<DebtSettlement> settlements)
{
    internal async Task RemoveAsync(Guid orderId, CancellationToken ct)
    {
        var ownInfos = await infos.Query().Where(i => i.OrderId == orderId).ToListAsync(ct);
        var ownPayments = await payments.Query().Where(p => p.OrderId == orderId).ToListAsync(ct);
        // دفعة الطلبية تُربط بسطر القيد مباشرة، فيُحذف ربطها معها
        var paid = ownInfos.Select(i => i.Id).Concat(ownPayments.Select(p => p.Id)).ToList();
        settlements.RemoveRange(await settlements.Query().Where(s => paid.Contains(s.DebtLineId) || paid.Contains(s.PaymentLineId)).ToListAsync(ct));
        payments.RemoveRange(ownPayments);
        infos.RemoveRange(ownInfos);

        var ownApprovers = await approvers.Query().Where(a => a.OrderId == orderId).ToListAsync(ct);
        var ownManagers = await managerApprovals.Query().Where(a => a.OrderId == orderId).ToListAsync(ct);
        var approvalIds = ownApprovers.Select(a => a.Id).Concat(ownManagers.Select(a => a.Id)).ToList();
        decisions.RemoveRange(await decisions.Query().Where(d => approvalIds.Contains(d.ParentId)).ToListAsync(ct));
        approvers.RemoveRange(ownApprovers);
        managerApprovals.RemoveRange(ownManagers);

        movements.RemoveRange(await movements.Query().Where(m => m.OrderId == orderId).ToListAsync(ct));
        achievements.RemoveRange(await achievements.Query().Where(a => a.OrderId == orderId).ToListAsync(ct));
        relations.RemoveRange(await relations.Query().Where(r => r.OrderId == orderId).ToListAsync(ct));
        schedules.RemoveRange(await schedules.Query().Where(s => s.OrderId == orderId).ToListAsync(ct));
        delays.RemoveRange(await delays.Query().Where(d => d.OrderId == orderId).ToListAsync(ct));
        // المصدر: trg_ppi000_delete. الخطة التي لم يبق فيها شيء تُحذف
        foreach (var plan in await plans.Query().Where(p => p.Items.Any(i => i.SalesOrderId == orderId)).ToListAsync(ct))
        {
            plan.RemoveItemsOf(orderId);
            if (plan.Items.Count == 0)
                plans.Remove(plan);
        }
        foreach (var plan in await plans.Query().Where(p => p.PurchaseOrderId == orderId).ToListAsync(ct))
            plan.ClearPurchaseOrder();
    }
}
