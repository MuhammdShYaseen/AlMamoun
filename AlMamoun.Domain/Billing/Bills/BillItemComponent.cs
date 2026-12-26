using AlMamoun.Domain.Inventory.Materials;

namespace AlMamoun.Domain.Billing.Bills;

/// <summary>مكوّن مادة مجمّعة كما دخل في فاتورة تجميع بعينها، ولو تغيّرت بطاقة المادة لاحقاً. الجدول: bmd000</summary>
public class BillItemComponent : AggregateRoot
{
    public Guid MaterialId { get; private set; }  // MatGUID

    /// <summary>قلم المكوّن في فاتورة الإخراج.</summary>
    public Guid BillItemId { get; private set; }  // BiGUID
    public Guid ParentMaterialId { get; private set; }  // ParentMatGUID

    /// <summary>الكمية في وحدة أولى واحدة من المادة المجمّعة، كما في بطاقتها.</summary>
    public decimal Quantity { get; private set; }  // Qty
    public decimal BonusValue { get; private set; }  // BounsFld
    public MaterialUnit Unit { get; private set; }  // Unity

    /// <summary>كلفة وحدة المكوّن بالعملة الأساسية.</summary>
    public decimal Price { get; private set; }
    public decimal DiscountRatio { get; private set; }  // DiscRatio
    public decimal ExtraRatio { get; private set; }
    public string Notes { get; private set; } = string.Empty;
    public string Class { get; private set; } = string.Empty;
    public bool PrintInBill { get; private set; }  // bPrintInBill
    public bool PrintPriceInBill { get; private set; }  // bPrintPriceInBill

    /// <summary>قلم المادة المجمّعة في فاتورة الإدخال.</summary>
    public Guid BillItemParentId { get; private set; }  // BiParentGUID
    public bool IsFlexible { get; private set; }  // bFlexible
    public bool IsRequired { get; private set; }  // bRequired
    public bool SharedField { get; private set; }  // bSharedFld
    public Guid AssemblyInBillId { get; private set; }  // AssemInBillGuid

    private BillItemComponent() { }

    /// <param name="item">قلم المكوّن في فاتورة الإخراج.</param>
    /// <param name="assembled">قلم المادة المجمّعة في فاتورة الإدخال.</param>
    /// <param name="card">سطر المكوّن في بطاقة المادة، أو null إذا حلّ محل مكوّن آخر.</param>
    public BillItemComponent(BillItem item, BillItem assembled, decimal quantity, MaterialComponent? card)
    {
        MaterialId = item.MaterialId;
        BillItemId = item.Id;
        ParentMaterialId = assembled.MaterialId;
        BillItemParentId = assembled.Id;
        AssemblyInBillId = NotEmpty(assembled.BillId);
        Quantity = quantity;
        Unit = item.Unit;
        Price = item.Price;
        Notes = item.Notes[..Math.Min(item.Notes.Length, 250)];
        Class = item.ClassName;
        IsFlexible = card?.IsFlexible ?? true;
        IsRequired = card?.IsRequired ?? false;
        PrintInBill = card?.PrintInBill ?? false;
        PrintPriceInBill = card?.PrintPriceInBill ?? false;
        SharedField = card?.SharedField ?? false;
        BonusValue = card?.BonusValue ?? 0;
    }
}
