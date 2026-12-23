namespace AlMamoun.Domain.PointOfSale.Offers;

/// <summary>مادة مقدمة في عرض نقاط البيع. الجدول: OfferedItems000</summary>
public class PosOfferedItem : Entity
{
    public int Number { get; private set; }  // Number (float)
    public Guid ParentId { get; private set; }  // ParentID
    public Guid MaterialId { get; private set; }  // MatID
    public decimal Quantity { get; private set; }  // Qty
    public int Unit { get; private set; }
    public decimal Price { get; private set; }
    public int PriceType { get; private set; }
    public decimal Discount { get; private set; }

    private PosOfferedItem() { }

    public PosOfferedItem(Guid materialId)
    {
        MaterialId = NotEmpty(materialId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        decimal? quantity = null, int? unit = null, decimal? price = null, int? priceType = null,
        decimal? discount = null)
    {
        Quantity = quantity ?? Quantity;
        Unit = unit ?? Unit;
        Price = price ?? Price;
        PriceType = priceType ?? PriceType;
        Discount = discount ?? Discount;
    }

    internal void AttachTo(Guid parentId, int number)
    {
        ParentId = parentId;
        Number = number;
    }
}
