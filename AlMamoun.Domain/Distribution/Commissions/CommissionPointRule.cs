namespace AlMamoun.Domain.Distribution.Commissions;

/// <summary>توزيع نقاط العمولة لمستوى. الجدول: DistCommPoint000</summary>
public class CommissionPointRule : AggregateRoot
{
    public Guid HierarchyTypeId { get; private set; }  // HtGuid
    public decimal Efficiency { get; private set; }
    public decimal Target { get; private set; }
    public decimal Priority { get; private set; }
    public decimal Incentive { get; private set; }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        Guid? hierarchyTypeId = null, decimal? efficiency = null, decimal? target = null, decimal? priority = null,
        decimal? incentive = null)
    {
        HierarchyTypeId = hierarchyTypeId ?? HierarchyTypeId;
        Efficiency = efficiency ?? Efficiency;
        Target = target ?? Target;
        Priority = priority ?? Priority;
        Incentive = incentive ?? Incentive;
    }
}
