namespace AlMamoun.Domain.FixedAssets.Transfers;

/// <summary>إخراج أصول. الجدول: assetExclude000</summary>
public class AssetDisposal : AggregateRoot, IBranchDocument
{
    public int Number { get; private set; }  // Number (float)
    public Guid AccountId { get; private set; }  // AccGuid
    public Guid CurrencyId { get; private set; }  // CurrencyGuid
    public decimal CurrencyRate { get; private set; }  // CurrencyVal
    public Guid BranchId { get; private set; }  // BranchGuid
    public Guid StoreId { get; private set; }  // StoreGuid
    public string Notes { get; private set; } = string.Empty;
    public Guid BillId { get; private set; }  // BillGuid
    public Guid CostCenterId { get; private set; }  // CostGuid
    public Guid CustomerId { get; private set; }  // CustomerGuid
    public DateTime Date { get; private set; } = NoDate;
    public Guid EntryId { get; private set; }  // EntryGuid
    public Guid BillTypeId { get; private set; }  // BillTypeGuid

    public void SetBranch(Guid branchId) => BranchId = branchId;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, Guid? accountId = null, Guid? currencyId = null, decimal? currencyRate = null,
        Guid? branchId = null, Guid? storeId = null, string? notes = null, Guid? billId = null,
        Guid? costCenterId = null, Guid? customerId = null, DateTime? date = null, Guid? entryId = null,
        Guid? billTypeId = null)
    {
        Number = number ?? Number;
        AccountId = accountId ?? AccountId;
        CurrencyId = currencyId ?? CurrencyId;
        CurrencyRate = currencyRate ?? CurrencyRate;
        BranchId = branchId ?? BranchId;
        StoreId = storeId ?? StoreId;
        Notes = Limit(notes, Notes, 100);
        BillId = billId ?? BillId;
        CostCenterId = costCenterId ?? CostCenterId;
        CustomerId = customerId ?? CustomerId;
        Date = date ?? Date;
        EntryId = entryId ?? EntryId;
        BillTypeId = billTypeId ?? BillTypeId;
    }

    private readonly List<AssetDisposalItem> _items = [];

    public IReadOnlyList<AssetDisposalItem> Items => _items;

    public void AddItem(AssetDisposalItem item)
    {
        item.AttachTo(Id, _items.Count == 0 ? 1 : _items.Max(x => x.Number) + 1);
        _items.Add(item);
    }

    public void RemoveItem(Guid id) => _items.RemoveAll(x => x.Id == id);
}
