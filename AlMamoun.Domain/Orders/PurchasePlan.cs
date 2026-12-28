namespace AlMamoun.Domain.Orders;

/// <summary>خطة شراء: أقلام من طلبيات البيع تُحضَّر من مورد واحد، ثم تُولَّد منها طلبية شراء. الجدول: ppo000</summary>
public class PurchasePlan : AggregateRoot
{
    public int Number { get; private set; }  // Number (float)
    public string Code { get; private set; } = string.Empty;  // OrderNum
    /// <summary>المورد. من بطاقات الزبائن.</summary>
    public Guid SupplierCustomerId { get; private set; }  // Supplier
    public DateTime Date { get; private set; } = NoDate;
    public Guid CurrencyId { get; private set; }  // CurrencyGUID
    public decimal CurrencyRate { get; private set; }  // CurrencyVal
    public string Notes { get; private set; } = string.Empty;
    /// <summary>طلبية الشراء المولّدة. فارغ حتى تُولَّد.</summary>
    public Guid PurchaseOrderId { get; private set; }  // POGuid
    /// <summary>نمط طلبية الشراء التي ستُولَّد.</summary>
    public Guid OrderTypeId { get; private set; }  // TypeGUID
    public int Security { get; private set; }
    /// <summary>لا يستعمله أي إجراء في القاعدة الأصلية. يبقى كما جاء.</summary>
    public int Type { get; private set; }
    /// <summary>كميات الخطة هي ما لا يتوفر فقط، لا كل ما في الطلبيات.</summary>
    public bool OnlyShortage { get; private set; }  // IsNotAvailableQuantity

    private readonly List<PurchasePlanItem> _items = [];

    public IReadOnlyList<PurchasePlanItem> Items => _items;

    private PurchasePlan() { }

    public PurchasePlan(int number)
    {
        Number = number;
        Code = number.ToString();
    }

    public override string ToString() => Code;

    public bool IsOrdered => PurchaseOrderId != Guid.Empty;

    public void EnsureNotOrdered() => Ensure(!IsOrdered, "PlanOrdered", Messages.PurchasePlanOrdered, Code);

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? code = null, Guid? supplierId = null, DateTime? date = null, Guid? currencyId = null, decimal? currencyRate = null,
        string? notes = null, Guid? orderTypeId = null, bool? onlyShortage = null)
    {
        EnsureNotOrdered();
        Code = NotBlank(code, Code, 250);
        SupplierCustomerId = NotEmpty(supplierId ?? SupplierCustomerId);
        Date = date ?? Date;
        CurrencyId = currencyId ?? CurrencyId;
        CurrencyRate = currencyRate ?? CurrencyRate;
        Notes = Limit(notes, Notes, 250);
        OrderTypeId = NotEmpty(orderTypeId ?? OrderTypeId);
        OnlyShortage = onlyShortage ?? OnlyShortage;
    }

    public void SetItems(IEnumerable<PurchasePlanItem> items)
    {
        EnsureNotOrdered();
        _items.Clear();
        foreach (var item in items)
        {
            Ensure(_items.All(i => i.OrderItemId != item.OrderItemId), "PlanItem", Messages.PurchasePlanItemRepeated);
            item.AttachTo(Id);
            _items.Add(item);
        }
        Ensure(_items.Count > 0, "PlanItems", Messages.PurchasePlanEmpty, Code);
    }

    public void RemoveItemsOf(Guid salesOrderId) => _items.RemoveAll(i => i.SalesOrderId == salesOrderId);

    public void SetPurchaseOrder(Guid orderId)
    {
        EnsureNotOrdered();
        PurchaseOrderId = NotEmpty(orderId);
    }

    /// <summary>حُذفت طلبية الشراء، فتعود الخطة قابلة للتعديل.</summary>
    public void ClearPurchaseOrder() => PurchaseOrderId = Guid.Empty;
}
