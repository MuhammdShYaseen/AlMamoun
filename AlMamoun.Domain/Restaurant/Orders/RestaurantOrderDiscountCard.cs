namespace AlMamoun.Domain.Restaurant.Orders;

/// <summary>بطاقة حسم في الطلب. الجدول: RestOrderDiscountCard000</summary>
public class RestaurantOrderDiscountCard : Entity
{
    public Guid DiscountCardId { get; private set; }  // DiscountCardID
    public Guid CustomerId { get; private set; }  // CustomerID
    public string CustomerName { get; private set; } = string.Empty;
    public int CustomerNumber { get; private set; }
    public int UseDiscount { get; private set; }
    public int PayByPoint { get; private set; }
    public Guid ParentId { get; private set; }  // ParentID

    private RestaurantOrderDiscountCard() { }

    public RestaurantOrderDiscountCard(Guid discountCardId)
    {
        DiscountCardId = NotEmpty(discountCardId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        Guid? customerId = null, string? customerName = null, int? customerNumber = null, int? useDiscount = null,
        int? payByPoint = null)
    {
        CustomerId = customerId ?? CustomerId;
        CustomerName = Limit(customerName, CustomerName, 250);
        CustomerNumber = customerNumber ?? CustomerNumber;
        UseDiscount = useDiscount ?? UseDiscount;
        PayByPoint = payByPoint ?? PayByPoint;
    }

    internal void AttachTo(Guid parentId)
    {
        ParentId = parentId;
    }
}
