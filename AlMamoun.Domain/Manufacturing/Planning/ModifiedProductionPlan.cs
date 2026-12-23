namespace AlMamoun.Domain.Manufacturing.Planning;

/// <summary>الخطة الإنتاجية المعدّلة. الجدول: ModifiedProductionPlan000</summary>
public class ModifiedProductionPlan : AggregateRoot
{
    public int Number { get; private set; }
    public Guid ParentId { get; private set; }  // ParentGuid

    private ModifiedProductionPlan() { }

    public ModifiedProductionPlan(Guid parentId)
    {
        ParentId = NotEmpty(parentId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(int? number = null)
    {
        Number = number ?? Number;
    }
}
