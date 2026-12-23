namespace AlMamoun.Domain.Exchange.Currencies;

/// <summary>إعداد تدوير عملة. الجدول: TrnRoundSetting000</summary>
public class CurrencyRounding : AggregateRoot
{
    public Guid Currency { get; private set; }
    public int RoundType { get; private set; }
    public int RoundLevel { get; private set; }

    private CurrencyRounding() { }

    public CurrencyRounding(Guid currency)
    {
        Currency = NotEmpty(currency);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(int? roundType = null, int? roundLevel = null)
    {
        RoundType = roundType ?? RoundType;
        RoundLevel = roundLevel ?? RoundLevel;
    }
}
