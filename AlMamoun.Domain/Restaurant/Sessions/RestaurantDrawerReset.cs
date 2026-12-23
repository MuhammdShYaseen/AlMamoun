namespace AlMamoun.Domain.Restaurant.Sessions;

/// <summary>تصفير درج المطعم. الجدول: RestResetDrawer000</summary>
public class RestaurantDrawerReset : AggregateRoot
{
    public Guid User { get; private set; }
    public DateTime Date { get; private set; } = NoDate;
    public long EntryNumber { get; private set; }
    public Guid DrawerId { get; private set; }  // DrawerID
    public decimal Recycled { get; private set; }
    public decimal Cashed { get; private set; }

    private RestaurantDrawerReset() { }

    public RestaurantDrawerReset(Guid drawerId)
    {
        DrawerId = NotEmpty(drawerId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        Guid? user = null, DateTime? date = null, long? entryNumber = null, decimal? recycled = null,
        decimal? cashed = null)
    {
        User = user ?? User;
        Date = date ?? Date;
        EntryNumber = entryNumber ?? EntryNumber;
        Recycled = recycled ?? Recycled;
        Cashed = cashed ?? Cashed;
    }

    private readonly List<RestaurantDrawerResetItem> _items = [];

    public IReadOnlyList<RestaurantDrawerResetItem> Items => _items;

    public void AddItem(RestaurantDrawerResetItem item)
    {
        item.AttachTo(Id, _items.Count == 0 ? 1 : _items.Max(x => x.Number) + 1);
        _items.Add(item);
    }

    public void RemoveItem(Guid id) => _items.RemoveAll(x => x.Id == id);
}
