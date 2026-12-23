namespace AlMamoun.Domain.Exchange.Currencies;

/// <summary>حساب عملة ضمن مجموعة. الجدول: TrnCurrencyAccount000</summary>
public class CurrencyAccount : AggregateRoot
{
    public Guid ParentId { get; private set; }  // ParentGUID
    public int Number { get; private set; }
    public Guid CurrencyId { get; private set; }  // CurrencyGUID
    public Guid AccountId { get; private set; }  // AccountGUID

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        Guid? parentId = null, int? number = null, Guid? currencyId = null, Guid? accountId = null)
    {
        ParentId = parentId ?? ParentId;
        Number = number ?? Number;
        CurrencyId = currencyId ?? CurrencyId;
        AccountId = accountId ?? AccountId;
    }
}
