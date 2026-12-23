namespace AlMamoun.Domain.FixedAssets.Transfers;

/// <summary>محضر مناقلة أصول بين الفروع. الجدول: assTransferReportHeader000</summary>
public class AssetTransferReport : AggregateRoot
{
    public int Number { get; private set; }
    public int Security { get; private set; }
    public Guid AssetId { get; private set; }  // AssGuid
    public Guid SourceBranch { get; private set; }
    public Guid SourceStore { get; private set; }
    public Guid DestinationBranch { get; private set; }
    public Guid DestinationStore { get; private set; }
    public DateTime FromDate { get; private set; } = NoDate;
    public DateTime ToDate { get; private set; } = NoDate;
    public Guid MediatorAccountId { get; private set; }  // MidAccGuid
    public Guid DestinationMediatorAccountId { get; private set; }  // MidAccDesGuid
    public int IncludeAllCostCenters { get; private set; }
    public Guid EntryTypeId { get; private set; }  // EntryTypeGuid

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, int? security = null, Guid? assetId = null, Guid? sourceBranch = null,
        Guid? sourceStore = null, Guid? destinationBranch = null, Guid? destinationStore = null,
        DateTime? fromDate = null, DateTime? toDate = null, Guid? mediatorAccountId = null,
        Guid? destinationMediatorAccountId = null, int? includeAllCostCenters = null, Guid? entryTypeId = null)
    {
        Number = number ?? Number;
        Security = security ?? Security;
        AssetId = assetId ?? AssetId;
        SourceBranch = sourceBranch ?? SourceBranch;
        SourceStore = sourceStore ?? SourceStore;
        DestinationBranch = destinationBranch ?? DestinationBranch;
        DestinationStore = destinationStore ?? DestinationStore;
        FromDate = fromDate ?? FromDate;
        ToDate = toDate ?? ToDate;
        MediatorAccountId = mediatorAccountId ?? MediatorAccountId;
        DestinationMediatorAccountId = destinationMediatorAccountId ?? DestinationMediatorAccountId;
        IncludeAllCostCenters = includeAllCostCenters ?? IncludeAllCostCenters;
        EntryTypeId = entryTypeId ?? EntryTypeId;
    }
}
