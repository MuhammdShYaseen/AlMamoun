namespace AlMamoun.Domain.FixedAssets.Transfers;

/// <summary>أصل مُخرج. الجدول: assetExcludeDetails000</summary>
public class AssetDisposalItem : Entity
{
    public int Number { get; private set; }  // Number (float)
    public Guid ParentId { get; private set; }  // ParentGuid
    public Guid AssetItemId { get; private set; }  // adGuid
    public Guid CostCenterId { get; private set; }  // costGuid
    public Guid StoreId { get; private set; }  // storeGuid
    public Guid CurrencyId { get; private set; }  // CurrencyGuid
    public decimal CurrencyRate { get; private set; }  // CurrencyVal
    public decimal Price { get; private set; }
    public string Notes { get; private set; } = string.Empty;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        Guid? assetItemId = null, Guid? costCenterId = null, Guid? storeId = null, Guid? currencyId = null,
        decimal? currencyRate = null, decimal? price = null, string? notes = null)
    {
        AssetItemId = assetItemId ?? AssetItemId;
        CostCenterId = costCenterId ?? CostCenterId;
        StoreId = storeId ?? StoreId;
        CurrencyId = currencyId ?? CurrencyId;
        CurrencyRate = currencyRate ?? CurrencyRate;
        Price = price ?? Price;
        Notes = Limit(notes, Notes, 100);
    }

    internal void AttachTo(Guid parentId, int number)
    {
        ParentId = parentId;
        Number = number;
    }
}
