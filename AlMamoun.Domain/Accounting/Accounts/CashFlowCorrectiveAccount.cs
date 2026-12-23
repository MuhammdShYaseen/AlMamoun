namespace AlMamoun.Domain.Accounting.Accounts;

/// <summary>حساب تصحيحي في قائمة التدفقات النقدية. الجدول: CorrectiveAccount000</summary>
/// <remarks>لا يوجد عمود GUID في هذا الجدول: المعرّف Id غير مخزّن فيه.</remarks>
public class CashFlowCorrectiveAccount : AggregateRoot
{
    public Guid AccountId { get; private set; }  // AccountGuid
    public int OperationalAffect { get; private set; }
    public int Destination { get; private set; }

    private CashFlowCorrectiveAccount() { }

    public CashFlowCorrectiveAccount(Guid accountId)
    {
        AccountId = NotEmpty(accountId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(int? operationalAffect = null, int? destination = null)
    {
        OperationalAffect = operationalAffect ?? OperationalAffect;
        Destination = destination ?? Destination;
    }
}
