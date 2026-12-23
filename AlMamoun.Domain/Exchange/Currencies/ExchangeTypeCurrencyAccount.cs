namespace AlMamoun.Domain.Exchange.Currencies;

/// <summary>حساب عملة لنمط صرافة. الجدول: TrnCurrencyAcc000</summary>
public class ExchangeTypeCurrencyAccount : AggregateRoot
{
    public int Number { get; private set; }
    public Guid TypeId { get; private set; }  // TypeGUID
    public Guid CurrencyId { get; private set; }  // CurrencyGUID
    public Guid AccountId { get; private set; }  // AccountGUID
    public Guid SalesAccount { get; private set; }  // SellsAcc
    public Guid SalesCostAccount { get; private set; }  // SellsCostAcc

    private ExchangeTypeCurrencyAccount() { }

    public ExchangeTypeCurrencyAccount(Guid typeId, Guid currencyId)
    {
        TypeId = NotEmpty(typeId);
        CurrencyId = NotEmpty(currencyId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, Guid? accountId = null, Guid? salesAccount = null, Guid? salesCostAccount = null)
    {
        Number = number ?? Number;
        AccountId = accountId ?? AccountId;
        SalesAccount = salesAccount ?? SalesAccount;
        SalesCostAccount = salesCostAccount ?? SalesCostAccount;
    }
}
