namespace AlMamoun.Domain.Billing.LettersOfCredit;

/// <summary>قيمة حقل الكلفة لفاتورة. الجدول: lbf000</summary>
public class LetterOfCreditValue : AggregateRoot
{
    public Guid BillId { get; private set; }  // BillGUID
    public Guid LetterOfCreditFieldId { get; private set; }  // LBtFieldGUID
    public decimal Value { get; private set; }  // Val
    public Guid CurrencyId { get; private set; }  // CurrencyGUID
    public decimal CurrencyRate { get; private set; }  // CurrencyVal

    private LetterOfCreditValue() { }

    public LetterOfCreditValue(Guid billId, Guid letterOfCreditFieldId)
    {
        BillId = NotEmpty(billId);
        LetterOfCreditFieldId = NotEmpty(letterOfCreditFieldId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        decimal? value = null, Guid? currencyId = null, decimal? currencyRate = null)
    {
        Value = value ?? Value;
        CurrencyId = currencyId ?? CurrencyId;
        CurrencyRate = currencyRate ?? CurrencyRate;
    }
}
