namespace AlMamoun.Domain.Distribution.Targets;

/// <summary>خطة أهداف حسب المجموعة أو الموزع. الجدول: DistTargetByGroupOrDistributor000</summary>
public class DistributionTargetPlan : AggregateRoot
{
    public Guid PeriodId { get; private set; }  // PeriodGuid
    public int Unit { get; private set; }
    public Guid ParentDisGroupId { get; private set; }  // ParentDisGroupGUID

    private DistributionTargetPlan() { }

    public DistributionTargetPlan(Guid periodId)
    {
        PeriodId = NotEmpty(periodId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(int? unit = null, Guid? parentDisGroupId = null)
    {
        Unit = unit ?? Unit;
        ParentDisGroupId = parentDisGroupId ?? ParentDisGroupId;
    }
}
