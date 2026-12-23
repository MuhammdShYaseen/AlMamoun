namespace AlMamoun.Domain.FixedAssets.Depreciation;

/// <summary>اهتلاك قطعة. الجدول: dd000</summary>
public class DepreciationItem : Entity
{
    public int Number { get; private set; }  // Number (float)
    public Guid ParentId { get; private set; }  // ParentGUID
    public Guid AssetItemId { get; private set; }  // ADGUID
    public decimal Value { get; private set; }
    public Guid CurrencyId { get; private set; }  // CurrencyGUID
    public decimal CurrencyRate { get; private set; }  // CurrencyVal
    public DateTime ToDate { get; private set; } = NoDate;
    public Guid CostCenterId { get; private set; }  // CostGUID
    public string Notes { get; private set; } = string.Empty;
    public decimal Percent { get; private set; }
    public decimal AddedValue { get; private set; }  // AddedVal
    public decimal DeductValue { get; private set; }  // DeductVal
    public decimal TotalDepreciation { get; private set; }  // TotalDep
    public decimal CurrencyAssetValue { get; private set; }  // CurrAssVal
    public decimal ReCalculationValue { get; private set; }  // ReCalcVal
    public DateTime FromDate { get; private set; } = NoDate;
    public decimal PreviousDepreciation { get; private set; }  // PrevDep
    public Guid StoreId { get; private set; }  // StoreGUID

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        Guid? assetItemId = null, decimal? value = null, Guid? currencyId = null, decimal? currencyRate = null,
        DateTime? toDate = null, Guid? costCenterId = null, string? notes = null, decimal? percent = null,
        decimal? addedValue = null, decimal? deductValue = null, decimal? totalDepreciation = null,
        decimal? currencyAssetValue = null, decimal? reCalculationValue = null, DateTime? fromDate = null,
        decimal? previousDepreciation = null, Guid? storeId = null)
    {
        AssetItemId = assetItemId ?? AssetItemId;
        Value = value ?? Value;
        CurrencyId = currencyId ?? CurrencyId;
        CurrencyRate = currencyRate ?? CurrencyRate;
        ToDate = toDate ?? ToDate;
        CostCenterId = costCenterId ?? CostCenterId;
        Notes = Limit(notes, Notes, 250);
        Percent = percent ?? Percent;
        AddedValue = addedValue ?? AddedValue;
        DeductValue = deductValue ?? DeductValue;
        TotalDepreciation = totalDepreciation ?? TotalDepreciation;
        CurrencyAssetValue = currencyAssetValue ?? CurrencyAssetValue;
        ReCalculationValue = reCalculationValue ?? ReCalculationValue;
        FromDate = fromDate ?? FromDate;
        PreviousDepreciation = previousDepreciation ?? PreviousDepreciation;
        StoreId = storeId ?? StoreId;
    }

    internal void AttachTo(Guid parentId, int number)
    {
        ParentId = parentId;
        Number = number;
    }

    public void EnsureHasParent(bool parentExists) =>
        Ensure(parentExists, "MamE0140", Messages.DepreciationNotFound);
}
