namespace AlMamoun.Domain.Exchange.Currencies;

/// <summary>مجال سعر مسموح. الجدول: TrnCurrencyValRange000</summary>
/// <remarks>لا يوجد عمود GUID في هذا الجدول: المعرّف Id غير مخزّن فيه.</remarks>
public class CurrencyRateRange : AggregateRoot
{
    public Guid CurrencyId { get; private set; }  // CurrencyGUID
    public decimal MaxCashValue { get; private set; }  // MaxCashVal
    public decimal MinPayValue { get; private set; }  // MinPayVal

    private CurrencyRateRange() { }

    public CurrencyRateRange(Guid currencyId)
    {
        CurrencyId = NotEmpty(currencyId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(decimal? maxCashValue = null, decimal? minPayValue = null)
    {
        MaxCashValue = maxCashValue ?? MaxCashValue;
        MinPayValue = minPayValue ?? MinPayValue;
    }
}
