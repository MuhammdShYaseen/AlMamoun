namespace AlMamoun.Domain.Distribution.Targets;

/// <summary>كمية هدف لموزع ضمن الخطة. الجدول: DistTargetByGroupOrDistributorQty000</summary>
public class DistributionTargetPlanQuantity : AggregateRoot
{
    public Guid ParentId { get; private set; }  // ParentGUID
    public Guid DistributorGroupId { get; private set; }  // DistGroupGUID
    public Guid DistributorId { get; private set; }  // DistGUID
    public decimal Quantity { get; private set; }  // Qty

    private DistributionTargetPlanQuantity() { }

    public DistributionTargetPlanQuantity(Guid parentId)
    {
        ParentId = NotEmpty(parentId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        Guid? distributorGroupId = null, Guid? distributorId = null, decimal? quantity = null)
    {
        DistributorGroupId = distributorGroupId ?? DistributorGroupId;
        DistributorId = distributorId ?? DistributorId;
        Quantity = quantity ?? Quantity;
    }
}
