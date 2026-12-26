namespace AlMamoun.Domain.Billing.Bills;

/// <summary>فاتورة نُسخت إلى نمط آخر. الجدول: BillCopied000</summary>
/// <remarks>معرّف السطر في هذا الجدول رقم، و Id غير مخزّن فيه.</remarks>
public class BillCopy : AggregateRoot
{
    public int Number { get; private set; }  // Id
    public Guid SourceBillId { get; private set; }  // CopiedGUID
    public Guid NewBillId { get; private set; }  // NewCopiedGUID

    private BillCopy() { }

    public BillCopy(int number, Guid sourceBillId, Guid newBillId)
    {
        Number = number;
        SourceBillId = NotEmpty(sourceBillId);
        NewBillId = NotEmpty(newBillId);
    }
}
