namespace AlMamoun.Domain.Distribution.Orders;

/// <summary>مادة في طلبية الموزع. الجدول: DistOrdersDetails000</summary>
public class DistributorOrderItem : AggregateRoot
{
    public int Number { get; private set; }  // Number (float)
    public Guid ParentId { get; private set; }  // ParentGuid
    public Guid MaterialId { get; private set; }  // MatGuid
    public decimal Quantity { get; private set; }  // Qty
    public int Unit { get; private set; }  // Unity

    private DistributorOrderItem() { }

    public DistributorOrderItem(Guid parentId)
    {
        ParentId = NotEmpty(parentId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, Guid? materialId = null, decimal? quantity = null, int? unit = null)
    {
        Number = number ?? Number;
        MaterialId = materialId ?? MaterialId;
        Quantity = quantity ?? Quantity;
        Unit = unit ?? Unit;
    }
}
