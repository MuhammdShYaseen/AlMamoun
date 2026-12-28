namespace AlMamoun.Domain.Orders;

/// <summary>مستخدم تلزم موافقته على طلبيات النمط. الجدول: USRAPP000</summary>
public class OrderTypeApprover : AggregateRoot
{
    public Guid OrderTypeId { get; private set; }  // ParentGuid
    public Guid UserId { get; private set; }  // UserGUID
    public int Order { get; private set; }

    private OrderTypeApprover() { }

    public OrderTypeApprover(Guid orderTypeId, Guid userId, int order)
    {
        OrderTypeId = NotEmpty(orderTypeId);
        UserId = NotEmpty(userId);
        Order = order;
    }

    public void MoveTo(int order) => Order = order;
}
