namespace AlMamoun.Domain.PointOfSale.Offers;

/// <summary>مادة في عرض نقاط البيع. الجدول: SpecialOfferDetails000</summary>
public class PosSpecialOfferItem : Entity
{
    public int Number { get; private set; }  // Number (float)
    public Guid ParentId { get; private set; }  // ParentID
    public Guid MaterialId { get; private set; }  // MatID
    public decimal Quantity { get; private set; }  // Qty
    public int Unit { get; private set; }
    public int Group { get; private set; }

    private PosSpecialOfferItem() { }

    public PosSpecialOfferItem(Guid materialId)
    {
        MaterialId = NotEmpty(materialId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(decimal? quantity = null, int? unit = null, int? group = null)
    {
        Quantity = quantity ?? Quantity;
        Unit = unit ?? Unit;
        Group = group ?? Group;
    }

    internal void AttachTo(Guid parentId, int number)
    {
        ParentId = parentId;
        Number = number;
    }
}
