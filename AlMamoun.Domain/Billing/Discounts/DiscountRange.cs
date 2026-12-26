namespace AlMamoun.Domain.Billing.Discounts;

/// <summary>شريحة حسم حسب مجموع الفاتورة. الجدول: DiscountRange000</summary>
public class DiscountRange : Entity
{
    public int Number { get; private set; }  // Number (float)
    public decimal From { get; private set; }
    public decimal To { get; private set; }
    public DiscountKind Kind { get; private set; }  // Type
    public decimal Value { get; private set; }
    public Guid ParentId { get; private set; }  // ParentID

    private DiscountRange() { }

    public DiscountRange(decimal from, decimal to, DiscountKind kind, decimal value)
    {
        DiscountType.EnsureValue(kind, value);
        From = from;
        To = to;
        Kind = kind;
        Value = value;
    }

    internal void AttachTo(Guid parentId, int number)
    {
        ParentId = parentId;
        Number = number;
    }
}
