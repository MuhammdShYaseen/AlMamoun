using AlMamoun.Domain.Inventory.Materials;

namespace AlMamoun.Domain.Offers;

/// <summary>حسم مشروط ضمن العقد: نسبة على مشتريات الزبون من مادة أو مجموعة إذا بلغت حداً. الجدول: SOConditionalDiscounts000</summary>
public class SpecialOfferConditionalDiscount : Entity, IOfferLine
{
    public Guid SpecialOfferId { get; private set; }  // SpecialOfferGUID
    public OfferItemType ItemType { get; private set; }
    public Guid ItemId { get; private set; }  // ItemGUID
    public OfferThresholdKind ThresholdKind { get; private set; }  // ConditionType
    public decimal Value { get; private set; }
    public int Number { get; private set; }
    public OfferUnit Unit { get; private set; } = OfferUnit.First;
    public decimal DiscountRatio { get; private set; }

    /// <summary>الأصل يقارن بمجموعة المادة نفسها فقط.</summary>
    bool IOfferLine.IsIncludeGroups => false;

    private SpecialOfferConditionalDiscount() { }

    public SpecialOfferConditionalDiscount(Guid itemId)
    {
        ItemId = NotEmpty(itemId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        OfferItemType? itemType = null, Guid? itemId = null, OfferThresholdKind? thresholdKind = null, decimal? value = null, OfferUnit? unit = null,
        decimal? discountRatio = null)
    {
        ItemType = itemType ?? ItemType;
        ItemId = NotEmpty(itemId ?? ItemId);
        ThresholdKind = thresholdKind ?? ThresholdKind;
        Value = value ?? Value;
        Unit = unit ?? Unit;
        DiscountRatio = discountRatio ?? DiscountRatio;
        Ensure(Value >= 0, "OfferQuantity", Messages.OfferQuantityInvalid);
        SpecialOfferItem.EnsureDiscount(OfferDiscountKind.Percent, DiscountRatio);
    }

    /// <summary>ما يُكتب في خانة الفئة في سطر القيد ليُعرف منه الحسم، بالصيغة نفسها التي تكتبها قاعدة البيانات.</summary>
    public string EntryClass => Id.ToString().ToUpperInvariant();

    /// <summary>كمية بالوحدة الأولى محوّلة إلى وحدة الحسم.</summary>
    public decimal QuantityOf(Material material, decimal quantity) => quantity / Unit.FactorOf(material);

    public bool IsAchieved(decimal quantity, decimal value) =>
        ThresholdKind == OfferThresholdKind.Quantity ? quantity >= Value - Tolerance.Quantity : value >= Value - Tolerance.Price;

    public void EnsureCanDelete(bool isUsed) =>
        Ensure(!isUsed, "OfferDiscountUsed", Messages.OfferDiscountUsed);

    internal void AttachTo(Guid parentId, int number)
    {
        SpecialOfferId = parentId;
        Number = number;
    }
}
