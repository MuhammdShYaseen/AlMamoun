namespace AlMamoun.Domain.Orders;

/// <summary>ربط طلب بطلب أصل. الجدول: ORREL000</summary>
public class OrderRelation : AggregateRoot
{
    public Guid OrderId { get; private set; }  // ORGuid
    public Guid ParentOrderId { get; private set; }  // ParentGuid
    public Guid ParentOrderTypeId { get; private set; }  // OrParentTypeGuid
    public int OrderNumber { get; private set; }  // ORNumber
    public int ParentOrderNumber { get; private set; }  // ORParentNumber

    private OrderRelation() { }

    public OrderRelation(Guid orderId, Guid parentOrderId)
    {
        OrderId = NotEmpty(orderId);
        ParentOrderId = NotEmpty(parentOrderId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        Guid? parentOrderTypeId = null, int? orderNumber = null, int? parentOrderNumber = null)
    {
        ParentOrderTypeId = parentOrderTypeId ?? ParentOrderTypeId;
        OrderNumber = orderNumber ?? OrderNumber;
        ParentOrderNumber = parentOrderNumber ?? ParentOrderNumber;
    }
}
