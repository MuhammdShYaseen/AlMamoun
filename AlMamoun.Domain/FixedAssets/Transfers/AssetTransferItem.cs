namespace AlMamoun.Domain.FixedAssets.Transfers;

/// <summary>أصل في المناقلة. الجدول: assTransferDetails000</summary>
public class AssetTransferItem : Entity
{
    public int Number { get; private set; }
    public Guid ParentId { get; private set; }  // ParentGUID
    public Guid AssetItemId { get; private set; }  // adGuid
    public Guid SourceStore { get; private set; }
    public Guid DestinationStore { get; private set; }
    public Guid SourceCost { get; private set; }
    public Guid DestinationCost { get; private set; }
    public decimal AssetValue { get; private set; }  // AssVal
    public decimal AssetDepreciation { get; private set; }  // AssDep
    public string Notes { get; private set; } = string.Empty;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        Guid? assetItemId = null, Guid? sourceStore = null, Guid? destinationStore = null, Guid? sourceCost = null,
        Guid? destinationCost = null, decimal? assetValue = null, decimal? assetDepreciation = null,
        string? notes = null)
    {
        AssetItemId = assetItemId ?? AssetItemId;
        SourceStore = sourceStore ?? SourceStore;
        DestinationStore = destinationStore ?? DestinationStore;
        SourceCost = sourceCost ?? SourceCost;
        DestinationCost = destinationCost ?? DestinationCost;
        AssetValue = assetValue ?? AssetValue;
        AssetDepreciation = assetDepreciation ?? AssetDepreciation;
        Notes = Limit(notes, Notes, 100);
    }

    internal void AttachTo(Guid parentId, int number)
    {
        ParentId = parentId;
        Number = number;
    }
}
