namespace AlMamoun.Domain.Offers;

/// <summary>مادة مقدمة ضمن العرض. الجدول: SOOfferedItems000</summary>
public class SpecialOfferGift : Entity
{
    public Guid SpecialOfferId { get; private set; }  // SpecialOfferGUID
    public OfferItemType ItemType { get; private set; }
    public Guid ItemId { get; private set; }  // ItemGUID
    public bool IsIncludeGroups { get; private set; }
    public int Number { get; private set; }  // Number (float)
    public decimal Quantity { get; private set; }
    public int Unit { get; private set; }
    public int PriceKind { get; private set; }
    public int PriceType { get; private set; }
    public decimal Price { get; private set; }
    public Guid CurrencyId { get; private set; }  // CurrencyGUID
    public decimal CurrencyRate { get; private set; }  // CurrencyValue
    public bool IsBonus { get; private set; }
    public int DiscountType { get; private set; }
    public decimal Discount { get; private set; }

    private SpecialOfferGift() { }

    public SpecialOfferGift(Guid itemId)
    {
        ItemId = NotEmpty(itemId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        OfferItemType? itemType = null, bool? isIncludeGroups = null, decimal? quantity = null, int? unit = null,
        int? priceKind = null, int? priceType = null, decimal? price = null, Guid? currencyId = null,
        decimal? currencyRate = null, bool? isBonus = null, int? discountType = null, decimal? discount = null)
    {
        ItemType = itemType ?? ItemType;
        IsIncludeGroups = isIncludeGroups ?? IsIncludeGroups;
        Quantity = quantity ?? Quantity;
        Unit = unit ?? Unit;
        PriceKind = priceKind ?? PriceKind;
        PriceType = priceType ?? PriceType;
        Price = price ?? Price;
        CurrencyId = currencyId ?? CurrencyId;
        CurrencyRate = currencyRate ?? CurrencyRate;
        IsBonus = isBonus ?? IsBonus;
        DiscountType = discountType ?? DiscountType;
        Discount = discount ?? Discount;
    }

    internal void AttachTo(Guid parentId, int number)
    {
        SpecialOfferId = parentId;
        Number = number;
    }

    public void EnsureCanDelete(bool isUsed) =>
        Ensure(!isUsed, "MamE1066", Messages.OfferGiftInUse);
}
