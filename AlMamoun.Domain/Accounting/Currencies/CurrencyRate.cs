namespace AlMamoun.Domain.Accounting.Currencies;

/// <summary>سعر عملة بتاريخ. الجدول: mh000</summary>
public class CurrencyRate : AggregateRoot
{
    public Guid CurrencyId { get; private set; }  // CurrencyGUID
    public decimal Rate { get; private set; }  // CurrencyVal
    public DateTime Date { get; private set; } = NoDate;

    private CurrencyRate() { }

    public CurrencyRate(Guid currencyId, DateTime date, decimal rate)
    {
        CurrencyId = NotEmpty(currencyId);
        Date = date;
        Rate = rate;
    }

    public void ChangeRate(decimal rate) => Rate = rate;
}
