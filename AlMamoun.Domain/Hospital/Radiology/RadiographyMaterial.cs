namespace AlMamoun.Domain.Hospital.Radiology;

/// <summary>مادة مستهلكة في الأشعة. الجدول: HosRadioGraphyMats000</summary>
public class RadiographyMaterial : Entity
{
    public Guid ParentId { get; private set; }  // ParentGUID
    public Guid MaterialId { get; private set; }  // MatGUID
    public decimal Price { get; private set; }
    public decimal Quantity { get; private set; }  // Qty
    public string Description { get; private set; } = string.Empty;  // Desc
    public int Type { get; private set; }
    public int Unit { get; private set; }  // Unity (float)
    public Guid StoreId { get; private set; }  // StoreGUID

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        Guid? materialId = null, decimal? price = null, decimal? quantity = null, string? description = null,
        int? type = null, int? unit = null, Guid? storeId = null)
    {
        MaterialId = materialId ?? MaterialId;
        Price = price ?? Price;
        Quantity = quantity ?? Quantity;
        Description = Limit(description, Description, 100);
        Type = type ?? Type;
        Unit = unit ?? Unit;
        StoreId = storeId ?? StoreId;
    }

    internal void AttachTo(Guid parentId)
    {
        ParentId = parentId;
    }
}
