namespace AlMamoun.Domain.ProfitCenters;

/// <summary>مجموعة مواد لمركز الربحية. الجدول: PFCRelatedGroups000</summary>
public class ProfitCenterGroup : AggregateRoot
{
    public Guid GroupId { get; private set; }  // GroupGuid
    public Guid ProfitCenterId { get; private set; }  // PFCGuid

    private ProfitCenterGroup() { }

    public ProfitCenterGroup(Guid groupId, Guid profitCenterId)
    {
        GroupId = NotEmpty(groupId);
        ProfitCenterId = NotEmpty(profitCenterId);
    }
}
