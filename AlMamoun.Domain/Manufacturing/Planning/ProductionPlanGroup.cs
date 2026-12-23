namespace AlMamoun.Domain.Manufacturing.Planning;

/// <summary>مجموعة مواد في خطة الإنتاج. الجدول: ProductionPlanGroups000</summary>
public class ProductionPlanGroup : AggregateRoot
{
    public Guid PlanId { get; private set; }  // PlanGuid
    public Guid GroupId { get; private set; }  // GroupGuid

    private ProductionPlanGroup() { }

    public ProductionPlanGroup(Guid planId, Guid groupId)
    {
        PlanId = NotEmpty(planId);
        GroupId = NotEmpty(groupId);
    }
}
