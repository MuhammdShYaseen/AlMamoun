namespace AlMamoun.Domain.Billing.Bills;

/// <summary>فاتورة تجميع والفواتير المولدة. الجدول: AssemBill000</summary>
public class AssemblyBill : AggregateRoot
{
    public Guid OutBillId { get; private set; }  // OutBillGUID
    public Guid InBillId { get; private set; }  // InBillGUID
    public Guid FinalBillId { get; private set; }  // FinalBillGuid
    public int Old { get; private set; }  // bOld
    public Guid VirtualFinalBillId { get; private set; }  // VirtualFinalBillGUID

    private AssemblyBill() { }

    public AssemblyBill(Guid outBillId, Guid inBillId)
    {
        OutBillId = NotEmpty(outBillId);
        InBillId = NotEmpty(inBillId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(Guid? finalBillId = null, int? old = null, Guid? virtualFinalBillId = null)
    {
        FinalBillId = finalBillId ?? FinalBillId;
        Old = old ?? Old;
        VirtualFinalBillId = virtualFinalBillId ?? VirtualFinalBillId;
    }
}
