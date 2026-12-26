namespace AlMamoun.Domain.Offers;

/// <summary>مادة مقدمة ضمن العرض. الجدول: SOOfferedItems000</summary>
public class SpecialOfferGift : Entity, IOfferLine
{
    public Guid SpecialOfferId { get; private set; }  // SpecialOfferGUID
    public OfferItemType ItemType { get; private set; }

    /// <summary>الفارغ في عرض الهدايا يعني المادة المشتراة نفسها.</summary>
    public Guid ItemId { get; private set; }  // ItemGUID
    public bool IsIncludeGroups { get; private set; }
    public int Number { get; private set; }  // Number (float)
    public decimal Quantity { get; private set; }
    public OfferUnit Unit { get; private set; } = OfferUnit.First;
    public OfferPriceKind PriceKind { get; private set; }
    public EntryPriceSource PriceType { get; private set; }

    /// <summary>سعر وحدة الهدية بعملتها.</summary>
    public decimal Price { get; private set; }
    public Guid CurrencyId { get; private set; }  // CurrencyGUID
    public decimal CurrencyRate { get; private set; }  // CurrencyValue

    /// <summary>تُسجّل في كمية الهدايا، لا في الكمية.</summary>
    public bool IsBonus { get; private set; }
    public OfferDiscountKind DiscountKind { get; private set; }  // DiscountType
    public decimal Discount { get; private set; }

    private SpecialOfferGift() { }

    public SpecialOfferGift(Guid itemId)
    {
        ItemId = itemId;
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        OfferItemType? itemType = null, Guid? itemId = null, bool? isIncludeGroups = null, decimal? quantity = null, OfferUnit? unit = null,
        OfferPriceKind? priceKind = null, EntryPriceSource? priceType = null, decimal? price = null, Guid? currencyId = null,
        decimal? currencyRate = null, bool? isBonus = null, OfferDiscountKind? discountKind = null, decimal? discount = null)
    {
        ItemType = itemType ?? ItemType;
        ItemId = itemId ?? ItemId;
        IsIncludeGroups = isIncludeGroups ?? IsIncludeGroups;
        Quantity = quantity ?? Quantity;
        Unit = unit ?? Unit;
        PriceKind = priceKind ?? PriceKind;
        PriceType = priceType ?? PriceType;
        Price = price ?? Price;
        CurrencyId = currencyId ?? CurrencyId;
        CurrencyRate = currencyRate ?? CurrencyRate;
        IsBonus = isBonus ?? IsBonus;
        DiscountKind = discountKind ?? DiscountKind;
        Discount = discount ?? Discount;
        Ensure(Quantity >= 0 && Price >= 0, "OfferQuantity", Messages.OfferQuantityInvalid);
        SpecialOfferItem.EnsureDiscount(DiscountKind, Discount);
    }

    internal decimal BasePrice => Price * (CurrencyRate == 0 ? 1 : CurrencyRate);

    internal static SpecialOfferGift FromLegacy(LegacySpecialOfferItem old)
    {
        var gift = new SpecialOfferGift(old.MaterialId)
        {
            Quantity = old.Quantity, Unit = (OfferUnit)old.Unit, PriceKind = (OfferPriceKind)(old.PriceFlag + 1), PriceType = (EntryPriceSource)old.PolicyType,
            Price = old.Price, CurrencyId = old.CurrencyId, CurrencyRate = old.CurrencyRate, IsBonus = old.Bonus
        };
        gift.UseId(old.Id);
        return gift;
    }

    internal void AttachTo(Guid parentId, int number)
    {
        SpecialOfferId = parentId;
        Number = number;
    }

    public void EnsureCanDelete(bool isUsed) =>
        Ensure(!isUsed, "MamE1066", Messages.OfferGiftInUse);
}
