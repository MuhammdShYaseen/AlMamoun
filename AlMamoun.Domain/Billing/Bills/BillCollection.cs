namespace AlMamoun.Domain.Billing.Bills;

/// <summary>فاتورة دخلت في فاتورة مجمّعة مع غيرها. الجدول: BillColected000</summary>
/// <remarks>معرّف السطر في هذا الجدول رقم، و Id غير مخزّن فيه.</remarks>
public class BillCollection : AggregateRoot
{
    public int Number { get; private set; }  // Id
    public Guid SourceBillId { get; private set; }  // CollectedGUID
    public Guid NewBillId { get; private set; }  // NewCollectedGUID

    private BillCollection() { }

    public BillCollection(int number, Guid sourceBillId, Guid newBillId)
    {
        Number = number;
        SourceBillId = NotEmpty(sourceBillId);
        NewBillId = NotEmpty(newBillId);
    }
}
