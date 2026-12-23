namespace AlMamoun.Domain.Manufacturing.Planning;

/// <summary>سبب انحراف عن الخطة. الجدول: DeviationReasons000</summary>
public class PlanDeviationReason : AggregateRoot
{
    public Guid PlanId { get; private set; }  // PlanGuid
    public Guid PlanItemId { get; private set; }  // PlanItemGuid
    public string DeviationReason { get; private set; } = string.Empty;

    private PlanDeviationReason() { }

    public PlanDeviationReason(Guid planId)
    {
        PlanId = NotEmpty(planId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(Guid? planItemId = null, string? deviationReason = null)
    {
        PlanItemId = planItemId ?? PlanItemId;
        DeviationReason = Limit(deviationReason, DeviationReason, 100);
    }
}
