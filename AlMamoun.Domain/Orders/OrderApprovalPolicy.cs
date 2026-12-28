namespace AlMamoun.Domain.Orders;

/// <summary>حالة الموافقات على الطلب. المصدر: fnOrderApprovalState و trg_bu000_CheckConstraints_orders.</summary>
public static class OrderApprovalPolicy
{
    /// <param name="requiredApprovers">عدد المستخدمين المطلوب موافقتهم.</param>
    /// <param name="approvedCount">عدد من وافق منهم.</param>
    /// <param name="approvedByManager">موافقة مدير المبيعات أو المشتريات تغني عن بقية الموافقات.</param>
    public static OrderApprovalState GetState(int requiredApprovers, int approvedCount, bool approvedByManager)
    {
        if (approvedByManager)
            return OrderApprovalState.FullyApproved;
        if (requiredApprovers == 0)
            return OrderApprovalState.NotRequired;
        if (approvedCount == 0)
            return OrderApprovalState.NotApproved;
        return approvedCount >= requiredApprovers ? OrderApprovalState.FullyApproved : OrderApprovalState.PartiallyApproved;
    }

    /// <summary>آخر قرار للمستخدم هو المعتمد، لأنه قد يوافق ثم يلغي موافقته. المصدر: fnOrderUserIsApproved.</summary>
    public static OrderApprovalDecision? Last(IEnumerable<OrderApprovalDecision> decisions) =>
        decisions.MaxBy(d => (d.OperationTime, d.Number));

    public static bool IsApproved(IEnumerable<OrderApprovalDecision> decisions) => Last(decisions)?.IsApproved ?? false;

    /// <summary>لا تُحضّر الطلبية ولا تُسلّم قبل اكتمال موافقاتها. المصدر: repDeleverOrder و repPrepareOrders.</summary>
    public static void EnsureCanDeliver(OrderApprovalState state, int orderNumber)
    {
        if (state is not (OrderApprovalState.FullyApproved or OrderApprovalState.NotRequired))
            throw new DomainException("OrderNotApproved", Messages.OrderNotApproved, orderNumber);
    }

    public static void EnsureCanModify(OrderApprovalState state, bool userCanModifyPartiallyApproved)
    {
        if (state == OrderApprovalState.PartiallyApproved && !userCanModifyPartiallyApproved)
            throw new DomainException("MamE0060", Messages.OrderModifyNotAllowed);
    }

    public static void EnsureCanDelete(OrderApprovalState state, bool userCanDeletePartiallyApproved)
    {
        if (state == OrderApprovalState.PartiallyApproved && !userCanDeletePartiallyApproved)
            throw new DomainException("MamE0061", Messages.OrderDeleteNotAllowed);
    }
}
