namespace AlMamoun.Domain.Orders;

/// <summary>نمط طلب مسموح للبديل. الجدول: OrderAlternativeUserTypes000</summary>
public class OrderAlternativeUserType : Entity
{
    public Guid ParentId { get; private set; }  // ParentGUID
    public Guid OrderTypeId { get; private set; }  // OrderTypeGUID

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(Guid? orderTypeId = null)
    {
        OrderTypeId = orderTypeId ?? OrderTypeId;
    }

    internal void AttachTo(Guid parentId)
    {
        ParentId = parentId;
    }
}
