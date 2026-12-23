namespace AlMamoun.Domain.PointOfSale.Sessions;

/// <summary>تصفير درج النقدية. الجدول: POSResetDrawer000</summary>
public class PosDrawerReset : AggregateRoot
{
    public Guid User { get; private set; }
    public DateTime Date { get; private set; } = NoDate;
    public long EntryNumber { get; private set; }
    public Guid DrawerId { get; private set; }  // DrawerID
    public decimal Recycled { get; private set; }
    public decimal Cashed { get; private set; }

    private PosDrawerReset() { }

    public PosDrawerReset(Guid drawerId)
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

    private readonly List<PosDrawerResetItem> _items = [];

    public IReadOnlyList<PosDrawerResetItem> Items => _items;

    public void AddItem(PosDrawerResetItem item)
    {
        item.AttachTo(Id, _items.Count == 0 ? 1 : _items.Max(x => x.Number) + 1);
        _items.Add(item);
    }

    public void RemoveItem(Guid id) => _items.RemoveAll(x => x.Id == id);
}
