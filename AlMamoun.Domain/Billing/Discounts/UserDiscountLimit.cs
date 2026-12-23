namespace AlMamoun.Domain.Billing.Discounts;

/// <summary>سقف حسم المستخدم لكل نمط. الجدول: UserMaxDiscounts000</summary>
public class UserDiscountLimit : AggregateRoot
{
    public Guid UserId { get; private set; }  // UserGUID
    public Guid BillTypeId { get; private set; }  // BillTypeGUID
    public decimal Discount { get; private set; }
    public int MinPrice { get; private set; }

    private UserDiscountLimit() { }

    public UserDiscountLimit(Guid userId, Guid billTypeId)
    {
        UserId = NotEmpty(userId);
        BillTypeId = NotEmpty(billTypeId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(decimal? discount = null, int? minPrice = null)
    {
        Discount = discount ?? Discount;
        MinPrice = minPrice ?? MinPrice;
    }
}
