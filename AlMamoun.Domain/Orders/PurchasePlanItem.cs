namespace AlMamoun.Domain.Orders;

/// <summary>مادة في خطة الشراء. الجدول: ppi000</summary>
public class PurchasePlanItem : Entity
{
    public Guid PurchasePlanId { get; private set; }  // PPOGuid
    public Guid SalesOrderId { get; private set; }  // SOGuid
    public Guid SpecialOfferItemId { get; private set; }  // SOIGuid
    public Guid MaterialId { get; private set; }  // MatGuid
    public int Type { get; private set; }
    public decimal Quantity { get; private set; }
    public int IsQuantityNotCalculated { get; private set; }
    public DateTime PreparationDate { get; private set; } = NoDate;

    private PurchasePlanItem() { }

    public PurchasePlanItem(Guid materialId)
    {
        MaterialId = NotEmpty(materialId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        Guid? salesOrderId = null, Guid? specialOfferItemId = null, int? type = null, decimal? quantity = null,
        int? isQuantityNotCalculated = null, DateTime? preparationDate = null)
    {
        SalesOrderId = salesOrderId ?? SalesOrderId;
        SpecialOfferItemId = specialOfferItemId ?? SpecialOfferItemId;
        Type = type ?? Type;
        Quantity = quantity ?? Quantity;
        IsQuantityNotCalculated = isQuantityNotCalculated ?? IsQuantityNotCalculated;
        PreparationDate = preparationDate ?? PreparationDate;
    }

    internal void AttachTo(Guid parentId)
    {
        PurchasePlanId = parentId;
    }
}
