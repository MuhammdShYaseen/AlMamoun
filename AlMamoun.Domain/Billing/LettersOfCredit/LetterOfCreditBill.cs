namespace AlMamoun.Domain.Billing.LettersOfCredit;

/// <summary>فاتورة مرتبطة بنمط اعتماد. الجدول: lbRel000</summary>
public class LetterOfCreditBill : AggregateRoot
{
    public Guid BillId { get; private set; }  // BillGUID
    public Guid LetterOfCreditBillTypeId { get; private set; }  // LBTypeGUID

    private LetterOfCreditBill() { }

    public LetterOfCreditBill(Guid billId, Guid letterOfCreditBillTypeId)
    {
        BillId = NotEmpty(billId);
        LetterOfCreditBillTypeId = NotEmpty(letterOfCreditBillTypeId);
    }
}
