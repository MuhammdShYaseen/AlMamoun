namespace AlMamoun.Domain.Exchange.Currencies;

/// <summary>ثابت تحويل عملة. الجدول: TrnCurrencyConstValue000</summary>
public class CurrencyConstant : AggregateRoot
{
    public Guid CurrencyId { get; private set; }  // CurrencyGuid
    public decimal ConstantValue { get; private set; }  // CurrencyConst
    public bool IsMultConst { get; private set; }  // bIsMultConst
    public DateTime Date { get; private set; } = NoDate;

    private CurrencyConstant() { }

    public CurrencyConstant(Guid currencyId)
    {
        CurrencyId = NotEmpty(currencyId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        decimal? constantValue = null, bool? isMultConst = null, DateTime? date = null)
    {
        ConstantValue = constantValue ?? ConstantValue;
        IsMultConst = isMultConst ?? IsMultConst;
        Date = date ?? Date;
    }
}
