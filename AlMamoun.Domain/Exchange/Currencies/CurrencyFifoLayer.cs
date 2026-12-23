namespace AlMamoun.Domain.Exchange.Currencies;

/// <summary>طبقة كلفة عملة. الجدول: TrnCurrencyFifo000</summary>
public class CurrencyFifoLayer : AggregateRoot
{
    public Guid CurrencyId { get; private set; }  // CurrencyGuid
    public decimal CurrencyRate { get; private set; }  // CurrencyVal
    public decimal Amount { get; private set; }
    public DateTime Date { get; private set; } = NoDate;

    private CurrencyFifoLayer() { }

    public CurrencyFifoLayer(Guid currencyId)
    {
        CurrencyId = NotEmpty(currencyId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        decimal? currencyRate = null, decimal? amount = null, DateTime? date = null)
    {
        CurrencyRate = currencyRate ?? CurrencyRate;
        Amount = amount ?? Amount;
        Date = date ?? Date;
    }
}
