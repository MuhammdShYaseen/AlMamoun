namespace AlMamoun.Domain.Distribution.Commissions;

/// <summary>نقاط موزع في فترة. الجدول: DistCommPointPeriods000</summary>
public class CommissionPointResult : AggregateRoot
{
    public Guid DistributorId { get; private set; }  // DistGuid
    public Guid PeriodId { get; private set; }  // PeriodGuid
    public decimal Efficiency { get; private set; }
    public decimal Target { get; private set; }
    public decimal Priority { get; private set; }
    public decimal Incentive { get; private set; }
    public decimal Total { get; private set; }

    private CommissionPointResult() { }

    public CommissionPointResult(Guid periodId, Guid distributorId)
    {
        PeriodId = NotEmpty(periodId);
        DistributorId = NotEmpty(distributorId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        decimal? efficiency = null, decimal? target = null, decimal? priority = null, decimal? incentive = null,
        decimal? total = null)
    {
        Efficiency = efficiency ?? Efficiency;
        Target = target ?? Target;
        Priority = priority ?? Priority;
        Incentive = incentive ?? Incentive;
        Total = total ?? Total;
    }
}
