using AlMamoun.Domain.Billing.Bills;

namespace AlMamoun.Domain.Orders;

/// <summary>طلبية مقسّمة من طلبية أصل. الجدول: ORREL000</summary>
public class OrderRelation : AggregateRoot
{
    public Guid OrderId { get; private set; }  // ORGuid
    public Guid ParentOrderId { get; private set; }  // ParentGuid
    public Guid ParentOrderTypeId { get; private set; }  // OrParentTypeGuid
    public int OrderNumber { get; private set; }  // ORNumber
    public int ParentOrderNumber { get; private set; }  // ORParentNumber

    private OrderRelation() { }

    public OrderRelation(Bill order, Bill parent)
    {
        (OrderId, OrderNumber) = (order.Id, order.Number);
        (ParentOrderId, ParentOrderTypeId, ParentOrderNumber) = (parent.Id, parent.BillTypeId, parent.Number);
    }
}
