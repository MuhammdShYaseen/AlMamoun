namespace AlMamoun.Domain.Accounting.Accounts;

/// <summary>حساب مفضل لمستخدم. الجدول: FavAcc000</summary>
public class FavoriteAccount : AggregateRoot
{
    public Guid AccountId { get; private set; }  // AccGUID
    public Guid CostCenterId { get; private set; }  // CostGUID
    public Guid UserId { get; private set; }  // UserGuid
    public int Number { get; private set; }  // Num

    private FavoriteAccount() { }

    public FavoriteAccount(Guid accountId, Guid userId)
    {
        AccountId = NotEmpty(accountId);
        UserId = NotEmpty(userId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(Guid? costCenterId = null, int? number = null)
    {
        CostCenterId = costCenterId ?? CostCenterId;
        Number = number ?? Number;
    }
}
