namespace AlMamoun.Domain.Settings.Conditions;

/// <summary>شرط محفوظ للبحث والعروض. الجدول: Cond000</summary>
public class SavedCondition : AggregateRoot
{
    public int Type { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;  // Desc
    public DateTime Date { get; private set; } = NoDate;
    public bool State { get; private set; }

    private SavedCondition() { }

    public SavedCondition(string name)
    {
        Name = NotBlank(name, Name, 250);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? type = null, string? name = null, string? description = null, DateTime? date = null, bool? state = null)
    {
        Type = type ?? Type;
        Name = NotBlank(name, Name, 250);
        Description = Limit(description, Description, 250);
        Date = date ?? Date;
        State = state ?? State;
    }

    private readonly List<SavedConditionItem> _items = [];

    public IReadOnlyList<SavedConditionItem> Items => _items;

    public void AddItem(SavedConditionItem item)
    {
        item.AttachTo(Id, _items.Count == 0 ? 1 : _items.Max(x => x.Number) + 1);
        _items.Add(item);
    }

    public void RemoveItem(Guid id) => _items.RemoveAll(x => x.Id == id);
}
