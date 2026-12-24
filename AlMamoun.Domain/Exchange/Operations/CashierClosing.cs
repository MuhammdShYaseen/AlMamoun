namespace AlMamoun.Domain.Exchange.Operations;

/// <summary>إغلاق صندوق. الجدول: TrnCloseCashier000</summary>
public class CashierClosing : AggregateRoot, IBranchDocument
{
    public long Number { get; private set; }
    public Guid BranchId { get; private set; }  // BranchGUID
    public int Security { get; private set; }
    public Guid ExchangeTypeId { get; private set; }  // ExchangeTypeGUID
    public DateTime Date { get; private set; } = NoDate;
    public Guid AccountId { get; private set; }  // AccountGUID
    public Guid EntryId { get; private set; }  // EntryGuid
    public long Type { get; private set; }
    public Guid CurrencyId { get; private set; }  // CurrencyGuid
    public decimal CurrencyRate { get; private set; }  // CurrencyVal
    public decimal Amount { get; private set; }
    public string Notes { get; private set; } = string.Empty;
    public Guid CostCenterId { get; private set; }  // CostGuid
    public Guid UserId { get; private set; }  // UserGuid
    public Guid CenterId { get; private set; }  // CenterGuid
    public Guid OwnerUserId { get; private set; }  // OwnerUserGuid
    public int IsCenter { get; private set; }

    private CashierClosing() { }

    public CashierClosing(Guid accountId)
    {
        AccountId = NotEmpty(accountId);
    }

    public void SetBranch(Guid branchId) => BranchId = branchId;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        long? number = null, Guid? branchId = null, int? security = null, Guid? exchangeTypeId = null,
        DateTime? date = null, Guid? entryId = null, long? type = null, Guid? currencyId = null,
        decimal? currencyRate = null, decimal? amount = null, string? notes = null, Guid? costCenterId = null,
        Guid? userId = null, Guid? centerId = null, Guid? ownerUserId = null, int? isCenter = null)
    {
        Number = number ?? Number;
        BranchId = branchId ?? BranchId;
        Security = security ?? Security;
        ExchangeTypeId = exchangeTypeId ?? ExchangeTypeId;
        Date = date ?? Date;
        EntryId = entryId ?? EntryId;
        Type = type ?? Type;
        CurrencyId = currencyId ?? CurrencyId;
        CurrencyRate = currencyRate ?? CurrencyRate;
        Amount = amount ?? Amount;
        Notes = Limit(notes, Notes, 250);
        CostCenterId = costCenterId ?? CostCenterId;
        UserId = userId ?? UserId;
        CenterId = centerId ?? CenterId;
        OwnerUserId = ownerUserId ?? OwnerUserId;
        IsCenter = isCenter ?? IsCenter;
    }

    private readonly List<CashierClosingItem> _items = [];

    public IReadOnlyList<CashierClosingItem> Items => _items;

    public void AddItem(CashierClosingItem item)
    {
        item.AttachTo(Id, _items.Count == 0 ? 1 : _items.Max(x => x.Number) + 1);
        _items.Add(item);
    }

    public void RemoveItem(Guid id) => _items.RemoveAll(x => x.Id == id);
}
