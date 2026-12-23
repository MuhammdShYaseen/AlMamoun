namespace AlMamoun.Domain.Restaurant.Sessions;

/// <summary>وردية عمل. الجدول: RestPeriod000</summary>
public class RestaurantPeriod : AggregateRoot
{
    public long Number { get; private set; }
    public Guid UserId { get; private set; }  // UserID
    public int IsClosed { get; private set; }
    public int IsOpened { get; private set; }  // IsOpend
    public DateTime StartTime { get; private set; } = NoDate;
    public DateTime ClosedTime { get; private set; } = NoDate;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        long? number = null, Guid? userId = null, int? isClosed = null, int? isOpened = null,
        DateTime? startTime = null, DateTime? closedTime = null)
    {
        Number = number ?? Number;
        UserId = userId ?? UserId;
        IsClosed = isClosed ?? IsClosed;
        IsOpened = isOpened ?? IsOpened;
        StartTime = startTime ?? StartTime;
        ClosedTime = closedTime ?? ClosedTime;
    }
}
