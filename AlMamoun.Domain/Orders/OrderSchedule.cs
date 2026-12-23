namespace AlMamoun.Domain.Orders;

/// <summary>جدولة زمنية لطلب. الجدول: OrderTimeSchedule000</summary>
public class OrderSchedule : AggregateRoot
{
    public Guid OrderId { get; private set; }  // OrderGUID
    public Guid OrderTypeId { get; private set; }  // OrderTypeGUID
    public int CalculationOption { get; private set; }  // CalcOption

    private OrderSchedule() { }

    public OrderSchedule(Guid orderId)
    {
        OrderId = NotEmpty(orderId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(Guid? orderTypeId = null, int? calculationOption = null)
    {
        OrderTypeId = orderTypeId ?? OrderTypeId;
        CalculationOption = calculationOption ?? CalculationOption;
    }

    private readonly List<OrderScheduleItem> _items = [];

    public IReadOnlyList<OrderScheduleItem> Items => _items;

    public void AddItem(OrderScheduleItem item)
    {
        item.AttachTo(Id);
        _items.Add(item);
    }

    public void RemoveItem(Guid id) => _items.RemoveAll(x => x.Id == id);
}
