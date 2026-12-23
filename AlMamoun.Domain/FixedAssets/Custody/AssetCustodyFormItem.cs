namespace AlMamoun.Domain.FixedAssets.Custody;

/// <summary>أصل في محضر العهدة. الجدول: AssetPossessionsFormItem000</summary>
/// <remarks>لا يوجد عمود GUID في هذا الجدول: المعرّف Id غير مخزّن فيه.</remarks>
public class AssetCustodyFormItem : AggregateRoot
{
    public int Number { get; private set; }
    public Guid AssetId { get; private set; }  // AssetGuid
    public Guid ParentId { get; private set; }  // ParentGuid

    private AssetCustodyFormItem() { }

    public AssetCustodyFormItem(Guid parentId, Guid assetId)
    {
        ParentId = NotEmpty(parentId);
        AssetId = NotEmpty(assetId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(int? number = null)
    {
        Number = number ?? Number;
    }
}
