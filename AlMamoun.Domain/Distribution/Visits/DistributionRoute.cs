namespace AlMamoun.Domain.Distribution.Visits;

/// <summary>خط سير الزبون لدى الموزع. الجدول: DistDistributionLines000</summary>
public class DistributionRoute : AggregateRoot
{
    public Guid DistributorId { get; private set; }  // DistGUID
    public Guid CustomerId { get; private set; }  // CustGUID
    public int Route1 { get; private set; }
    public int Route2 { get; private set; }
    public int Route3 { get; private set; }
    public int Route4 { get; private set; }
    public DateTime Route1Time { get; private set; } = NoDate;
    public DateTime Route2Time { get; private set; } = NoDate;
    public DateTime Route3Time { get; private set; } = NoDate;
    public DateTime Route4Time { get; private set; } = NoDate;

    private DistributionRoute() { }

    public DistributionRoute(Guid distributorId, Guid customerId)
    {
        DistributorId = NotEmpty(distributorId);
        CustomerId = NotEmpty(customerId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? route1 = null, int? route2 = null, int? route3 = null, int? route4 = null, DateTime? route1Time = null,
        DateTime? route2Time = null, DateTime? route3Time = null, DateTime? route4Time = null)
    {
        Route1 = route1 ?? Route1;
        Route2 = route2 ?? Route2;
        Route3 = route3 ?? Route3;
        Route4 = route4 ?? Route4;
        Route1Time = route1Time ?? Route1Time;
        Route2Time = route2Time ?? Route2Time;
        Route3Time = route3Time ?? Route3Time;
        Route4Time = route4Time ?? Route4Time;
    }
}
