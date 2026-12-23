namespace AlMamoun.Domain.Orders;

/// <summary>إنجاز وثيقة لطلب. الجدول: DOCACH000</summary>
public class OrderDocumentAchievement : AggregateRoot
{
    public Guid TypeId { get; private set; }  // TypeGuid
    public Guid OrderId { get; private set; }  // OrderGuid
    public Guid DocumentId { get; private set; }  // DocGuid
    public int Achieved { get; private set; }
    public string Path { get; private set; } = string.Empty;

    private OrderDocumentAchievement() { }

    public OrderDocumentAchievement(Guid orderId, Guid documentId)
    {
        OrderId = NotEmpty(orderId);
        DocumentId = NotEmpty(documentId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(Guid? typeId = null, int? achieved = null, string? path = null)
    {
        TypeId = typeId ?? TypeId;
        Achieved = achieved ?? Achieved;
        Path = Limit(path, Path, 250);
    }
}
