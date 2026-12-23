namespace AlMamoun.Domain.PointOfSale.Orders;

/// <summary>مادة في طلب نقطة البيع. الجدول: POSOrderItems000</summary>
public class PosOrderItem : Entity
{
    public int Number { get; private set; }  // Number (float)
    public Guid MaterialId { get; private set; }  // MatID
    public int Type { get; private set; }
    public decimal Quantity { get; private set; }  // Qty
    public decimal MaterialPrice { get; private set; }  // MatPrice
    public decimal VatValue { get; private set; }  // VATValue
    public decimal Price { get; private set; }
    public int PriceType { get; private set; }
    public int Unit { get; private set; }  // Unity
    public int State { get; private set; }
    public decimal Discount { get; private set; }
    public decimal Added { get; private set; }
    public decimal Tax { get; private set; }
    public Guid ParentId { get; private set; }  // ParentID
    public Guid ItemParentId { get; private set; }  // ItemParentID
    public Guid SalesmanId { get; private set; }  // SalesmanID
    public int PrinterId { get; private set; }  // PrinterID
    public DateTime ExpirationDate { get; private set; } = NoDate;
    public DateTime ProductionDate { get; private set; } = NoDate;
    public Guid AccountId { get; private set; }  // AccountID
    public Guid BillType { get; private set; }
    public string Note { get; private set; } = string.Empty;
    public Guid SpecialOfferId { get; private set; }  // SpecialOfferID
    public int SpecialOfferIndex { get; private set; }
    public int OfferedItem { get; private set; }
    public int IsPrinted { get; private set; }
    public string SerialNumber { get; private set; } = string.Empty;
    public int DiscountType { get; private set; }
    public string ClassNumber { get; private set; } = string.Empty;  // ClassPtr

    private PosOrderItem() { }

    public PosOrderItem(Guid materialId)
    {
        MaterialId = NotEmpty(materialId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? type = null, decimal? quantity = null, decimal? materialPrice = null, decimal? vatValue = null,
        decimal? price = null, int? priceType = null, int? unit = null, int? state = null, decimal? discount = null,
        decimal? added = null, decimal? tax = null, Guid? itemParentId = null, Guid? salesmanId = null,
        int? printerId = null, DateTime? expirationDate = null, DateTime? productionDate = null,
        Guid? accountId = null, Guid? billType = null, string? note = null, Guid? specialOfferId = null,
        int? specialOfferIndex = null, int? offeredItem = null, int? isPrinted = null, string? serialNumber = null,
        int? discountType = null, string? classNumber = null)
    {
        Type = type ?? Type;
        Quantity = quantity ?? Quantity;
        MaterialPrice = materialPrice ?? MaterialPrice;
        VatValue = vatValue ?? VatValue;
        Price = price ?? Price;
        PriceType = priceType ?? PriceType;
        Unit = unit ?? Unit;
        State = state ?? State;
        Discount = discount ?? Discount;
        Added = added ?? Added;
        Tax = tax ?? Tax;
        ItemParentId = itemParentId ?? ItemParentId;
        SalesmanId = salesmanId ?? SalesmanId;
        PrinterId = printerId ?? PrinterId;
        ExpirationDate = expirationDate ?? ExpirationDate;
        ProductionDate = productionDate ?? ProductionDate;
        AccountId = accountId ?? AccountId;
        BillType = billType ?? BillType;
        Note = Limit(note, Note, 250);
        SpecialOfferId = specialOfferId ?? SpecialOfferId;
        SpecialOfferIndex = specialOfferIndex ?? SpecialOfferIndex;
        OfferedItem = offeredItem ?? OfferedItem;
        IsPrinted = isPrinted ?? IsPrinted;
        SerialNumber = Limit(serialNumber, SerialNumber, 100);
        DiscountType = discountType ?? DiscountType;
        ClassNumber = Limit(classNumber, ClassNumber, 250);
    }

    internal void AttachTo(Guid parentId, int number)
    {
        ParentId = parentId;
        Number = number;
    }
}
