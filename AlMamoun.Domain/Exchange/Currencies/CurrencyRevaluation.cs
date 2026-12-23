namespace AlMamoun.Domain.Exchange.Currencies;

/// <summary>تقييم حسابات بالعملات. الجدول: TrnAccountsEvl000</summary>
public class CurrencyRevaluation : AggregateRoot
{
    public int Number { get; private set; }
    public Guid BranchId { get; private set; }  // BranchGuid
    public DateTime Date { get; private set; } = NoDate;
    public string Note { get; private set; } = string.Empty;
    public Guid EntryId { get; private set; }  // EntryGuid

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, Guid? branchId = null, DateTime? date = null, string? note = null, Guid? entryId = null)
    {
        Number = number ?? Number;
        BranchId = branchId ?? BranchId;
        Date = date ?? Date;
        Note = Limit(note, Note, 250);
        EntryId = entryId ?? EntryId;
    }

    private readonly List<CurrencyRevaluationItem> _items = [];

    public IReadOnlyList<CurrencyRevaluationItem> Items => _items;

    public void AddItem(CurrencyRevaluationItem item)
    {
        item.AttachTo(Id, _items.Count == 0 ? 1 : _items.Max(x => x.Number) + 1);
        _items.Add(item);
    }

    public void RemoveItem(Guid id) => _items.RemoveAll(x => x.Id == id);
}
