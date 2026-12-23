namespace AlMamoun.Domain.Distribution.Discounts;

/// <summary>نوع زبائن يشمله العرض. الجدول: DistPromotionsCustType000</summary>
public class PromotionCustomerType : Entity
{
    public Guid CustomerTypeId { get; private set; }  // CustTypeGUID
    public Guid ParentId { get; private set; }  // ParentGUID

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(Guid? customerTypeId = null)
    {
        CustomerTypeId = customerTypeId ?? CustomerTypeId;
    }

    internal void AttachTo(Guid parentId)
    {
        ParentId = parentId;
    }
}
