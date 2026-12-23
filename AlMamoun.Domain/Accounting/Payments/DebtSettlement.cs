namespace AlMamoun.Domain.Accounting.Payments;

/// <summary>ربط دفعة بدين. الجدول: bp000</summary>
public class DebtSettlement : AggregateRoot
{
    public Guid DebtLineId { get; private set; }  // DebtGUID
    public Guid PaymentLineId { get; private set; }  // PayGUID
    public int PayType { get; private set; }
    public decimal Value { get; private set; }  // Val
    public Guid CurrencyId { get; private set; }  // CurrencyGUID
    public decimal CurrencyRate { get; private set; }  // CurrencyVal
    public int PaymentCategory { get; private set; }  // RecType
    public int DebitType { get; private set; }
    public Guid ParentDebitId { get; private set; }  // ParentDebitGUID
    public Guid ParentPayId { get; private set; }  // ParentPayGUID
    public decimal PayValue { get; private set; }  // PayVal
    public decimal PayCurrencyRate { get; private set; }  // PayCurVal

    private DebtSettlement() { }

    public DebtSettlement(Guid debtLineId, Guid paymentLineId)
    {
        DebtLineId = NotEmpty(debtLineId);
        PaymentLineId = NotEmpty(paymentLineId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? payType = null, decimal? value = null, Guid? currencyId = null, decimal? currencyRate = null,
        int? paymentCategory = null, int? debitType = null, Guid? parentDebitId = null, Guid? parentPayId = null,
        decimal? payValue = null, decimal? payCurrencyRate = null)
    {
        PayType = payType ?? PayType;
        Value = value ?? Value;
        CurrencyId = currencyId ?? CurrencyId;
        CurrencyRate = currencyRate ?? CurrencyRate;
        PaymentCategory = paymentCategory ?? PaymentCategory;
        DebitType = debitType ?? DebitType;
        ParentDebitId = parentDebitId ?? ParentDebitId;
        ParentPayId = parentPayId ?? ParentPayId;
        PayValue = payValue ?? PayValue;
        PayCurrencyRate = payCurrencyRate ?? PayCurrencyRate;
    }
}
