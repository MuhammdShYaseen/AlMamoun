namespace AlMamoun.Domain.Exchange.Operations;

/// <summary>إيداع صندوق. الجدول: TrnDeposit000</summary>
public class CashDeposit : AggregateRoot, IBranchDocument
{
    public int Number { get; private set; }
    public Guid BranchId { get; private set; }  // BranchGUID
    public int Security { get; private set; }
    public Guid TypeId { get; private set; }  // TypeGuid
    public DateTime Date { get; private set; } = NoDate;
    public Guid EntryId { get; private set; }  // EntryGuid
    public int Type { get; private set; }
    public string Notes { get; private set; } = string.Empty;
    public Guid CurrencyId { get; private set; }  // CurrencyGUID
    public Guid CurrencyAccountId { get; private set; }  // CurrencyAccGUID
    public Guid OwnerUserId { get; private set; }  // OwnerUserGuid

    private CashDeposit() { }

    public CashDeposit(Guid typeId)
    {
        TypeId = NotEmpty(typeId);
    }

    public void SetBranch(Guid branchId) => BranchId = branchId;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, Guid? branchId = null, int? security = null, DateTime? date = null, Guid? entryId = null,
        int? type = null, string? notes = null, Guid? currencyId = null, Guid? currencyAccountId = null,
        Guid? ownerUserId = null)
    {
        Number = number ?? Number;
        BranchId = branchId ?? BranchId;
        Security = security ?? Security;
        Date = date ?? Date;
        EntryId = entryId ?? EntryId;
        Type = type ?? Type;
        Notes = Limit(notes, Notes, 250);
        CurrencyId = currencyId ?? CurrencyId;
        CurrencyAccountId = currencyAccountId ?? CurrencyAccountId;
        OwnerUserId = ownerUserId ?? OwnerUserId;
    }

    private readonly List<CashDepositItem> _items = [];

    public IReadOnlyList<CashDepositItem> Items => _items;

    public void AddItem(CashDepositItem item)
    {
        item.AttachTo(Id, _items.Count == 0 ? 1 : _items.Max(x => x.Number) + 1);
        _items.Add(item);
    }

    public void RemoveItem(Guid id) => _items.RemoveAll(x => x.Id == id);
}
