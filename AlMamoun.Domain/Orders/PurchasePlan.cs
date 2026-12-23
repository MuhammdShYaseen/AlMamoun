namespace AlMamoun.Domain.Orders;

/// <summary>خطة شراء من مورد. الجدول: ppo000</summary>
public class PurchasePlan : AggregateRoot
{
    public int Number { get; private set; }  // Number (float)
    public string OrderNumber { get; private set; } = string.Empty;  // OrderNum
    public Guid Supplier { get; private set; }
    public DateTime Date { get; private set; } = NoDate;
    public Guid CurrencyId { get; private set; }  // CurrencyGUID
    public decimal CurrencyRate { get; private set; }  // CurrencyVal
    public string Notes { get; private set; } = string.Empty;
    public Guid OrderId { get; private set; }  // POGuid
    public Guid TypeId { get; private set; }  // TypeGUID
    public int Security { get; private set; }
    public int Type { get; private set; }
    public bool IsNotAvailableQuantity { get; private set; }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, string? orderNumber = null, Guid? supplier = null, DateTime? date = null,
        Guid? currencyId = null, decimal? currencyRate = null, string? notes = null, Guid? orderId = null,
        Guid? typeId = null, int? security = null, int? type = null, bool? isNotAvailableQuantity = null)
    {
        Number = number ?? Number;
        OrderNumber = Limit(orderNumber, OrderNumber, 250);
        Supplier = supplier ?? Supplier;
        Date = date ?? Date;
        CurrencyId = currencyId ?? CurrencyId;
        CurrencyRate = currencyRate ?? CurrencyRate;
        Notes = Limit(notes, Notes, 250);
        OrderId = orderId ?? OrderId;
        TypeId = typeId ?? TypeId;
        Security = security ?? Security;
        Type = type ?? Type;
        IsNotAvailableQuantity = isNotAvailableQuantity ?? IsNotAvailableQuantity;
    }

    private readonly List<PurchasePlanItem> _items = [];

    public IReadOnlyList<PurchasePlanItem> Items => _items;

    public void AddItem(PurchasePlanItem item)
    {
        item.AttachTo(Id);
        _items.Add(item);
    }

    public void RemoveItem(Guid id) => _items.RemoveAll(x => x.Id == id);
}
