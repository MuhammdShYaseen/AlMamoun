namespace AlMamoun.Domain.Offers;

/// <summary>حسم مشروط ضمن العرض. الجدول: SOConditionalDiscounts000</summary>
public class SpecialOfferConditionalDiscount : Entity
{
    public Guid SpecialOfferId { get; private set; }  // SpecialOfferGUID
    public OfferItemType ItemType { get; private set; }
    public Guid ItemId { get; private set; }  // ItemGUID
    public int ConditionType { get; private set; }
    public decimal Value { get; private set; }
    public int Number { get; private set; }
    public int Unit { get; private set; }
    public decimal DiscountRatio { get; private set; }

    private SpecialOfferConditionalDiscount() { }

    public SpecialOfferConditionalDiscount(Guid itemId)
    {
        ItemId = NotEmpty(itemId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        OfferItemType? itemType = null, int? conditionType = null, decimal? value = null, int? unit = null,
        decimal? discountRatio = null)
    {
        ItemType = itemType ?? ItemType;
        ConditionType = conditionType ?? ConditionType;
        Value = value ?? Value;
        Unit = unit ?? Unit;
        DiscountRatio = discountRatio ?? DiscountRatio;
    }

    internal void AttachTo(Guid parentId, int number)
    {
        SpecialOfferId = parentId;
        Number = number;
    }
}
