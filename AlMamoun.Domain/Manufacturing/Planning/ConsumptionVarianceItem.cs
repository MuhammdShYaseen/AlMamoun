namespace AlMamoun.Domain.Manufacturing.Planning;

/// <summary>مادة أولية في محضر الانحراف. الجدول: expQtyRepDetails000</summary>
public class ConsumptionVarianceItem : Entity
{
    public Guid ParentId { get; private set; }  // parentGuid
    public Guid RawMaterialId { get; private set; }  // RawMatGuid
    public decimal ActualOutput { get; private set; }
    public decimal StandardOutput { get; private set; }  // StdOutput
    public decimal ExpectedQuantity { get; private set; }  // ExpQty
    public decimal InventoryQuantity { get; private set; }  // InventoryQty
    public decimal Deviance { get; private set; }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        Guid? rawMaterialId = null, decimal? actualOutput = null, decimal? standardOutput = null,
        decimal? expectedQuantity = null, decimal? inventoryQuantity = null, decimal? deviance = null)
    {
        RawMaterialId = rawMaterialId ?? RawMaterialId;
        ActualOutput = actualOutput ?? ActualOutput;
        StandardOutput = standardOutput ?? StandardOutput;
        ExpectedQuantity = expectedQuantity ?? ExpectedQuantity;
        InventoryQuantity = inventoryQuantity ?? InventoryQuantity;
        Deviance = deviance ?? Deviance;
    }

    internal void AttachTo(Guid parentId)
    {
        ParentId = parentId;
    }
}
