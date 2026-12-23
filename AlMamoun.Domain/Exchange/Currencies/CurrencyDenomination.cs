namespace AlMamoun.Domain.Exchange.Currencies;

/// <summary>فئة نقدية لعملة. الجدول: TrnCurrencyClass000</summary>
public class CurrencyDenomination : AggregateRoot
{
    public Guid CurrencyId { get; private set; }  // CurrencyGUID
    public string ClassName { get; private set; } = string.Empty;
    public decimal ClassValue { get; private set; }  // ClassVal
    public int Number { get; private set; }

    private CurrencyDenomination() { }

    public CurrencyDenomination(Guid currencyId)
    {
        CurrencyId = NotEmpty(currencyId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(string? className = null, decimal? classValue = null, int? number = null)
    {
        ClassName = Limit(className, ClassName, 250);
        ClassValue = classValue ?? ClassValue;
        Number = number ?? Number;
    }
}
