namespace AlMamoun.Domain.Distribution.Distributors;

/// <summary>موقع موزع في لحظة. الجدول: DistLocationLog000</summary>
public class DistributorLocation : AggregateRoot
{
    public Guid DistributorId { get; private set; }  // DistributorGUID
    public decimal Lat { get; private set; }
    public decimal Lon { get; private set; }
    public DateTime Date { get; private set; } = NoDate;

    private DistributorLocation() { }

    public DistributorLocation(Guid distributorId)
    {
        DistributorId = NotEmpty(distributorId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(decimal? lat = null, decimal? lon = null, DateTime? date = null)
    {
        Lat = lat ?? Lat;
        Lon = lon ?? Lon;
        Date = date ?? Date;
    }
}
