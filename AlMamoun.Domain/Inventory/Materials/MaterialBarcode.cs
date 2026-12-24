namespace AlMamoun.Domain.Inventory.Materials;

/// <summary>باركود لمادة. الجدول: MatExBarcode000</summary>
/// <remarks>يحتوي الجدول كل باركودات المادة: الأساسية الموجودة في بطاقتها، والإضافية. المصدر: prcInsertMainBarcodeIntoExtended.</remarks>
public class MaterialBarcode : AggregateRoot
{
    public int Number { get; private set; }
    public Guid MaterialId { get; private set; }  // MatGuid
    public MaterialUnit MaterialUnit { get; private set; }  // MatUnit
    public string Barcode { get; private set; } = string.Empty;

    /// <summary>هو نفسه باركود الوحدة في بطاقة المادة.</summary>
    public bool IsDefault { get; private set; }

    private MaterialBarcode() { }

    public MaterialBarcode(Guid materialId, string barcode, MaterialUnit unit, bool isDefault = false)
    {
        MaterialId = NotEmpty(materialId);
        Barcode = NotBlank(barcode, Barcode, 250);
        SetUnit(unit, isDefault);
    }

    public void SetUnit(MaterialUnit unit, bool isDefault)
    {
        MaterialUnit = unit;
        IsDefault = isDefault;
    }
}
