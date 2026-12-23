namespace AlMamoun.Domain.Orders;

/// <summary>متلقي رسائل نمط الطلب. الجدول: OMSG000</summary>
public class OrderTypeMessageRecipient : AggregateRoot
{
    public Guid ParentId { get; private set; }  // ParentGuid
    public Guid ReceiverId { get; private set; }  // ReciverGUID

    private OrderTypeMessageRecipient() { }

    public OrderTypeMessageRecipient(Guid parentId)
    {
        ParentId = NotEmpty(parentId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(Guid? receiverId = null)
    {
        ReceiverId = receiverId ?? ReceiverId;
    }
}
