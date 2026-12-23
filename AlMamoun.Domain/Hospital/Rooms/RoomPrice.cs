namespace AlMamoun.Domain.Hospital.Rooms;

/// <summary>سعر نوع الغرفة لفترة. الجدول: HosSitePrices000</summary>
public class RoomPrice : AggregateRoot
{
    public int Number { get; private set; }  // Number (float)
    public Guid SiteTypeId { get; private set; }  // SiteTypeGuid
    public Guid PeriodId { get; private set; }  // PeriodGuid
    public decimal Price { get; private set; }

    private RoomPrice() { }

    public RoomPrice(Guid siteTypeId, Guid periodId)
    {
        SiteTypeId = NotEmpty(siteTypeId);
        PeriodId = NotEmpty(periodId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(int? number = null, decimal? price = null)
    {
        Number = number ?? Number;
        Price = price ?? Price;
    }
}
