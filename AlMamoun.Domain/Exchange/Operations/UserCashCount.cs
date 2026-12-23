namespace AlMamoun.Domain.Exchange.Operations;

/// <summary>جرد صندوق مستخدم بالفئات. الجدول: TrnUserBalanceByCatigory000</summary>
public class UserCashCount : AggregateRoot
{
    public Guid UserId { get; private set; }  // UserGuid
    public DateTime Date { get; private set; } = NoDate;
    public int Number { get; private set; }
    public Guid ExchangeTypesId { get; private set; }  // ExchangeTypesGuid

    private UserCashCount() { }

    public UserCashCount(Guid userId)
    {
        UserId = NotEmpty(userId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(DateTime? date = null, int? number = null, Guid? exchangeTypesId = null)
    {
        Date = date ?? Date;
        Number = number ?? Number;
        ExchangeTypesId = exchangeTypesId ?? ExchangeTypesId;
    }

    private readonly List<UserCashCountItem> _items = [];

    public IReadOnlyList<UserCashCountItem> Items => _items;

    public void AddItem(UserCashCountItem item)
    {
        item.AttachTo(Id, _items.Count == 0 ? 1 : _items.Max(x => x.Number) + 1);
        _items.Add(item);
    }

    public void RemoveItem(Guid id) => _items.RemoveAll(x => x.Id == id);
}
