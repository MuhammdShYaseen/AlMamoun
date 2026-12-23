namespace AlMamoun.Domain.Orders;

/// <summary>موافقة مدير على طلب. الجدول: MGRAPP000</summary>
public class OrderManagerApproval : AggregateRoot
{
    public Guid UserId { get; private set; }  // UserGUID
    public Guid OrderId { get; private set; }  // OrderGUID
    public DateTime ApprovalDate { get; private set; } = NoDate;

    private OrderManagerApproval() { }

    public OrderManagerApproval(Guid orderId, Guid userId)
    {
        OrderId = NotEmpty(orderId);
        UserId = NotEmpty(userId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(DateTime? approvalDate = null)
    {
        ApprovalDate = approvalDate ?? ApprovalDate;
    }
}
