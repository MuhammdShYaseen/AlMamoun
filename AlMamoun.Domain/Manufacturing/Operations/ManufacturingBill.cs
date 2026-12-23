namespace AlMamoun.Domain.Manufacturing.Operations;

/// <summary>فاتورة ولّدتها عملية التصنيع. الجدول: MB000</summary>
public class ManufacturingBill : Entity
{
    public ManufacturingBillType Type { get; private set; }
    public Guid ManufacturingOperationId { get; private set; }  // ManGUID
    public Guid BillId { get; private set; }  // BillGUID

    private ManufacturingBill() { }

    public ManufacturingBill(Guid billId)
    {
        BillId = NotEmpty(billId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(ManufacturingBillType? type = null)
    {
        Type = type ?? Type;
    }

    internal void AttachTo(Guid parentId)
    {
        ManufacturingOperationId = parentId;
    }
}
