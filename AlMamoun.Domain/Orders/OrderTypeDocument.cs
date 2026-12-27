namespace AlMamoun.Domain.Orders;

/// <summary>وثيقة مطلوبة لنمط طلبيات. الجدول: ORDOCVS000</summary>
public class OrderTypeDocument : AggregateRoot
{
    public Guid TypeId { get; private set; }  // TypeGuid
    public Guid DocumentId { get; private set; }  // DocGuid
    /// <summary>صفر: لم تعد مطلوبة، ويبقى السطر لما أُنجز منها في الطلبيات السابقة.</summary>
    public int Selected { get; private set; }

    private OrderTypeDocument() { }

    public OrderTypeDocument(Guid typeId, Guid documentId)
    {
        TypeId = NotEmpty(typeId);
        DocumentId = NotEmpty(documentId);
        Select(true);
    }

    public void Select(bool isRequired) => Selected = isRequired ? 1 : 0;
}
