namespace AlMamoun.Domain.Billing.Bills;

/// <summary>مكوّن مادة مجمّعة في الفاتورة. الجدول: bmd000</summary>
public class BillItemComponent : AggregateRoot
{
    public Guid MaterialId { get; private set; }  // MatGUID
    public Guid BillItemId { get; private set; }  // BiGUID
    public Guid ParentMaterialId { get; private set; }  // ParentMatGUID
    public decimal Quantity { get; private set; }  // Qty
    public decimal BonusValue { get; private set; }  // BounsFld
    public int Unit { get; private set; }  // Unity
    public decimal Price { get; private set; }
    public decimal DiscountRatio { get; private set; }  // DiscRatio
    public decimal ExtraRatio { get; private set; }
    public string Notes { get; private set; } = string.Empty;
    public string Class { get; private set; } = string.Empty;
    public int PrintInBill { get; private set; }  // bPrintInBill
    public int PrintPriceInBill { get; private set; }  // bPrintPriceInBill
    public Guid BillItemParentId { get; private set; }  // BiParentGUID
    public int Flexible { get; private set; }  // bFlexible
    public int Required { get; private set; }  // bRequired
    public int SharedField { get; private set; }  // bSharedFld
    public Guid AssemblyInBillId { get; private set; }  // AssemInBillGuid

    private BillItemComponent() { }

    public BillItemComponent(Guid billItemId, Guid materialId)
    {
        BillItemId = NotEmpty(billItemId);
        MaterialId = NotEmpty(materialId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        Guid? parentMaterialId = null, decimal? quantity = null, decimal? bonusValue = null, int? unit = null,
        decimal? price = null, decimal? discountRatio = null, decimal? extraRatio = null, string? notes = null,
        string? @class = null, int? printInBill = null, int? printPriceInBill = null, Guid? billItemParentId = null,
        int? flexible = null, int? required = null, int? sharedField = null, Guid? assemblyInBillId = null)
    {
        ParentMaterialId = parentMaterialId ?? ParentMaterialId;
        Quantity = quantity ?? Quantity;
        BonusValue = bonusValue ?? BonusValue;
        Unit = unit ?? Unit;
        Price = price ?? Price;
        DiscountRatio = discountRatio ?? DiscountRatio;
        ExtraRatio = extraRatio ?? ExtraRatio;
        Notes = Limit(notes, Notes, 250);
        Class = Limit(@class, Class, 250);
        PrintInBill = printInBill ?? PrintInBill;
        PrintPriceInBill = printPriceInBill ?? PrintPriceInBill;
        BillItemParentId = billItemParentId ?? BillItemParentId;
        Flexible = flexible ?? Flexible;
        Required = required ?? Required;
        SharedField = sharedField ?? SharedField;
        AssemblyInBillId = assemblyInBillId ?? AssemblyInBillId;
    }
}
