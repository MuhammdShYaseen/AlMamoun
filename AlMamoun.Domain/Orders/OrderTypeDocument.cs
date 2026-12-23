namespace AlMamoun.Domain.Orders;

/// <summary>وثيقة مطلوبة لنمط طلب. الجدول: ORDOCVS000</summary>
public class OrderTypeDocument : AggregateRoot
{
    public Guid TypeId { get; private set; }  // TypeGuid
    public Guid DocumentId { get; private set; }  // DocGuid
    public int Selected { get; private set; }

    private OrderTypeDocument() { }

    public OrderTypeDocument(Guid typeId, Guid documentId)
    {
        TypeId = NotEmpty(typeId);
        DocumentId = NotEmpty(documentId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(int? selected = null)
    {
        Selected = selected ?? Selected;
    }
}
