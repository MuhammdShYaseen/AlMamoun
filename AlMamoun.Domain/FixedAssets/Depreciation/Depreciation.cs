namespace AlMamoun.Domain.FixedAssets.Depreciation;

/// <summary>مذكرة اهتلاك. الجدول: dp000</summary>
public class Depreciation : AggregateRoot, IBranchDocument
{
    public int Number { get; private set; }  // Number (float)
    public DateTime Date { get; private set; } = NoDate;
    public DateTime ToDate { get; private set; } = NoDate;
    public Guid CurrencyId { get; private set; }  // CurrencyGUID
    public decimal CurrencyRate { get; private set; }  // CurrencyVal
    public string Notes { get; private set; } = string.Empty;
    public Guid EntryId { get; private set; }  // EntryGUID
    public int Security { get; private set; }
    public Guid BranchId { get; private set; }  // BranchGUID
    public Guid CostCenterId { get; private set; }  // CostGUID
    public int EntryNumber { get; private set; }  // EntryNum
    public int CalculationMethod { get; private set; }  // CalcMethod
    public Guid AccountId { get; private set; }  // AccGuid
    public Guid AccumulatedAccountId { get; private set; }  // AccuAccGuid
    public Guid MaterialId { get; private set; }  // MatGuid
    public Guid GroupId { get; private set; }  // GroupGuid
    public Guid StoreId { get; private set; }  // StoreGuid
    public Guid EntryType { get; private set; }
    public Guid AssetItemId { get; private set; }  // Ad_Guid
    public Guid SourceId { get; private set; }  // SrcGuid
    public bool IsEntryDetailed { get; private set; }  // isEntryDetailed

    public void SetBranch(Guid branchId) => BranchId = branchId;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, DateTime? date = null, DateTime? toDate = null, Guid? currencyId = null,
        decimal? currencyRate = null, string? notes = null, Guid? entryId = null, int? security = null,
        Guid? branchId = null, Guid? costCenterId = null, int? entryNumber = null, int? calculationMethod = null,
        Guid? accountId = null, Guid? accumulatedAccountId = null, Guid? materialId = null, Guid? groupId = null,
        Guid? storeId = null, Guid? entryType = null, Guid? assetItemId = null, Guid? sourceId = null,
        bool? isEntryDetailed = null)
    {
        Number = number ?? Number;
        Date = date ?? Date;
        ToDate = toDate ?? ToDate;
        CurrencyId = currencyId ?? CurrencyId;
        CurrencyRate = currencyRate ?? CurrencyRate;
        Notes = Limit(notes, Notes, 250);
        EntryId = entryId ?? EntryId;
        Security = security ?? Security;
        BranchId = branchId ?? BranchId;
        CostCenterId = costCenterId ?? CostCenterId;
        EntryNumber = entryNumber ?? EntryNumber;
        CalculationMethod = calculationMethod ?? CalculationMethod;
        AccountId = accountId ?? AccountId;
        AccumulatedAccountId = accumulatedAccountId ?? AccumulatedAccountId;
        MaterialId = materialId ?? MaterialId;
        GroupId = groupId ?? GroupId;
        StoreId = storeId ?? StoreId;
        EntryType = entryType ?? EntryType;
        AssetItemId = assetItemId ?? AssetItemId;
        SourceId = sourceId ?? SourceId;
        IsEntryDetailed = isEntryDetailed ?? IsEntryDetailed;
    }

    private readonly List<DepreciationItem> _items = [];

    public IReadOnlyList<DepreciationItem> Items => _items;

    public void AddItem(DepreciationItem item)
    {
        item.AttachTo(Id, _items.Count == 0 ? 1 : _items.Max(x => x.Number) + 1);
        _items.Add(item);
    }

    public void RemoveItem(Guid id) => _items.RemoveAll(x => x.Id == id);
}
