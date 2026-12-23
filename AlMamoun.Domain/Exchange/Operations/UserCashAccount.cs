namespace AlMamoun.Domain.Exchange.Operations;

/// <summary>حساب صندوق مستخدم. الجدول: TRNUSERCASH000</summary>
public class UserCashAccount : AggregateRoot
{
    public int Number { get; private set; }  // Number (float)
    public Guid UserId { get; private set; }  // UserGUID
    public Guid AccountId { get; private set; }  // AccountGUID
    public int DefaultAccount { get; private set; }  // DefAcc

    private UserCashAccount() { }

    public UserCashAccount(Guid userId, Guid accountId)
    {
        UserId = NotEmpty(userId);
        AccountId = NotEmpty(accountId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(int? number = null, int? defaultAccount = null)
    {
        Number = number ?? Number;
        DefaultAccount = defaultAccount ?? DefaultAccount;
    }
}
