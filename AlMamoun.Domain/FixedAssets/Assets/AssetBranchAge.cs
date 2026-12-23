namespace AlMamoun.Domain.FixedAssets.Assets;

/// <summary>عمر الأصل في فرع. الجدول: bap000</summary>
public class AssetBranchAge : AggregateRoot
{
    public Guid ObjectId { get; private set; }  // ObjGUID
    public Guid BranchId { get; private set; }  // BranchGUID
    public decimal Age { get; private set; }

    private AssetBranchAge() { }

    public AssetBranchAge(Guid objectId, Guid branchId)
    {
        ObjectId = NotEmpty(objectId);
        BranchId = NotEmpty(branchId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(decimal? age = null)
    {
        Age = age ?? Age;
    }
}
