namespace AlMamoun.Domain.FixedAssets.Assets;

/// <summary>إضافة أو استبعاد أو صيانة على أصل. الجدول: ax000</summary>
public class AssetTransaction : AggregateRoot, IBranchDocument
{
    public AssetTransactionType Type { get; private set; }
    public int Number { get; private set; }  // Number (float)
    public Guid AssetItemId { get; private set; }  // ADGUID
    public string Spec { get; private set; } = string.Empty;
    public DateTime Date { get; private set; } = NoDate;
    public decimal Value { get; private set; }
    public Guid CurrencyId { get; private set; }  // CurrencyGUID
    public decimal CurrencyRate { get; private set; }  // CurrencyVal
    public Guid EntryId { get; private set; }  // EntryGUID
    public int EntryNumber { get; private set; }  // EntryNum (float)
    public DateTime EntryDate { get; private set; } = NoDate;
    public Guid AccountId { get; private set; }  // AccGUID
    public string Notes { get; private set; } = string.Empty;
    public int Security { get; private set; }
    public Guid BranchId { get; private set; }  // BranchGUID
    public Guid CostCenterId { get; private set; }  // CostGUID
    public Guid EntryTypeId { get; private set; }  // EntryTypeGuid

    private AssetTransaction() { }

    public AssetTransaction(Guid assetItemId)
    {
        AssetItemId = NotEmpty(assetItemId);
    }

    public void SetBranch(Guid branchId) => BranchId = branchId;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        AssetTransactionType? type = null, int? number = null, string? spec = null, DateTime? date = null,
        decimal? value = null, Guid? currencyId = null, decimal? currencyRate = null, Guid? entryId = null,
        int? entryNumber = null, DateTime? entryDate = null, Guid? accountId = null, string? notes = null,
        int? security = null, Guid? branchId = null, Guid? costCenterId = null, Guid? entryTypeId = null)
    {
        Type = type ?? Type;
        Number = number ?? Number;
        Spec = Limit(spec, Spec, 250);
        Date = date ?? Date;
        Value = value ?? Value;
        CurrencyId = currencyId ?? CurrencyId;
        CurrencyRate = currencyRate ?? CurrencyRate;
        EntryId = entryId ?? EntryId;
        EntryNumber = entryNumber ?? EntryNumber;
        EntryDate = entryDate ?? EntryDate;
        AccountId = accountId ?? AccountId;
        Notes = Limit(notes, Notes, 250);
        Security = security ?? Security;
        BranchId = branchId ?? BranchId;
        CostCenterId = costCenterId ?? CostCenterId;
        EntryTypeId = entryTypeId ?? EntryTypeId;
    }
}
