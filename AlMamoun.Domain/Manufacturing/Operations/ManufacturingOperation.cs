namespace AlMamoun.Domain.Manufacturing.Operations;

/// <summary>عملية تصنيع أو نموذجها المعياري. الجدول: MN000</summary>
public class ManufacturingOperation : AggregateRoot, IBranchDocument
{
    public ManufacturingOperationType Type { get; private set; }
    public int Number { get; private set; }  // Number (float)
    public DateTime Date { get; private set; } = NoDate;
    public DateTime InDate { get; private set; } = NoDate;
    public DateTime OutDate { get; private set; } = NoDate;
    public decimal Quantity { get; private set; }  // Qty
    public string Notes { get; private set; } = string.Empty;
    public int Security { get; private set; }
    public int Flags { get; private set; }
    public int PriceType { get; private set; }  // PriceType (float)
    public decimal CurrencyRate { get; private set; }  // CurrencyVal
    public decimal UnitPrice { get; private set; }
    public decimal TotalPrice { get; private set; }
    public Guid FormId { get; private set; }  // FormGUID
    public Guid InStoreId { get; private set; }  // InStoreGUID
    public Guid OutStoreId { get; private set; }  // OutStoreGUID
    public Guid InAccountId { get; private set; }  // InAccountGUID
    public Guid OutAccountId { get; private set; }  // OutAccountGUID
    public Guid InCostCenterId { get; private set; }  // InCostGUID
    public Guid OutCostCenterId { get; private set; }  // OutCostGUID
    public Guid InTempAccountId { get; private set; }  // InTempAccGUID
    public Guid OutTempAccountId { get; private set; }  // OutTempAccGUID
    public Guid CurrencyId { get; private set; }  // CurrencyGUID
    public string Lot { get; private set; } = string.Empty;  // LOT
    public decimal ProductionTime { get; private set; }
    public Guid BranchId { get; private set; }  // BranchGUID
    public Guid CostSemiId { get; private set; }  // CostSemiGUID
    public decimal ActualTime { get; private set; }
    public long PhaseNumber { get; private set; }

    private ManufacturingOperation() { }

    public ManufacturingOperation(Guid formId)
    {
        FormId = NotEmpty(formId);
    }

    public void SetBranch(Guid branchId) => BranchId = branchId;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        ManufacturingOperationType? type = null, int? number = null, DateTime? date = null, DateTime? inDate = null,
        DateTime? outDate = null, decimal? quantity = null, string? notes = null, int? security = null,
        int? flags = null, int? priceType = null, decimal? currencyRate = null, decimal? unitPrice = null,
        decimal? totalPrice = null, Guid? inStoreId = null, Guid? outStoreId = null, Guid? inAccountId = null,
        Guid? outAccountId = null, Guid? inCostCenterId = null, Guid? outCostCenterId = null,
        Guid? inTempAccountId = null, Guid? outTempAccountId = null, Guid? currencyId = null, string? lot = null,
        decimal? productionTime = null, Guid? branchId = null, Guid? costSemiId = null, decimal? actualTime = null,
        long? phaseNumber = null)
    {
        Type = type ?? Type;
        Number = number ?? Number;
        Date = date ?? Date;
        InDate = inDate ?? InDate;
        OutDate = outDate ?? OutDate;
        Quantity = quantity ?? Quantity;
        Notes = Limit(notes, Notes, 250);
        Security = security ?? Security;
        Flags = flags ?? Flags;
        PriceType = priceType ?? PriceType;
        CurrencyRate = currencyRate ?? CurrencyRate;
        UnitPrice = unitPrice ?? UnitPrice;
        TotalPrice = totalPrice ?? TotalPrice;
        InStoreId = inStoreId ?? InStoreId;
        OutStoreId = outStoreId ?? OutStoreId;
        InAccountId = inAccountId ?? InAccountId;
        OutAccountId = outAccountId ?? OutAccountId;
        InCostCenterId = inCostCenterId ?? InCostCenterId;
        OutCostCenterId = outCostCenterId ?? OutCostCenterId;
        InTempAccountId = inTempAccountId ?? InTempAccountId;
        OutTempAccountId = outTempAccountId ?? OutTempAccountId;
        CurrencyId = currencyId ?? CurrencyId;
        Lot = Limit(lot, Lot, 100);
        ProductionTime = productionTime ?? ProductionTime;
        BranchId = branchId ?? BranchId;
        CostSemiId = costSemiId ?? CostSemiId;
        ActualTime = actualTime ?? ActualTime;
        PhaseNumber = phaseNumber ?? PhaseNumber;
    }

    private readonly List<ManufacturingItem> _items = [];
    private readonly List<ManufacturingCost> _costs = [];
    private readonly List<ManufacturingBill> _bills = [];

    public IReadOnlyList<ManufacturingItem> Items => _items;
    public IReadOnlyList<ManufacturingCost> Costs => _costs;
    public IReadOnlyList<ManufacturingBill> Bills => _bills;

    public void AddItem(ManufacturingItem item)
    {
        item.AttachTo(Id, _items.Count == 0 ? 1 : _items.Max(x => x.Number) + 1);
        _items.Add(item);
    }

    public void RemoveItem(Guid id) => _items.RemoveAll(x => x.Id == id);

    public void AddCost(ManufacturingCost cost)
    {
        cost.AttachTo(Id, _costs.Count == 0 ? 1 : _costs.Max(x => x.Number) + 1);
        _costs.Add(cost);
    }

    public void RemoveCost(Guid id) => _costs.RemoveAll(x => x.Id == id);

    public void AddBill(ManufacturingBill bill)
    {
        bill.AttachTo(Id);
        _bills.Add(bill);
    }

    public void RemoveBill(Guid id) => _bills.RemoveAll(x => x.Id == id);
}
