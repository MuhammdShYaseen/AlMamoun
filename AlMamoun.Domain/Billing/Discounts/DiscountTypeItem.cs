namespace AlMamoun.Domain.Billing.Discounts;

/// <summary>حسم على مادة أو مجموعة في نمط حسم تفصيلي. الجدول: DiscountTypesItems000. المصدر: fnGetDiscountMats و trgDiscountTypesOnDelete.</summary>
public class DiscountTypeItem : Entity
{
    public int Number { get; private set; }  // Number (float)
    public Guid ParentId { get; private set; }  // ParentGuid
    public DiscountTarget Target { get; private set; }  // Type

    /// <summary>المادة أو المجموعة.</summary>
    public Guid ItemId { get; private set; }  // ItemGuid
    public decimal Value { get; private set; }
    public DiscountKind Kind { get; private set; }  // DiscountType

    private DiscountTypeItem() { }

    /// <param name="value">نسبة من سعر الوحدة، أو مبلغ يُحسم من كل وحدة.</param>
    public DiscountTypeItem(DiscountTarget target, Guid itemId, DiscountKind kind, decimal value)
    {
        DiscountType.EnsureValue(kind, value);
        Target = target;
        ItemId = NotEmpty(itemId);
        Kind = kind;
        Value = value;
    }

    internal void AttachTo(Guid parentId, int number)
    {
        ParentId = parentId;
        Number = number;
    }
}
