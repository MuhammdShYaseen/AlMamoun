namespace AlMamoun.Domain.Exchange.Currencies;

/// <summary>مجموعة حسابات عملات. الجدول: TrnGroupCurrencyAccount000</summary>
public class CurrencyAccountGroup : CardEntity
{
    public Guid AccountId { get; private set; }  // AccountGUID

    private CurrencyAccountGroup() { }

    public CurrencyAccountGroup(string code, string name)
    {
        SetCard(code, name);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? code = null, string? name = null, string? latinName = null, int? number = null, int? security = null,
        Guid? accountId = null)
    {
        SetCard(code, name, latinName, number, security);
        AccountId = accountId ?? AccountId;
    }
}
