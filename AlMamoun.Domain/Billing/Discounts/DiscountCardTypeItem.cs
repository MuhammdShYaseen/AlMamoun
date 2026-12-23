namespace AlMamoun.Domain.Billing.Discounts;

/// <summary>بند في نمط بطاقة الحسم. الجدول: DiscountTypesItems000</summary>
public class DiscountCardTypeItem : Entity
{
    public int Number { get; private set; }  // Number (float)
    public Guid ParentId { get; private set; }  // ParentGuid
    public int Type { get; private set; }
    public Guid ItemId { get; private set; }  // ItemGuid
    public decimal Value { get; private set; }
    public int DiscountType { get; private set; }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? type = null, Guid? itemId = null, decimal? value = null, int? discountType = null)
    {
        Type = type ?? Type;
        ItemId = itemId ?? ItemId;
        Value = value ?? Value;
        DiscountType = discountType ?? DiscountType;
    }

    internal void AttachTo(Guid parentId, int number)
    {
        ParentId = parentId;
        Number = number;
    }
}
