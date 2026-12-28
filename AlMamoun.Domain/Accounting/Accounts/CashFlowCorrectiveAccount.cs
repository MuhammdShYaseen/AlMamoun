namespace AlMamoun.Domain.Accounting.Accounts;

/// <summary>حساب ينقل التصحيح مبلغه بين أنشطة قائمة التدفقات النقدية، مثل الاهتلاك. الجدول: CorrectiveAccount000</summary>
/// <remarks>لا يوجد عمود GUID في هذا الجدول: المعرّف Id غير مخزّن فيه.</remarks>
public class CashFlowCorrectiveAccount : AggregateRoot
{
    /// <summary>يشمل ما تحته من حسابات.</summary>
    public Guid AccountId { get; private set; }  // AccountGuid
    public CorrectiveEffect OperatingEffect { get; private set; }  // OperationalAffect
    public CorrectiveDestination Destination { get; private set; }

    private CashFlowCorrectiveAccount() { }

    public CashFlowCorrectiveAccount(Guid accountId, CorrectiveEffect operatingEffect, CorrectiveDestination destination)
    {
        AccountId = NotEmpty(accountId);
        Update(operatingEffect, destination);
    }

    public void Update(CorrectiveEffect operatingEffect, CorrectiveDestination destination)
    {
        OperatingEffect = operatingEffect;
        Destination = destination;
    }
}
