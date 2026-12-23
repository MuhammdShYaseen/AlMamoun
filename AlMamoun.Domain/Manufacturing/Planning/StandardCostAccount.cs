namespace AlMamoun.Domain.Manufacturing.Planning;

/// <summary>ربط الحساب الفعلي بالمعياري. الجدول: man_ActualStdAcc000</summary>
/// <remarks>لا يوجد عمود GUID في هذا الجدول: المعرّف Id غير مخزّن فيه.</remarks>
public class StandardCostAccount : AggregateRoot
{
    public Guid ActualAccountId { get; private set; }  // ActualAccountGuid
    public Guid StandardAccountId { get; private set; }  // StandardAccountGuid
    public string AccountName { get; private set; } = string.Empty;

    private StandardCostAccount() { }

    public StandardCostAccount(Guid actualAccountId, Guid standardAccountId)
    {
        ActualAccountId = NotEmpty(actualAccountId);
        StandardAccountId = NotEmpty(standardAccountId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(string? accountName = null)
    {
        AccountName = Limit(accountName, AccountName);
    }
}
