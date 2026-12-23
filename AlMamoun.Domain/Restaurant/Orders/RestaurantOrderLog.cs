namespace AlMamoun.Domain.Restaurant.Orders;

/// <summary>سجل حركة الطلبات. الجدول: olg000</summary>
public class RestaurantOrderLog : AggregateRoot
{
    public Guid UserId { get; private set; }  // UserGUID
    public DateTime LogTime { get; private set; } = NoDate;
    public string Computer { get; private set; } = string.Empty;
    public int OperationType { get; private set; }
    public int Operation { get; private set; }
    public int OrderNumber { get; private set; }  // OrderNum
    public DateTime OrderDate { get; private set; } = NoDate;
    public Guid CaptainId { get; private set; }  // CaptainGUID
    public Guid TableId { get; private set; }  // TableGUID
    public Guid DriverId { get; private set; }  // DriverGUID
    public Guid CustomerId { get; private set; }  // CustGUID
    public string Notes { get; private set; } = string.Empty;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        Guid? userId = null, DateTime? logTime = null, string? computer = null, int? operationType = null,
        int? operation = null, int? orderNumber = null, DateTime? orderDate = null, Guid? captainId = null,
        Guid? tableId = null, Guid? driverId = null, Guid? customerId = null, string? notes = null)
    {
        UserId = userId ?? UserId;
        LogTime = logTime ?? LogTime;
        Computer = Limit(computer, Computer, 250);
        OperationType = operationType ?? OperationType;
        Operation = operation ?? Operation;
        OrderNumber = orderNumber ?? OrderNumber;
        OrderDate = orderDate ?? OrderDate;
        CaptainId = captainId ?? CaptainId;
        TableId = tableId ?? TableId;
        DriverId = driverId ?? DriverId;
        CustomerId = customerId ?? CustomerId;
        Notes = Limit(notes, Notes, 250);
    }
}
