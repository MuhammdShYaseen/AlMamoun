namespace AlMamoun.Domain.Distribution.Commissions;

/// <summary>حافز نقاط لموزع. الجدول: DistCommIncentive000</summary>
public class CommissionIncentive : AggregateRoot
{
    public Guid PeriodId { get; private set; }  // PeriodGuid
    public Guid DistributorId { get; private set; }  // DistGuid
    public decimal IncPoint { get; private set; }

    private CommissionIncentive() { }

    public CommissionIncentive(Guid periodId, Guid distributorId)
    {
        PeriodId = NotEmpty(periodId);
        DistributorId = NotEmpty(distributorId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(decimal? incPoint = null)
    {
        IncPoint = incPoint ?? IncPoint;
    }
}
