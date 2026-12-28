namespace AlMamoun.Domain.Orders;

/// <summary>نمط طلبيات ينوب فيه البديل. الجدول: OrderAlternativeUserTypes000</summary>
public class OrderAlternativeUserType : Entity
{
    public Guid ParentId { get; private set; }  // ParentGUID
    public Guid OrderTypeId { get; private set; }  // OrderTypeGUID

    private OrderAlternativeUserType() { }

    internal OrderAlternativeUserType(Guid parentId, Guid orderTypeId)
    {
        ParentId = parentId;
        OrderTypeId = NotEmpty(orderTypeId);
    }
}
