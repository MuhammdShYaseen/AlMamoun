namespace AlMamoun.Domain.Orders;

/// <summary>قرار موافقة على طلب. الجدول: OrderApprovalStates000</summary>
public class OrderApprovalDecision : AggregateRoot
{
    public int Number { get; private set; }
    public Guid ParentId { get; private set; }  // ParentGUID
    public Guid UserId { get; private set; }  // UserGUID
    public Guid AlternativeUserId { get; private set; }  // AlternativeUserGUID
    public bool IsApproved { get; private set; }
    public DateTime OperationTime { get; private set; } = NoDate;
    public string ComputerName { get; private set; } = string.Empty;

    private OrderApprovalDecision() { }

    public OrderApprovalDecision(Guid parentId, Guid userId)
    {
        ParentId = NotEmpty(parentId);
        UserId = NotEmpty(userId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, Guid? alternativeUserId = null, bool? isApproved = null, DateTime? operationTime = null,
        string? computerName = null)
    {
        Number = number ?? Number;
        AlternativeUserId = alternativeUserId ?? AlternativeUserId;
        IsApproved = isApproved ?? IsApproved;
        OperationTime = operationTime ?? OperationTime;
        ComputerName = Limit(computerName, ComputerName, 500);
    }
}
