namespace AlMamoun.Domain.Inventory.Stores;

/// <summary>محضر جرد لمستودع. الجدول: InvReconcileHeader000</summary>
/// <remarks>لا يوجد في الجدول عمود للمستودع: يُعرف من فاتورتي التسوية بعد توليدهما، ويُكتب اسمه في الوصف.</remarks>
public class StockCount : AggregateRoot
{
    public DateTime Date { get; private set; } = NoDate;
    public string Description { get; private set; } = string.Empty;  // Desc
    public int Number { get; private set; }  // Num
    public Guid UserId { get; private set; }  // UserGUID
    public string Note { get; private set; } = string.Empty;

    private readonly List<StockCountItem> _items = [];

    public IReadOnlyList<StockCountItem> Items => _items;

    private StockCount() { }

    public StockCount(int number, DateTime date, Guid userId)
    {
        Number = number;
        Date = date;
        UserId = userId;
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(DateTime? date = null, string? description = null, string? note = null)
    {
        Date = date ?? Date;
        Description = Limit(description, Description, 250);
        Note = Limit(note, Note, 250);
    }

    /// <summary>يستبدل الأسطر كلها بترتيبها الممرَّر.</summary>
    /// <param name="nameOf">اسم المادة، لرسالة الخطأ.</param>
    public void SetItems(IReadOnlyList<StockCountItem> items, Func<Guid, string> nameOf)
    {
        var repeated = items.GroupBy(i => (i.MaterialId, i.ExpireDate, i.SerialNumber.ToUpperInvariant())).FirstOrDefault(g => g.Count() > 1);
        Ensure(repeated is null, "StockCountItem", Messages.StockCountItemRepeated, repeated is null ? "" : nameOf(repeated.Key.MaterialId));
        _items.Clear();
        for (var i = 0; i < items.Count; i++)
            items[i].AttachTo(Id, i + 1);
        _items.AddRange(items);
    }
}
