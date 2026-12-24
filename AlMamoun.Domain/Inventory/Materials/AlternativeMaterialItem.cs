namespace AlMamoun.Domain.Inventory.Materials;

/// <summary>مادة ضمن بطاقة البدائل. الجدول: AlternativeMatsItems000</summary>
/// <remarks>لا يوجد عمود GUID في هذا الجدول: المعرّف Id غير مخزّن فيه، والرقم هو المفتاح، فلا يتكرر بين البطاقات.</remarks>
public class AlternativeMaterialItem : AggregateRoot
{
    public int Number { get; private set; }  // Number (float)
    public Guid AlternativeMaterialGroupId { get; private set; }  // AltMatsGuid
    public Guid MaterialId { get; private set; }  // MatGUID
    /// <summary>الكمية التي تكافئ كميات بقية مواد البطاقة.</summary>
    public decimal Quantity { get; private set; }  // Qty
    public MaterialUnit Unit { get; private set; }  // Unity (float)
    public decimal Price { get; private set; }

    private AlternativeMaterialItem() { }

    public AlternativeMaterialItem(
        Guid alternativeMaterialGroupId, Material material, int number, decimal quantity, MaterialUnit unit, decimal price)
    {
        material.EnsureHasUnit(unit);
        material.EnsureQuantity(quantity);
        Ensure(price >= 0, "MaterialPrice", Messages.PriceNegative, material);
        AlternativeMaterialGroupId = NotEmpty(alternativeMaterialGroupId);
        MaterialId = material.Id;
        Number = number;
        Quantity = quantity;
        Unit = unit;
        Price = price;
    }
}
