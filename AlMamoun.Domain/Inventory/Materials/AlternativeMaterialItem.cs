namespace AlMamoun.Domain.Inventory.Materials;

/// <summary>مادة ضمن بطاقة البدائل. الجدول: AlternativeMatsItems000</summary>
/// <remarks>لا يوجد عمود GUID في هذا الجدول: المعرّف Id غير مخزّن فيه.</remarks>
public class AlternativeMaterialItem : AggregateRoot
{
    public int Number { get; private set; }  // Number (float)
    public Guid AlternativeMaterialGroupId { get; private set; }  // AltMatsGuid
    public Guid MaterialId { get; private set; }  // MatGUID
    public decimal Quantity { get; private set; }  // Qty
    public int Unit { get; private set; }  // Unity (float)
    public decimal Price { get; private set; }

    private AlternativeMaterialItem() { }

    public AlternativeMaterialItem(Guid alternativeMaterialGroupId, Guid materialId)
    {
        AlternativeMaterialGroupId = NotEmpty(alternativeMaterialGroupId);
        MaterialId = NotEmpty(materialId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, decimal? quantity = null, int? unit = null, decimal? price = null)
    {
        Number = number ?? Number;
        Quantity = quantity ?? Quantity;
        Unit = unit ?? Unit;
        Price = price ?? Price;
    }
}
