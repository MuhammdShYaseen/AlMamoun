namespace AlMamoun.Domain.Manufacturing.Planning;

/// <summary>ربط عملية ببند في الخطة. الجدول: ManOperationNumInPlan000</summary>
public class PlannedOperationLink : AggregateRoot
{
    public Guid PlanId { get; private set; }  // PlanGuid
    public Guid PlanItemId { get; private set; }  // PlanItemGuid
    public Guid ManufacturingOperationId { get; private set; }  // MnGuid

    private PlannedOperationLink() { }

    public PlannedOperationLink(Guid planId, Guid manufacturingOperationId)
    {
        PlanId = NotEmpty(planId);
        ManufacturingOperationId = NotEmpty(manufacturingOperationId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(Guid? planItemId = null)
    {
        PlanItemId = planItemId ?? PlanItemId;
    }
}
