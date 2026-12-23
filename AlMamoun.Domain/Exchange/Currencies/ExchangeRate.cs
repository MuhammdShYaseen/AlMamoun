namespace AlMamoun.Domain.Exchange.Currencies;

/// <summary>سعر شراء وبيع عملة. الجدول: TrnMh000</summary>
public class ExchangeRate : AggregateRoot
{
    public Guid CurrencyId { get; private set; }  // CurrencyGUID
    public decimal InCurrencyRate { get; private set; }  // InCurrencyVal
    public decimal OutCurrencyRate { get; private set; }  // OutCurrencyVal
    public DateTime Date { get; private set; } = NoDate;
    public decimal BuyTransferValue { get; private set; }  // BuyTransferVal
    public decimal SellTransferValue { get; private set; }  // SellTransferVal

    private ExchangeRate() { }

    public ExchangeRate(Guid currencyId)
    {
        CurrencyId = NotEmpty(currencyId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        decimal? inCurrencyRate = null, decimal? outCurrencyRate = null, DateTime? date = null,
        decimal? buyTransferValue = null, decimal? sellTransferValue = null)
    {
        InCurrencyRate = inCurrencyRate ?? InCurrencyRate;
        OutCurrencyRate = outCurrencyRate ?? OutCurrencyRate;
        Date = date ?? Date;
        BuyTransferValue = buyTransferValue ?? BuyTransferValue;
        SellTransferValue = sellTransferValue ?? SellTransferValue;
    }
}
