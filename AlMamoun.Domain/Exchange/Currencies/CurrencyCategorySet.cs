namespace AlMamoun.Domain.Exchange.Currencies;

/// <summary>فئات عملة. الجدول: TrnCurrencyCatigories000</summary>
public class CurrencyCategorySet : AggregateRoot
{
    public Guid CurrencyId { get; private set; }  // currGuid
    public int IsChecked { get; private set; }
    public int Number { get; private set; }

    private CurrencyCategorySet() { }

    public CurrencyCategorySet(Guid currencyId)
    {
        CurrencyId = NotEmpty(currencyId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(int? isChecked = null, int? number = null)
    {
        IsChecked = isChecked ?? IsChecked;
        Number = number ?? Number;
    }
}
