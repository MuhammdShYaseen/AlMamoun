namespace AlMamoun.Domain.Restaurant.Orders;

/// <summary>طلب مطعم. الجدول: RestOrder000</summary>
public class RestaurantOrder : AggregateRoot
{
    public int Number { get; private set; }  // Number (float)
    public int Type { get; private set; }
    public int State { get; private set; }
    public Guid CashierId { get; private set; }  // CashierID
    public Guid FinishCashierId { get; private set; }  // FinishCashierID
    public Guid BranchId { get; private set; }  // BranchID
    public DateTime Date { get; private set; } = NoDate;
    public string Notes { get; private set; } = string.Empty;
    public decimal Cashed { get; private set; }
    public decimal Discount { get; private set; }
    public decimal Added { get; private set; }
    public decimal Tax { get; private set; }
    public decimal SubTotal { get; private set; }
    public Guid CustomerId { get; private set; }  // CustomerID
    public Guid DeferredAccountId { get; private set; }  // DeferredAccountID
    public Guid CurrencyId { get; private set; }  // CurrencyID
    public int IsPrinted { get; private set; }
    public string HostName { get; private set; } = string.Empty;
    public int BillNumber { get; private set; }  // BillNumber (float)
    public Guid DepartmentId { get; private set; }  // DepartmentID
    public Guid GuestId { get; private set; }  // GuestID
    public Guid PaymentsPackageId { get; private set; }  // PaymentsPackageID
    public DateTime Opening { get; private set; } = NoDate;
    public DateTime Preparing { get; private set; } = NoDate;
    public DateTime Receipting { get; private set; } = NoDate;
    public DateTime Closing { get; private set; } = NoDate;
    public long Version { get; private set; }
    public long Period { get; private set; }
    public long PrintTimes { get; private set; }
    public string ExternalcustomerName { get; private set; } = string.Empty;
    public decimal Ordernumber { get; private set; }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, int? type = null, int? state = null, Guid? cashierId = null, Guid? finishCashierId = null,
        Guid? branchId = null, DateTime? date = null, string? notes = null, decimal? cashed = null,
        decimal? discount = null, decimal? added = null, decimal? tax = null, decimal? subTotal = null,
        Guid? customerId = null, Guid? deferredAccountId = null, Guid? currencyId = null, int? isPrinted = null,
        string? hostName = null, int? billNumber = null, Guid? departmentId = null, Guid? guestId = null,
        Guid? paymentsPackageId = null, DateTime? opening = null, DateTime? preparing = null,
        DateTime? receipting = null, DateTime? closing = null, long? version = null, long? period = null,
        long? printTimes = null, string? externalcustomerName = null, decimal? ordernumber = null)
    {
        Number = number ?? Number;
        Type = type ?? Type;
        State = state ?? State;
        CashierId = cashierId ?? CashierId;
        FinishCashierId = finishCashierId ?? FinishCashierId;
        BranchId = branchId ?? BranchId;
        Date = date ?? Date;
        Notes = Limit(notes, Notes, 250);
        Cashed = cashed ?? Cashed;
        Discount = discount ?? Discount;
        Added = added ?? Added;
        Tax = tax ?? Tax;
        SubTotal = subTotal ?? SubTotal;
        CustomerId = customerId ?? CustomerId;
        DeferredAccountId = deferredAccountId ?? DeferredAccountId;
        CurrencyId = currencyId ?? CurrencyId;
        IsPrinted = isPrinted ?? IsPrinted;
        HostName = Limit(hostName, HostName, 250);
        BillNumber = billNumber ?? BillNumber;
        DepartmentId = departmentId ?? DepartmentId;
        GuestId = guestId ?? GuestId;
        PaymentsPackageId = paymentsPackageId ?? PaymentsPackageId;
        Opening = opening ?? Opening;
        Preparing = preparing ?? Preparing;
        Receipting = receipting ?? Receipting;
        Closing = closing ?? Closing;
        Version = version ?? Version;
        Period = period ?? Period;
        PrintTimes = printTimes ?? PrintTimes;
        ExternalcustomerName = Limit(externalcustomerName, ExternalcustomerName, 100);
        Ordernumber = ordernumber ?? Ordernumber;
    }

    private readonly List<RestaurantOrderItem> _items = [];
    private readonly List<RestaurantOrderTable> _tables = [];
    private readonly List<RestaurantOrderDiscountCard> _discountCards = [];
    private readonly List<RestaurantOrderAdjustment> _adjustments = [];

    public IReadOnlyList<RestaurantOrderItem> Items => _items;
    public IReadOnlyList<RestaurantOrderTable> Tables => _tables;
    public IReadOnlyList<RestaurantOrderDiscountCard> DiscountCards => _discountCards;
    public IReadOnlyList<RestaurantOrderAdjustment> Adjustments => _adjustments;

    public void AddItem(RestaurantOrderItem item)
    {
        item.AttachTo(Id, _items.Count == 0 ? 1 : _items.Max(x => x.Number) + 1);
        _items.Add(item);
    }

    public void RemoveItem(Guid id) => _items.RemoveAll(x => x.Id == id);

    public void AddTable(RestaurantOrderTable table)
    {
        table.AttachTo(Id, _tables.Count == 0 ? 1 : _tables.Max(x => x.Number) + 1);
        _tables.Add(table);
    }

    public void RemoveTable(Guid id) => _tables.RemoveAll(x => x.Id == id);

    public void AddDiscountCard(RestaurantOrderDiscountCard discountCard)
    {
        discountCard.AttachTo(Id);
        _discountCards.Add(discountCard);
    }

    public void RemoveDiscountCard(Guid id) => _discountCards.RemoveAll(x => x.Id == id);

    public void AddAdjustment(RestaurantOrderAdjustment adjustment)
    {
        adjustment.AttachTo(Id, _adjustments.Count == 0 ? 1 : _adjustments.Max(x => x.Number) + 1);
        _adjustments.Add(adjustment);
    }

    public void RemoveAdjustment(Guid id) => _adjustments.RemoveAll(x => x.Id == id);
}
