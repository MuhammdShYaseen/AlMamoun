namespace AlMamoun.Domain.Orders;

/// <summary>مستخدم تصله رسائل نمط طلبيات. الجدول: OMSG000</summary>
public class OrderTypeMessageRecipient : AggregateRoot
{
    /// <summary>النمط. مستنتج: لا يقرأ الجدولَ أي إجراء في القاعدة الأصلية إلا لنسخه.</summary>
    public Guid OrderTypeId { get; private set; }  // ParentGuid
    public Guid ReceiverId { get; private set; }  // ReciverGUID

    private OrderTypeMessageRecipient() { }

    public OrderTypeMessageRecipient(Guid orderTypeId, Guid receiverId)
    {
        OrderTypeId = NotEmpty(orderTypeId);
        ReceiverId = NotEmpty(receiverId);
    }
}
