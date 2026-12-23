namespace AlMamoun.Domain.Orders;

/// <summary>حالة من حالات الطلبيات. الجدول: oit000</summary>
public class OrderState : AggregateRoot
{
    public int Number { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string LatinName { get; private set; } = string.Empty;
    public int Type { get; private set; }
    public int PostQuantity { get; private set; }  // PostQty
    public int Operation { get; private set; }
    public int Security { get; private set; }
    public Guid BillId { get; private set; }  // BillGuid
    public bool QuantityStageCompleted { get; private set; }  // QtyStageCompleted
    public bool FixedDefaultBillType { get; private set; }
    public int BillType { get; private set; }

    private OrderState() { }

    public OrderState(string name)
    {
        Name = NotBlank(name, Name, 250);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, string? name = null, string? latinName = null, int? type = null, int? postQuantity = null,
        int? operation = null, int? security = null, Guid? billId = null, bool? quantityStageCompleted = null,
        bool? fixedDefaultBillType = null, int? billType = null)
    {
        Number = number ?? Number;
        Name = NotBlank(name, Name, 250);
        LatinName = Limit(latinName, LatinName, 250);
        Type = type ?? Type;
        PostQuantity = postQuantity ?? PostQuantity;
        Operation = operation ?? Operation;
        Security = security ?? Security;
        BillId = billId ?? BillId;
        QuantityStageCompleted = quantityStageCompleted ?? QuantityStageCompleted;
        FixedDefaultBillType = fixedDefaultBillType ?? FixedDefaultBillType;
        BillType = billType ?? BillType;
    }
}
