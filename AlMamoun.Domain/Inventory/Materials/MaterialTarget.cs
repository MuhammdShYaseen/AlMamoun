namespace AlMamoun.Domain.Inventory.Materials;

/// <summary>هدف مبيعات مادة في فترة. الجدول: MatTargets000</summary>
public class MaterialTarget : AggregateRoot
{
    public Guid MaterialId { get; private set; }  // mtGuid
    public Guid StoreId { get; private set; }  // stGuid
    public Guid BdpId { get; private set; }  // bdpGuid
    public decimal TargetQuantity { get; private set; }
    public decimal SalesPrice { get; private set; }
    public decimal TargetPrice { get; private set; }

    private MaterialTarget() { }

    public MaterialTarget(Guid materialId)
    {
        MaterialId = NotEmpty(materialId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        Guid? storeId = null, Guid? bdpId = null, decimal? targetQuantity = null, decimal? salesPrice = null,
        decimal? targetPrice = null)
    {
        StoreId = storeId ?? StoreId;
        BdpId = bdpId ?? BdpId;
        TargetQuantity = targetQuantity ?? TargetQuantity;
        SalesPrice = salesPrice ?? SalesPrice;
        TargetPrice = targetPrice ?? TargetPrice;
    }
}
