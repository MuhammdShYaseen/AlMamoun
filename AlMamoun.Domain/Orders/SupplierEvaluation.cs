namespace AlMamoun.Domain.Orders;

/// <summary>تقييم مورد. الجدول: EVS000</summary>
public class SupplierEvaluation : AggregateRoot
{
    public int Number { get; private set; }
    public Guid SupplierId { get; private set; }  // SupplierGuid
    public string SupplierName { get; private set; } = string.Empty;
    public Guid OrderTypeId { get; private set; }  // POTypeGuid
    public string OrderTypeName { get; private set; } = string.Empty;  // POTypeName
    public int OrderNumber { get; private set; }  // PONumber
    public DateTime Date { get; private set; } = NoDate;
    public string Remarks { get; private set; } = string.Empty;
    public int Security { get; private set; }

    private SupplierEvaluation() { }

    public SupplierEvaluation(Guid supplierId)
    {
        SupplierId = NotEmpty(supplierId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, string? supplierName = null, Guid? orderTypeId = null, string? orderTypeName = null,
        int? orderNumber = null, DateTime? date = null, string? remarks = null, int? security = null)
    {
        Number = number ?? Number;
        SupplierName = Limit(supplierName, SupplierName, 250);
        OrderTypeId = orderTypeId ?? OrderTypeId;
        OrderTypeName = Limit(orderTypeName, OrderTypeName, 250);
        OrderNumber = orderNumber ?? OrderNumber;
        Date = date ?? Date;
        Remarks = Limit(remarks, Remarks, 1000);
        Security = security ?? Security;
    }

    private readonly List<SupplierEvaluationItem> _items = [];

    public IReadOnlyList<SupplierEvaluationItem> Items => _items;

    public void AddItem(SupplierEvaluationItem item)
    {
        item.AttachTo(Id);
        _items.Add(item);
    }

    public void RemoveItem(Guid id) => _items.RemoveAll(x => x.Id == id);
}
