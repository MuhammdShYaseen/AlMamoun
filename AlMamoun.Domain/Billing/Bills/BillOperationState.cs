namespace AlMamoun.Domain.Billing.Bills;

/// <summary>حالة عملية بين فاتورتين. الجدول: BillOperationState000</summary>
public class BillOperationState : AggregateRoot
{
    public Guid InBillId { get; private set; }  // InBillGUID
    public Guid OutBillId { get; private set; }  // OutBillGUID
    public Guid UserId { get; private set; }  // UserGUID
    public int BillState { get; private set; }  // BuState

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        Guid? inBillId = null, Guid? outBillId = null, Guid? userId = null, int? billState = null)
    {
        InBillId = inBillId ?? InBillId;
        OutBillId = outBillId ?? OutBillId;
        UserId = userId ?? UserId;
        BillState = billState ?? BillState;
    }
}
