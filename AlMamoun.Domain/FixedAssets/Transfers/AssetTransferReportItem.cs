namespace AlMamoun.Domain.FixedAssets.Transfers;

/// <summary>أصل في محضر المناقلة. الجدول: assTransferReportDetails000</summary>
public class AssetTransferReportItem : AggregateRoot
{
    public int Number { get; private set; }
    public Guid ParentId { get; private set; }  // ParentGUID
    public Guid AssetId { get; private set; }  // AssGuid
    public Guid SourceBranch { get; private set; }
    public Guid SourceStore { get; private set; }
    public Guid DestinationStore { get; private set; }
    public Guid DestinationBranch { get; private set; }
    public decimal AssetDepreciation { get; private set; }  // AssDep
    public DateTime LastDepreciationDate { get; private set; } = NoDate;  // LastDepDate

    private AssetTransferReportItem() { }

    public AssetTransferReportItem(Guid parentId)
    {
        ParentId = NotEmpty(parentId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, Guid? assetId = null, Guid? sourceBranch = null, Guid? sourceStore = null,
        Guid? destinationStore = null, Guid? destinationBranch = null, decimal? assetDepreciation = null,
        DateTime? lastDepreciationDate = null)
    {
        Number = number ?? Number;
        AssetId = assetId ?? AssetId;
        SourceBranch = sourceBranch ?? SourceBranch;
        SourceStore = sourceStore ?? SourceStore;
        DestinationStore = destinationStore ?? DestinationStore;
        DestinationBranch = destinationBranch ?? DestinationBranch;
        AssetDepreciation = assetDepreciation ?? AssetDepreciation;
        LastDepreciationDate = lastDepreciationDate ?? LastDepreciationDate;
    }
}
