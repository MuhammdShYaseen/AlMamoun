namespace AlMamoun.Domain.Restaurant.Orders;

/// <summary>مادة في طلب ملغى. الجدول: RestDeletedOrderItems000</summary>
public class RestaurantCanceledOrderItem : Entity
{
    public int Number { get; private set; }  // Number (float)
    public int State { get; private set; }
    public int Type { get; private set; }
    public decimal Quantity { get; private set; }  // Qty
    public decimal MaterialPrice { get; private set; }  // MatPrice
    public decimal Price { get; private set; }
    public int PriceType { get; private set; }
    public int Unit { get; private set; }  // Unity
    public Guid MaterialId { get; private set; }  // MatID
    public decimal Discount { get; private set; }
    public decimal Added { get; private set; }
    public decimal Tax { get; private set; }
    public Guid ParentId { get; private set; }  // ParentID
    public Guid ItemParentId { get; private set; }  // ItemParentID
    public Guid KitchenId { get; private set; }  // KitchenID
    public int PrinterId { get; private set; }  // PrinterID
    public Guid AccountId { get; private set; }  // AccountID
    public string Note { get; private set; } = string.Empty;
    public Guid SpecialOfferId { get; private set; }  // SpecialOfferID
    public int SpecialOfferIndex { get; private set; }
    public int OfferedItem { get; private set; }
    public int IsPrinted { get; private set; }
    public Guid BillType { get; private set; }

    private RestaurantCanceledOrderItem() { }

    public RestaurantCanceledOrderItem(Guid materialId)
    {
        MaterialId = NotEmpty(materialId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? state = null, int? type = null, decimal? quantity = null, decimal? materialPrice = null,
        decimal? price = null, int? priceType = null, int? unit = null, decimal? discount = null,
        decimal? added = null, decimal? tax = null, Guid? itemParentId = null, Guid? kitchenId = null,
        int? printerId = null, Guid? accountId = null, string? note = null, Guid? specialOfferId = null,
        int? specialOfferIndex = null, int? offeredItem = null, int? isPrinted = null, Guid? billType = null)
    {
        State = state ?? State;
        Type = type ?? Type;
        Quantity = quantity ?? Quantity;
        MaterialPrice = materialPrice ?? MaterialPrice;
        Price = price ?? Price;
        PriceType = priceType ?? PriceType;
        Unit = unit ?? Unit;
        Discount = discount ?? Discount;
        Added = added ?? Added;
        Tax = tax ?? Tax;
        ItemParentId = itemParentId ?? ItemParentId;
        KitchenId = kitchenId ?? KitchenId;
        PrinterId = printerId ?? PrinterId;
        AccountId = accountId ?? AccountId;
        Note = Limit(note, Note, 250);
        SpecialOfferId = specialOfferId ?? SpecialOfferId;
        SpecialOfferIndex = specialOfferIndex ?? SpecialOfferIndex;
        OfferedItem = offeredItem ?? OfferedItem;
        IsPrinted = isPrinted ?? IsPrinted;
        BillType = billType ?? BillType;
    }

    internal void AttachTo(Guid parentId, int number)
    {
        ParentId = parentId;
        Number = number;
    }
}
