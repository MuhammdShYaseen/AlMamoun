namespace AlMamoun.Domain.Inventory.Stores;

/// <summary>محضر جرد. الجدول: InvReconcileHeader000</summary>
public class StockCount : AggregateRoot
{
    public DateTime Date { get; private set; } = NoDate;
    public string Description { get; private set; } = string.Empty;  // Desc
    public int Number { get; private set; }  // Num
    public Guid UserId { get; private set; }  // UserGUID
    public string Note { get; private set; } = string.Empty;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        DateTime? date = null, string? description = null, int? number = null, Guid? userId = null,
        string? note = null)
    {
        Date = date ?? Date;
        Description = Limit(description, Description, 250);
        Number = number ?? Number;
        UserId = userId ?? UserId;
        Note = Limit(note, Note, 250);
    }

    private readonly List<StockCountItem> _items = [];

    public IReadOnlyList<StockCountItem> Items => _items;

    public void AddItem(StockCountItem item)
    {
        item.AttachTo(Id, _items.Count == 0 ? 1 : _items.Max(x => x.Number) + 1);
        _items.Add(item);
    }

    public void RemoveItem(Guid id) => _items.RemoveAll(x => x.Id == id);
}
