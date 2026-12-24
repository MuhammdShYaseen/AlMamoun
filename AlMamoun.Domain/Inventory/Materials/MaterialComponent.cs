namespace AlMamoun.Domain.Inventory.Materials;

/// <summary>مكوّن في مادة مجمّعة. الجدول: md000</summary>
public class MaterialComponent : AggregateRoot
{
    public int Number { get; private set; }  // Number (float)
    public Guid ParentId { get; private set; }  // ParentGUID
    public Guid MaterialId { get; private set; }  // MatGUID
    public decimal Quantity { get; private set; }  // Qty
    public MaterialUnit Unit { get; private set; }  // Unity

    /// <summary>يمكن استبداله أو تغيير كميته في الفاتورة.</summary>
    public bool IsFlexible { get; private set; }  // bFlexible
    public bool IsRequired { get; private set; }  // bRequired
    public bool PrintInBill { get; private set; }  // bPrintInBill
    public bool PrintPriceInBill { get; private set; }  // bPrintPriceInBill
    public bool SharedField { get; private set; }  // bSharedFld
    public decimal BonusValue { get; private set; }  // BounsFld

    private MaterialComponent() { }

    public MaterialComponent(
        Guid parentId, Material material, int number, decimal quantity, MaterialUnit unit, bool isFlexible = false,
        bool isRequired = false, bool printInBill = false, bool printPriceInBill = false, bool sharedField = false, decimal bonusValue = 0)
    {
        material.EnsureHasUnit(unit);
        material.EnsureQuantity(quantity);
        ParentId = NotEmpty(parentId);
        MaterialId = material.Id;
        Number = number;
        Quantity = quantity;
        Unit = unit;
        IsFlexible = isFlexible;
        IsRequired = isRequired;
        PrintInBill = printInBill;
        PrintPriceInBill = printPriceInBill;
        SharedField = sharedField;
        BonusValue = bonusValue;
    }

    /// <summary>المادة لا تدخل في تركيب نفسها، مباشرة أو عبر مكوّناتها.</summary>
    /// <param name="componentsOf">مكوّنات أي مادة أخرى.</param>
    public static void EnsureNoCycle(Material material, IEnumerable<Guid> componentIds, Func<Guid, IEnumerable<Guid>> componentsOf) =>
        Ensure(Hierarchy.Expand(componentIds, componentsOf).All(c => c.Id != material.Id), "CompositeItems", Messages.CompositeItemCycle, material);
}
