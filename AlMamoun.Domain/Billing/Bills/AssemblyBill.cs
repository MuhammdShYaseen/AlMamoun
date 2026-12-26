namespace AlMamoun.Domain.Billing.Bills;

/// <summary>
/// فاتورة تجميع: فاتورة تخرج المكوّنات، وفاتورة تدخل المادة المجمّعة، وفاتورة بيع اختيارية. الجدول: AssemBill000
/// </summary>
public class AssemblyBill : AggregateRoot
{
    public Guid OutBillId { get; private set; }  // OutBillGUID
    public Guid InBillId { get; private set; }  // InBillGUID

    /// <summary>فاتورة البيع، أو Guid.Empty إذا كان التجميع إلى المستودع فقط.</summary>
    public Guid FinalBillId { get; private set; }  // FinalBillGuid

    /// <summary>لا يقرؤه أي إجراء في القاعدة الأصلية، فيبقى كما جاء.</summary>
    public int Old { get; private set; }  // bOld

    /// <summary>قد تأتي من البرنامج الأصلي، ولا تُنشأ هنا.</summary>
    public Guid VirtualFinalBillId { get; private set; }  // VirtualFinalBillGUID

    private AssemblyBill() { }

    public AssemblyBill(Guid outBillId, Guid inBillId)
    {
        OutBillId = NotEmpty(outBillId);
        InBillId = NotEmpty(inBillId);
    }

    public void SetFinalBill(Guid finalBillId) => FinalBillId = NotEmpty(finalBillId);
}
