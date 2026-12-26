using AlMamoun.Domain.Inventory.Materials;

namespace AlMamoun.Domain.Offers;

/// <summary>مادة يشملها العرض. الجدول: SOItems000</summary>
public class SpecialOfferItem : Entity, IOfferLine
{
    public Guid SpecialOfferId { get; private set; }  // SpecialOfferGUID
    public OfferItemType ItemType { get; private set; }
    public Guid ItemId { get; private set; }  // ItemGUID

    /// <summary>الكمية كلها من قلم واحد، ولا تُجمع من عدة أقلام. للعرض متعدد المواد.</summary>
    public bool IsSpecified { get; private set; }
    public bool IsIncludeGroups { get; private set; }
    public int Number { get; private set; }
    public decimal Quantity { get; private set; }
    public OfferUnit Unit { get; private set; } = OfferUnit.First;
    public OfferPriceKind PriceKind { get; private set; }
    public EntryPriceSource PriceType { get; private set; }

    /// <summary>سعر وحدة البند بالعملة الأساسية.</summary>
    public decimal Price { get; private set; }
    public OfferDiscountKind DiscountKind { get; private set; }  // DiscountType
    public decimal Discount { get; private set; }

    /// <summary>الهدية التي يُحسب الحسم من قيمتها.</summary>
    public Guid GiftId { get; private set; }  // OfferedItemGUID

    /// <summary>هدايا من المادة نفسها في العقد، بوحدة البند.</summary>
    public decimal BonusQuantity { get; private set; }

    /// <summary>نسبة الحسم في العقد، وتُجمع مع Discount.</summary>
    public decimal DiscountRatio { get; private set; }

    private SpecialOfferItem() { }

    public SpecialOfferItem(Guid itemId)
    {
        ItemId = NotEmpty(itemId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        OfferItemType? itemType = null, Guid? itemId = null, bool? isSpecified = null, bool? isIncludeGroups = null, decimal? quantity = null,
        OfferUnit? unit = null, OfferPriceKind? priceKind = null, EntryPriceSource? priceType = null, decimal? price = null,
        OfferDiscountKind? discountKind = null, decimal? discount = null, Guid? giftId = null, decimal? bonusQuantity = null, decimal? discountRatio = null)
    {
        ItemType = itemType ?? ItemType;
        ItemId = NotEmpty(itemId ?? ItemId);
        IsSpecified = isSpecified ?? IsSpecified;
        IsIncludeGroups = isIncludeGroups ?? IsIncludeGroups;
        Quantity = quantity ?? Quantity;
        Unit = unit ?? Unit;
        PriceKind = priceKind ?? PriceKind;
        PriceType = priceType ?? PriceType;
        Price = price ?? Price;
        DiscountKind = discountKind ?? DiscountKind;
        Discount = discount ?? Discount;
        GiftId = giftId ?? GiftId;
        BonusQuantity = bonusQuantity ?? BonusQuantity;
        DiscountRatio = discountRatio ?? DiscountRatio;
        Ensure(Quantity >= 0 && BonusQuantity >= 0 && Price >= 0, "OfferQuantity", Messages.OfferQuantityInvalid);
        EnsureDiscount(DiscountKind, Discount);
        EnsureDiscount(OfferDiscountKind.Percent, DiscountRatio);
    }

    internal static void EnsureDiscount(OfferDiscountKind kind, decimal value) =>
        Ensure(value >= 0 && (kind == OfferDiscountKind.Amount || value <= 100), "DiscountValue", Messages.DiscountValueInvalid);

    /// <summary>عروض الحسم المنقولة من الصيغة القديمة فيها نوع السعر وحده، دون PriceKind.</summary>
    internal OfferPriceKind EffectivePriceKind =>
        PriceKind == OfferPriceKind.Unchanged && PriceType > EntryPriceSource.None ? OfferPriceKind.PriceType : PriceKind;

    /// <summary>كمية البند بالوحدة الأولى للمادة.</summary>
    internal decimal RequiredOf(Material material) => Quantity * Unit.FactorOf(material);

    internal static SpecialOfferItem FromLegacy(LegacySpecialOffer old)
    {
        var (type, id) = old.MaterialConditionId != Guid.Empty ? (OfferItemType.Condition, old.MaterialConditionId)
            : old.GroupId != Guid.Empty ? (OfferItemType.MaterialGroup, old.GroupId) : (OfferItemType.Material, old.MaterialId);
        return new SpecialOfferItem
        {
            ItemType = type, ItemId = id, IsIncludeGroups = old.IncludeGroups, Quantity = old.Quantity,
            // وحدات المجموعات كانت مرقمة من 1 بدل 0
            Unit = (OfferUnit)(old.MaterialId != Guid.Empty ? old.Unit : old.Unit > 0 ? old.Unit - 1 : 3),
            PriceType = (EntryPriceSource)old.PriceType, DiscountKind = (OfferDiscountKind)Math.Max(old.DiscountType - 1, 0), Discount = old.Discount
        };
    }

    internal void AttachTo(Guid parentId, int number)
    {
        SpecialOfferId = parentId;
        Number = number;
    }

    public void EnsureCanDelete(bool isUsed) =>
        Ensure(!isUsed, "MamE1065", Messages.OfferItemInUse);
}
