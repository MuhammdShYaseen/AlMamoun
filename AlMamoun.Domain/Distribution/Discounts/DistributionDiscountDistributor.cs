namespace AlMamoun.Domain.Distribution.Discounts;

/// <summary>موزع يشمله الحسم. الجدول: DistDiscDistributor000</summary>
public class DistributionDiscountDistributor : AggregateRoot
{
    public Guid ParentId { get; private set; }  // ParentGuid
    public Guid DistributorId { get; private set; }  // DistGuid
    public bool Value { get; private set; }

    private DistributionDiscountDistributor() { }

    public DistributionDiscountDistributor(Guid parentId)
    {
        ParentId = NotEmpty(parentId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(Guid? distributorId = null, bool? value = null)
    {
        DistributorId = distributorId ?? DistributorId;
        Value = value ?? Value;
    }
}
