namespace AlMamoun.Domain.Distribution.Distributors;

/// <summary>مصروف متاح للموزعين. الجدول: DistExpenses000</summary>
public class DistributorExpense : CardEntity
{
    public Guid AccountId { get; private set; }  // AccountGUID
    public Guid EntryTypeId { get; private set; }  // EntryTypeGuid

    private DistributorExpense() { }

    public DistributorExpense(string code, string name)
    {
        SetCard(code, name);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? code = null, string? name = null, string? latinName = null, int? number = null, int? security = null,
        Guid? accountId = null, Guid? entryTypeId = null)
    {
        SetCard(code, name, latinName, number, security);
        AccountId = accountId ?? AccountId;
        EntryTypeId = entryTypeId ?? EntryTypeId;
    }
}
