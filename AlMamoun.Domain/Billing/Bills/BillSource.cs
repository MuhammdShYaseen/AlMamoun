namespace AlMamoun.Domain.Billing.Bills;

/// <summary>رابط الفاتورة بالمستند الذي ولّدها. الجدول: BillRel000</summary>
public class BillSource : AggregateRoot
{
    public int Type { get; private set; }
    public Guid BillId { get; private set; }  // BillGUID
    public Guid ParentId { get; private set; }  // ParentGUID
    public int ParentNumber { get; private set; }

    private BillSource() { }

    public BillSource(Guid parentId)
    {
        ParentId = NotEmpty(parentId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(int? type = null, Guid? billId = null, int? parentNumber = null)
    {
        Type = type ?? Type;
        BillId = billId ?? BillId;
        ParentNumber = parentNumber ?? ParentNumber;
    }
}
