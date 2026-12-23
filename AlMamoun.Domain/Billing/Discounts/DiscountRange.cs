namespace AlMamoun.Domain.Billing.Discounts;

/// <summary>شريحة حسم. الجدول: DiscountRange000</summary>
public class DiscountRange : AggregateRoot
{
    public int Number { get; private set; }  // Number (float)
    public decimal From { get; private set; }
    public decimal To { get; private set; }
    public int Type { get; private set; }
    public decimal Value { get; private set; }
    public Guid ParentId { get; private set; }  // ParentID

    private DiscountRange() { }

    public DiscountRange(Guid parentId)
    {
        ParentId = NotEmpty(parentId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, decimal? from = null, decimal? to = null, int? type = null, decimal? value = null)
    {
        Number = number ?? Number;
        From = from ?? From;
        To = to ?? To;
        Type = type ?? Type;
        Value = value ?? Value;
    }
}
