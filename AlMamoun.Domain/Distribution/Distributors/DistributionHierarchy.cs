namespace AlMamoun.Domain.Distribution.Distributors;

/// <summary>مستوى في هرم التوزيع. الجدول: DistHi000</summary>
public class DistributionHierarchy : CardEntity
{
    public Guid ParentId { get; private set; }  // ParentGUID
    public Guid TypeId { get; private set; }  // TypeGUID
    public long BranchMask { get; private set; }  // branchMask

    private DistributionHierarchy() { }

    public DistributionHierarchy(string code, string name)
    {
        SetCard(code, name);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? code = null, string? name = null, string? latinName = null, int? number = null, int? security = null,
        Guid? parentId = null, Guid? typeId = null, long? branchMask = null)
    {
        SetCard(code, name, latinName, number, security);
        ParentId = parentId ?? ParentId;
        TypeId = typeId ?? TypeId;
        BranchMask = branchMask ?? BranchMask;
    }
}
