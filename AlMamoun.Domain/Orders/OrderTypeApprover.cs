namespace AlMamoun.Domain.Orders;

/// <summary>مستخدم موافق على نمط طلب. الجدول: USRAPP000</summary>
public class OrderTypeApprover : AggregateRoot
{
    public Guid OrderTypeId { get; private set; }  // ParentGuid
    public Guid UserId { get; private set; }  // UserGUID
    public int Order { get; private set; }

    private OrderTypeApprover() { }

    public OrderTypeApprover(Guid orderTypeId, Guid userId)
    {
        OrderTypeId = NotEmpty(orderTypeId);
        UserId = NotEmpty(userId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(int? order = null)
    {
        Order = order ?? Order;
    }
}
