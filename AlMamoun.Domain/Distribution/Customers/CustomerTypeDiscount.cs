namespace AlMamoun.Domain.Distribution.Customers;

/// <summary>حسم لنوع زبائن. الجدول: DistCtd000</summary>
public class CustomerTypeDiscount : AggregateRoot
{
    public int Number { get; private set; }  // Number (float)
    public Guid ParentId { get; private set; }  // ParentGUID
    public Guid DiscountId { get; private set; }  // DiscountGUID

    private CustomerTypeDiscount() { }

    public CustomerTypeDiscount(Guid parentId)
    {
        ParentId = NotEmpty(parentId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(int? number = null, Guid? discountId = null)
    {
        Number = number ?? Number;
        DiscountId = discountId ?? DiscountId;
    }
}
