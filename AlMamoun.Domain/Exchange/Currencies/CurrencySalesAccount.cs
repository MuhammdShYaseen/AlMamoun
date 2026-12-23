namespace AlMamoun.Domain.Exchange.Currencies;

/// <summary>حساب مبيعات عملة. الجدول: TrnCurrencySellsAcc000</summary>
public class CurrencySalesAccount : AggregateRoot
{
    public Guid CurrencyId { get; private set; }  // CurrencyGUID
    public Guid SalesAccountId { get; private set; }  // SellsAccGUID
    public Guid SalesCostAccountId { get; private set; }  // SellsCostAccGUID

    private CurrencySalesAccount() { }

    public CurrencySalesAccount(Guid currencyId)
    {
        CurrencyId = NotEmpty(currencyId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(Guid? salesAccountId = null, Guid? salesCostAccountId = null)
    {
        SalesAccountId = salesAccountId ?? SalesAccountId;
        SalesCostAccountId = salesCostAccountId ?? SalesCostAccountId;
    }
}
