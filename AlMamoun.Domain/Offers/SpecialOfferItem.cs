namespace AlMamoun.Domain.Offers;

/// <summary>مادة يشملها العرض. الجدول: SOItems000</summary>
public class SpecialOfferItem : Entity
{
    public Guid SpecialOfferId { get; private set; }  // SpecialOfferGUID
    public OfferItemType ItemType { get; private set; }
    public Guid ItemId { get; private set; }  // ItemGUID
    public bool IsSpecified { get; private set; }
    public bool IsIncludeGroups { get; private set; }
    public int Number { get; private set; }
    public decimal Quantity { get; private set; }
    public int Unit { get; private set; }
    public int PriceKind { get; private set; }
    public int PriceType { get; private set; }
    public decimal Price { get; private set; }
    public int DiscountType { get; private set; }
    public decimal Discount { get; private set; }
    public Guid OfferedItemId { get; private set; }  // OfferedItemGUID
    public decimal BonusQuantity { get; private set; }
    public decimal DiscountRatio { get; private set; }

    private SpecialOfferItem() { }

    public SpecialOfferItem(Guid itemId)
    {
        ItemId = NotEmpty(itemId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        OfferItemType? itemType = null, bool? isSpecified = null, bool? isIncludeGroups = null,
        decimal? quantity = null, int? unit = null, int? priceKind = null, int? priceType = null,
        decimal? price = null, int? discountType = null, decimal? discount = null, Guid? offeredItemId = null,
        decimal? bonusQuantity = null, decimal? discountRatio = null)
    {
        ItemType = itemType ?? ItemType;
        IsSpecified = isSpecified ?? IsSpecified;
        IsIncludeGroups = isIncludeGroups ?? IsIncludeGroups;
        Quantity = quantity ?? Quantity;
        Unit = unit ?? Unit;
        PriceKind = priceKind ?? PriceKind;
        PriceType = priceType ?? PriceType;
        Price = price ?? Price;
        DiscountType = discountType ?? DiscountType;
        Discount = discount ?? Discount;
        OfferedItemId = offeredItemId ?? OfferedItemId;
        BonusQuantity = bonusQuantity ?? BonusQuantity;
        DiscountRatio = discountRatio ?? DiscountRatio;
    }

    internal void AttachTo(Guid parentId, int number)
    {
        SpecialOfferId = parentId;
        Number = number;
    }

    public void EnsureCanDelete(bool isUsed) =>
        Ensure(!isUsed, "MamE1065", Messages.OfferItemInUse);
}
