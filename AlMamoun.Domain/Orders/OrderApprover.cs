namespace AlMamoun.Domain.Orders;

/// <summary>مستخدم مطلوب موافقته على طلبية. الجدول: OrderApprovals000</summary>
public class OrderApprover : AggregateRoot
{
    /// <summary>ترتيبه في النمط.</summary>
    public int Number { get; private set; }
    public Guid OrderId { get; private set; }  // OrderGuid
    public Guid UserId { get; private set; }  // UserGuid

    private OrderApprover() { }

    public OrderApprover(Guid orderId, Guid userId, int number)
    {
        OrderId = NotEmpty(orderId);
        UserId = NotEmpty(userId);
        Number = number;
    }

    public void MoveTo(int number) => Number = number;
}
