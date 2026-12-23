namespace AlMamoun.Domain.Exchange.Currencies;

/// <summary>رصيد عملة وتكلفتها. الجدول: TrnCurrencyBalance000</summary>
public class CurrencyBalance : AggregateRoot
{
    public Guid Currency { get; private set; }
    public decimal Balance { get; private set; }
    public decimal BalanceInCurrency { get; private set; }  // CurBalance
    public decimal CurrencyRate { get; private set; }  // CurrencyVal
    public Guid ExchangeType { get; private set; }
    public DateTime Date { get; private set; } = NoDate;
    public int Number { get; private set; }

    private CurrencyBalance() { }

    public CurrencyBalance(Guid currency)
    {
        Currency = NotEmpty(currency);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        decimal? balance = null, decimal? balanceInCurrency = null, decimal? currencyRate = null,
        Guid? exchangeType = null, DateTime? date = null, int? number = null)
    {
        Balance = balance ?? Balance;
        BalanceInCurrency = balanceInCurrency ?? BalanceInCurrency;
        CurrencyRate = currencyRate ?? CurrencyRate;
        ExchangeType = exchangeType ?? ExchangeType;
        Date = date ?? Date;
        Number = number ?? Number;
    }
}
