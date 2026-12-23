namespace AlMamoun.Domain.Distribution.Targets;

/// <summary>هدف مادة ضمن الخطة. الجدول: DistTargetByGroupOrDistributorDetails000</summary>
public class DistributionTargetPlanItem : AggregateRoot
{
    public Guid MaterialGeneralTargetId { get; private set; }  // MatGeneralTargetGUID
    public Guid ParentId { get; private set; }  // ParentGUID

    private DistributionTargetPlanItem() { }

    public DistributionTargetPlanItem(Guid parentId)
    {
        ParentId = NotEmpty(parentId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(Guid? materialGeneralTargetId = null)
    {
        MaterialGeneralTargetId = materialGeneralTargetId ?? MaterialGeneralTargetId;
    }
}
