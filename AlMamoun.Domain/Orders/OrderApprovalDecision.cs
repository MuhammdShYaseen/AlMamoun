namespace AlMamoun.Domain.Orders;

/// <summary>قرار في موافقة على طلبية. القرارات لا تتغير، والأخير منها هو المعتمد. الجدول: OrderApprovalStates000</summary>
public class OrderApprovalDecision : AggregateRoot
{
    public int Number { get; private set; }
    /// <summary>الموافقة المطلوبة (OrderApprover)، أو موافقة المدير (OrderManagerApproval).</summary>
    public Guid ParentId { get; private set; }  // ParentGUID
    /// <summary>من اتخذ القرار، ولو كان بديلاً.</summary>
    public Guid UserId { get; private set; }  // UserGUID
    /// <summary>بطاقة البديل، لا البديل نفسه. المصدر: prcOrderInsertUserApprovalState.</summary>
    public Guid AlternativeCardId { get; private set; }  // AlternativeUserGUID
    public bool IsApproved { get; private set; }
    public DateTime OperationTime { get; private set; } = NoDate;
    public string ComputerName { get; private set; } = string.Empty;

    private OrderApprovalDecision() { }

    public OrderApprovalDecision(
        Guid parentId, Guid userId, bool isApproved, DateTime time, string computer, int number = 1, Guid alternativeCardId = default)
    {
        ParentId = NotEmpty(parentId);
        UserId = NotEmpty(userId);
        IsApproved = isApproved;
        OperationTime = time;
        ComputerName = Limit(computer, ComputerName, 500);
        Number = number;
        AlternativeCardId = alternativeCardId;
    }
}
