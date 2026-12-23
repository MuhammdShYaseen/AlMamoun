namespace AlMamoun.Domain.Orders;

/// <summary>مستخدم مطلوب موافقته على طلب. الجدول: OrderApprovals000</summary>
public class OrderApprover : AggregateRoot
{
    public int Number { get; private set; }
    public Guid OrderId { get; private set; }  // OrderGuid
    public Guid UserId { get; private set; }  // UserGuid

    private OrderApprover() { }

    public OrderApprover(Guid orderId, Guid userId)
    {
        OrderId = NotEmpty(orderId);
        UserId = NotEmpty(userId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(int? number = null)
    {
        Number = number ?? Number;
    }
}
