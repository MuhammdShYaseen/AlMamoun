namespace AlMamoun.Domain.Distribution.Visits;

/// <summary>جولة توزيع. الجدول: DistTr000</summary>
public class DistributionTrip : AggregateRoot
{
    public int Number { get; private set; }  // Number (float)
    public Guid DistributorId { get; private set; }  // DistributorGUID
    public DateTime Date { get; private set; } = NoDate;
    public Guid VanId { get; private set; }  // VanGUID
    public int VisitReq { get; private set; }
    public int State { get; private set; }

    private DistributionTrip() { }

    public DistributionTrip(Guid distributorId)
    {
        DistributorId = NotEmpty(distributorId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, DateTime? date = null, Guid? vanId = null, int? visitReq = null, int? state = null)
    {
        Number = number ?? Number;
        Date = date ?? Date;
        VanId = vanId ?? VanId;
        VisitReq = visitReq ?? VisitReq;
        State = state ?? State;
    }
}
