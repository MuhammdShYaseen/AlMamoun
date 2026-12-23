namespace AlMamoun.Domain.Inventory.Materials;

/// <summary>باركود إضافي لمادة. الجدول: MatExBarcode000</summary>
public class MaterialBarcode : AggregateRoot
{
    public int Number { get; private set; }
    public Guid MaterialId { get; private set; }  // MatGuid
    public int MaterialUnit { get; private set; }  // MatUnit
    public string Barcode { get; private set; } = string.Empty;
    public int IsDefault { get; private set; }

    private MaterialBarcode() { }

    public MaterialBarcode(Guid materialId)
    {
        MaterialId = NotEmpty(materialId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, int? materialUnit = null, string? barcode = null, int? isDefault = null)
    {
        Number = number ?? Number;
        MaterialUnit = materialUnit ?? MaterialUnit;
        Barcode = Limit(barcode, Barcode, 250);
        IsDefault = isDefault ?? IsDefault;
    }
}
