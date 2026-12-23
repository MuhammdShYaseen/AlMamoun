namespace AlMamoun.Domain.Inventory.Materials;

/// <summary>مكوّن في مادة مجمّعة. الجدول: md000</summary>
public class MaterialComponent : AggregateRoot
{
    public int Number { get; private set; }  // Number (float)
    public Guid ParentId { get; private set; }  // ParentGUID
    public Guid MaterialId { get; private set; }  // MatGUID
    public decimal Quantity { get; private set; }  // Qty
    public int Unit { get; private set; }  // Unity
    public int Flexible { get; private set; }  // bFlexible
    public int Required { get; private set; }  // bRequired
    public int PrintInBill { get; private set; }  // bPrintInBill
    public int PrintPriceInBill { get; private set; }  // bPrintPriceInBill
    public int SharedField { get; private set; }  // bSharedFld
    public decimal BonusValue { get; private set; }  // BounsFld

    private MaterialComponent() { }

    public MaterialComponent(Guid parentId)
    {
        ParentId = NotEmpty(parentId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, Guid? materialId = null, decimal? quantity = null, int? unit = null, int? flexible = null,
        int? required = null, int? printInBill = null, int? printPriceInBill = null, int? sharedField = null,
        decimal? bonusValue = null)
    {
        Number = number ?? Number;
        MaterialId = materialId ?? MaterialId;
        Quantity = quantity ?? Quantity;
        Unit = unit ?? Unit;
        Flexible = flexible ?? Flexible;
        Required = required ?? Required;
        PrintInBill = printInBill ?? PrintInBill;
        PrintPriceInBill = printPriceInBill ?? PrintPriceInBill;
        SharedField = sharedField ?? SharedField;
        BonusValue = bonusValue ?? BonusValue;
    }
}
