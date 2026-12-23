namespace AlMamoun.Domain.Distribution.Distributors;

/// <summary>مندوب مبيعات. الجدول: DistSalesman000</summary>
public class DistributionSalesman : CardEntity
{
    public Guid CostCenterId { get; private set; }  // CostGUID
    public Guid AccountId { get; private set; }  // AccGUID
    public Guid TypeId { get; private set; }  // TypeGuid
    public long BranchMask { get; private set; }  // branchMask

    private DistributionSalesman() { }

    public DistributionSalesman(string code, string name)
    {
        SetCard(code, name);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? code = null, string? name = null, string? latinName = null, int? number = null, int? security = null,
        Guid? costCenterId = null, Guid? accountId = null, Guid? typeId = null, long? branchMask = null)
    {
        SetCard(code, name, latinName, number, security);
        CostCenterId = costCenterId ?? CostCenterId;
        AccountId = accountId ?? AccountId;
        TypeId = typeId ?? TypeId;
        BranchMask = branchMask ?? BranchMask;
    }
}
