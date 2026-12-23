namespace AlMamoun.Domain.FixedAssets.Transfers;

/// <summary>قيود محضر المناقلة. الجدول: assTransferReportEntries000</summary>
public class AssetTransferReportEntry : AggregateRoot
{
    public Guid ParentId { get; private set; }  // ParentGUID
    public Guid SourceEntryId { get; private set; }  // EntryGuidSource
    public Guid SourceBranchId { get; private set; }  // BranchGuidSource
    public Guid DestinationEntryId { get; private set; }  // EntryGuidDestination
    public Guid DestinationBranchId { get; private set; }  // BranchGuidDestination

    private AssetTransferReportEntry() { }

    public AssetTransferReportEntry(Guid parentId)
    {
        ParentId = NotEmpty(parentId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        Guid? sourceEntryId = null, Guid? sourceBranchId = null, Guid? destinationEntryId = null,
        Guid? destinationBranchId = null)
    {
        SourceEntryId = sourceEntryId ?? SourceEntryId;
        SourceBranchId = sourceBranchId ?? SourceBranchId;
        DestinationEntryId = destinationEntryId ?? DestinationEntryId;
        DestinationBranchId = destinationBranchId ?? DestinationBranchId;
    }
}
