namespace AlMamoun.Domain.Distribution.Distributors;

/// <summary>سيارة توزيع. الجدول: DistVan000</summary>
public class DistributionVan : CardEntity
{
    public decimal Capacity { get; private set; }
    public long BranchMask { get; private set; }  // branchMask

    private DistributionVan() { }

    public DistributionVan(string code, string name)
    {
        SetCard(code, name);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? code = null, string? name = null, string? latinName = null, int? number = null, int? security = null,
        decimal? capacity = null, long? branchMask = null)
    {
        SetCard(code, name, latinName, number, security);
        Capacity = capacity ?? Capacity;
        BranchMask = branchMask ?? BranchMask;
    }
}
