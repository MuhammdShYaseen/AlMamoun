namespace AlMamoun.Domain.Inventory.Materials;

/// <summary>هدف مبيعات مادة في مستودع وفترة. الجدول: MatTargets000</summary>
public class MaterialTarget : AggregateRoot
{
    public Guid MaterialId { get; private set; }  // mtGuid
    public Guid StoreId { get; private set; }  // stGuid
    public Guid PeriodId { get; private set; }  // bdpGuid
    public decimal TargetQuantity { get; private set; }
    public decimal SalesPrice { get; private set; }
    public decimal TargetPrice { get; private set; }

    private MaterialTarget() { }

    public MaterialTarget(Guid materialId, Guid storeId, Guid periodId)
    {
        MaterialId = NotEmpty(materialId);
        StoreId = NotEmpty(storeId);
        PeriodId = NotEmpty(periodId);
    }

    public void Update(decimal targetQuantity, decimal salesPrice, decimal targetPrice)
    {
        Ensure(targetQuantity >= 0 && salesPrice >= 0 && targetPrice >= 0, "MaterialTarget", Messages.TargetNegative);
        TargetQuantity = targetQuantity;
        SalesPrice = salesPrice;
        TargetPrice = targetPrice;
    }
}
