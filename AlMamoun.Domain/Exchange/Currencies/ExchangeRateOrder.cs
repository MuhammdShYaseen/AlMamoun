namespace AlMamoun.Domain.Exchange.Currencies;

/// <summary>ترتيب عملة في النشرة. الجدول: TrnMhCurrencySort000</summary>
public class ExchangeRateOrder : AggregateRoot
{
    public Guid CurrencyId { get; private set; }  // CurrencyGuid
    public int SortNumber { get; private set; }  // SortNum
    public bool MulConst { get; private set; }  // bMulConst

    private ExchangeRateOrder() { }

    public ExchangeRateOrder(Guid currencyId)
    {
        CurrencyId = NotEmpty(currencyId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(int? sortNumber = null, bool? mulConst = null)
    {
        SortNumber = sortNumber ?? SortNumber;
        MulConst = mulConst ?? MulConst;
    }
}
