namespace AlMamoun.Domain.Exchange.Currencies;

/// <summary>فئة عملة. الجدول: TrnCurrencyCatigoriesDetails000</summary>
public class CurrencyCategory : AggregateRoot
{
    public int Number { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public decimal Value { get; private set; }

    private CurrencyCategory() { }

    public CurrencyCategory(string name)
    {
        Name = NotBlank(name, Name, 250);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(int? number = null, string? name = null, decimal? value = null)
    {
        Number = number ?? Number;
        Name = NotBlank(name, Name, 250);
        Value = value ?? Value;
    }
}
