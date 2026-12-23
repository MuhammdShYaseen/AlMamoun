namespace AlMamoun.Domain.Manufacturing.Planning;

/// <summary>كمية المادة المعدّلة لفترة. الجدول: ModifiedProductionPlanDetail000</summary>
public class ModifiedProductionPlanPeriod : AggregateRoot
{
    public Guid ParentId { get; private set; }  // ParentGuid
    public Guid PeriodId { get; private set; }  // PeriodGuid
    public decimal FirstPeriodQuantity { get; private set; }  // FirstPeriodQty
    public decimal PlannedQuantity { get; private set; }  // PlanedQty
    public decimal JobOrderQuantity { get; private set; }  // JobOrderQty
    public decimal TargetQuantity { get; private set; }  // TargetQty

    private ModifiedProductionPlanPeriod() { }

    public ModifiedProductionPlanPeriod(Guid parentId)
    {
        ParentId = NotEmpty(parentId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        Guid? periodId = null, decimal? firstPeriodQuantity = null, decimal? plannedQuantity = null,
        decimal? jobOrderQuantity = null, decimal? targetQuantity = null)
    {
        PeriodId = periodId ?? PeriodId;
        FirstPeriodQuantity = firstPeriodQuantity ?? FirstPeriodQuantity;
        PlannedQuantity = plannedQuantity ?? PlannedQuantity;
        JobOrderQuantity = jobOrderQuantity ?? JobOrderQuantity;
        TargetQuantity = targetQuantity ?? TargetQuantity;
    }
}
