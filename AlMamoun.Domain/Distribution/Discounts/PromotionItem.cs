namespace AlMamoun.Domain.Distribution.Discounts;

/// <summary>مادة في العرض الترويجي. الجدول: DistPromotionsDetail000</summary>
public class PromotionItem : Entity
{
    public int Number { get; private set; }
    public Guid ParentId { get; private set; }  // ParentGUID
    public Guid MaterialId { get; private set; }  // MatGUID
    public decimal Quantity { get; private set; }  // Qty
    public int Type { get; private set; }
    public int Unit { get; private set; }  // Unity
    public int MaterialType { get; private set; }  // MatType

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        Guid? materialId = null, decimal? quantity = null, int? type = null, int? unit = null,
        int? materialType = null)
    {
        MaterialId = materialId ?? MaterialId;
        Quantity = quantity ?? Quantity;
        Type = type ?? Type;
        Unit = unit ?? Unit;
        MaterialType = materialType ?? MaterialType;
    }

    internal void AttachTo(Guid parentId, int number)
    {
        ParentId = parentId;
        Number = number;
    }
}
