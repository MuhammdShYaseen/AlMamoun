namespace AlMamoun.Domain.PointOfSale.Orders;

/// <summary>طلب نقطة بيع. الجدول: POSOrder000</summary>
public class PosOrder : AggregateRoot
{
    public int Number { get; private set; }  // Number (float)
    public decimal Serial { get; private set; }
    public int Type { get; private set; }
    public Guid CashierId { get; private set; }  // CashierID
    public Guid FinishCashierId { get; private set; }  // FinishCashierID
    public Guid BranchId { get; private set; }  // BranchID
    public int State { get; private set; }
    public DateTime Date { get; private set; } = NoDate;
    public string Notes { get; private set; } = string.Empty;
    public decimal Payment { get; private set; }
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
    public Guid PaymentsPackageId { get; private set; }  // PaymentsPackageID
    public Guid UserBillsId { get; private set; }  // UserBillsID

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, decimal? serial = null, int? type = null, Guid? cashierId = null,
        Guid? finishCashierId = null, Guid? branchId = null, int? state = null, DateTime? date = null,
        string? notes = null, decimal? payment = null, decimal? cashed = null, decimal? discount = null,
        decimal? added = null, decimal? tax = null, decimal? subTotal = null, Guid? customerId = null,
        Guid? deferredAccountId = null, Guid? currencyId = null, int? isPrinted = null, string? hostName = null,
        int? billNumber = null, Guid? paymentsPackageId = null, Guid? userBillsId = null)
    {
        Number = number ?? Number;
        Serial = serial ?? Serial;
        Type = type ?? Type;
        CashierId = cashierId ?? CashierId;
        FinishCashierId = finishCashierId ?? FinishCashierId;
        BranchId = branchId ?? BranchId;
        State = state ?? State;
        Date = date ?? Date;
        Notes = Limit(notes, Notes, 250);
        Payment = payment ?? Payment;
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
        PaymentsPackageId = paymentsPackageId ?? PaymentsPackageId;
        UserBillsId = userBillsId ?? UserBillsId;
    }

    private readonly List<PosOrderItem> _items = [];
    private readonly List<PosOrderAddition> _additions = [];
    private readonly List<PosOrderDiscount> _discounts = [];
    private readonly List<PosOrderDiscountCard> _discountCards = [];

    public IReadOnlyList<PosOrderItem> Items => _items;
    public IReadOnlyList<PosOrderAddition> Additions => _additions;
    public IReadOnlyList<PosOrderDiscount> Discounts => _discounts;
    public IReadOnlyList<PosOrderDiscountCard> DiscountCards => _discountCards;

    public void AddItem(PosOrderItem item)
    {
        item.AttachTo(Id, _items.Count == 0 ? 1 : _items.Max(x => x.Number) + 1);
        _items.Add(item);
    }

    public void RemoveItem(Guid id) => _items.RemoveAll(x => x.Id == id);

    public void AddAddition(PosOrderAddition addition)
    {
        addition.AttachTo(Id, _additions.Count == 0 ? 1 : _additions.Max(x => x.Number) + 1);
        _additions.Add(addition);
    }

    public void RemoveAddition(Guid id) => _additions.RemoveAll(x => x.Id == id);

    public void AddDiscount(PosOrderDiscount discount)
    {
        discount.AttachTo(Id, _discounts.Count == 0 ? 1 : _discounts.Max(x => x.Number) + 1);
        _discounts.Add(discount);
    }

    public void RemoveDiscount(Guid id) => _discounts.RemoveAll(x => x.Id == id);

    public void AddDiscountCard(PosOrderDiscountCard discountCard)
    {
        discountCard.AttachTo(Id);
        _discountCards.Add(discountCard);
    }

    public void RemoveDiscountCard(Guid id) => _discountCards.RemoveAll(x => x.Id == id);
}
