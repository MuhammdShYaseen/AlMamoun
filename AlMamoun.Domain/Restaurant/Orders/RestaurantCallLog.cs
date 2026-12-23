namespace AlMamoun.Domain.Restaurant.Orders;

/// <summary>سجل اتصالات التوصيل. الجدول: RestCallsLog000</summary>
public class RestaurantCallLog : AggregateRoot
{
    public string CallerId { get; private set; } = string.Empty;  // CallerID
    public Guid CustomerId { get; private set; }  // CustomerID
    public Guid OrderId { get; private set; }  // OrderID
    public Guid UserId { get; private set; }  // UserID
    public DateTime Date { get; private set; } = NoDate;
    public int Status { get; private set; }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? callerId = null, Guid? customerId = null, Guid? orderId = null, Guid? userId = null,
        DateTime? date = null, int? status = null)
    {
        CallerId = Limit(callerId, CallerId, 50);
        CustomerId = customerId ?? CustomerId;
        OrderId = orderId ?? OrderId;
        UserId = userId ?? UserId;
        Date = date ?? Date;
        Status = status ?? Status;
    }
}
