namespace AlMamoun.Domain.FixedAssets.Transfers;

/// <summary>مناقلة أصول. الجدول: assTransferHeader000</summary>
public class AssetTransfer : AggregateRoot
{
    public int Number { get; private set; }
    public Guid BranchSource { get; private set; }
    public Guid BranchDestination { get; private set; }
    public Guid CostCenterSource { get; private set; }
    public Guid CostCenterDestination { get; private set; }
    public DateTime DateOut { get; private set; } = NoDate;
    public DateTime DateIn { get; private set; } = NoDate;
    public Guid StoreDestination { get; private set; }
    public Guid CurrencyId { get; private set; }  // CurGuid
    public decimal CurrencyRate { get; private set; }  // CurrencyVal
    public string Note { get; private set; } = string.Empty;
    public Guid OutBillId { get; private set; }  // OutbuGuid
    public Guid OutBillTypeId { get; private set; }  // OutbuTypeGuid
    public Guid InBillId { get; private set; }  // InbuGuid
    public Guid InBillTypeId { get; private set; }  // InbuTypeGuid
    public Guid OutEntryId { get; private set; }  // EntryGuidOut
    public Guid InEntryId { get; private set; }  // EntryGuidIn
    public Guid MediatorAccountId { get; private set; }  // MidAccGuid
    public Guid CustomerAccount { get; private set; }  // CustemerAccount
    public int Security { get; private set; }
    public Guid SourceEntryType { get; private set; }  // SrcEntryType
    public Guid DestinationEntryType { get; private set; }  // DesEntryType
    public Guid SourceEntryParent { get; private set; }  // SrcEntryParent
    public Guid DestinationEntryParent { get; private set; }  // DesEntryParent

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, Guid? branchSource = null, Guid? branchDestination = null, Guid? costCenterSource = null,
        Guid? costCenterDestination = null, DateTime? dateOut = null, DateTime? dateIn = null,
        Guid? storeDestination = null, Guid? currencyId = null, decimal? currencyRate = null, string? note = null,
        Guid? outBillId = null, Guid? outBillTypeId = null, Guid? inBillId = null, Guid? inBillTypeId = null,
        Guid? outEntryId = null, Guid? inEntryId = null, Guid? mediatorAccountId = null, Guid? customerAccount = null,
        int? security = null, Guid? sourceEntryType = null, Guid? destinationEntryType = null,
        Guid? sourceEntryParent = null, Guid? destinationEntryParent = null)
    {
        Number = number ?? Number;
        BranchSource = branchSource ?? BranchSource;
        BranchDestination = branchDestination ?? BranchDestination;
        CostCenterSource = costCenterSource ?? CostCenterSource;
        CostCenterDestination = costCenterDestination ?? CostCenterDestination;
        DateOut = dateOut ?? DateOut;
        DateIn = dateIn ?? DateIn;
        StoreDestination = storeDestination ?? StoreDestination;
        CurrencyId = currencyId ?? CurrencyId;
        CurrencyRate = currencyRate ?? CurrencyRate;
        Note = Limit(note, Note, 100);
        OutBillId = outBillId ?? OutBillId;
        OutBillTypeId = outBillTypeId ?? OutBillTypeId;
        InBillId = inBillId ?? InBillId;
        InBillTypeId = inBillTypeId ?? InBillTypeId;
        OutEntryId = outEntryId ?? OutEntryId;
        InEntryId = inEntryId ?? InEntryId;
        MediatorAccountId = mediatorAccountId ?? MediatorAccountId;
        CustomerAccount = customerAccount ?? CustomerAccount;
        Security = security ?? Security;
        SourceEntryType = sourceEntryType ?? SourceEntryType;
        DestinationEntryType = destinationEntryType ?? DestinationEntryType;
        SourceEntryParent = sourceEntryParent ?? SourceEntryParent;
        DestinationEntryParent = destinationEntryParent ?? DestinationEntryParent;
    }

    private readonly List<AssetTransferItem> _items = [];

    public IReadOnlyList<AssetTransferItem> Items => _items;

    public void AddItem(AssetTransferItem item)
    {
        item.AttachTo(Id, _items.Count == 0 ? 1 : _items.Max(x => x.Number) + 1);
        _items.Add(item);
    }

    public void RemoveItem(Guid id) => _items.RemoveAll(x => x.Id == id);
}
