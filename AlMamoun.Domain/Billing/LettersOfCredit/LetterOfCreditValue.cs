namespace AlMamoun.Domain.Billing.LettersOfCredit;

/// <summary>قيمة بند كلفة لفاتورة. الجدول: lbf000</summary>
public class LetterOfCreditValue : AggregateRoot
{
    public Guid BillId { get; private set; }  // BillGUID
    public Guid LetterOfCreditFieldId { get; private set; }  // LBtFieldGUID
    /// <summary>بالعملة الأساسية، كمبالغ الفاتورة كلها.</summary>
    public decimal Value { get; private set; }  // Val
    public Guid CurrencyId { get; private set; }  // CurrencyGUID
    public decimal CurrencyRate { get; private set; }  // CurrencyVal

    private LetterOfCreditValue() { }

    public LetterOfCreditValue(Guid billId, Guid letterOfCreditFieldId, decimal value, Guid currencyId, decimal currencyRate)
    {
        Ensure(value >= 0, "LetterOfCreditValue", Messages.LetterOfCreditValueNegative);
        BillId = NotEmpty(billId);
        LetterOfCreditFieldId = NotEmpty(letterOfCreditFieldId);
        Value = value;
        CurrencyId = currencyId;
        CurrencyRate = currencyRate;
    }
}
