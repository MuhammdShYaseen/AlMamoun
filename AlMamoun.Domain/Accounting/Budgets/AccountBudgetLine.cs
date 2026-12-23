namespace AlMamoun.Domain.Accounting.Budgets;

/// <summary>قيمة الموازنة لفترة ومركز كلفة. الجدول: abd000</summary>
public class AccountBudgetLine : Entity
{
    public int Number { get; private set; }
    public Guid CostCenterId { get; private set; }  // CostGuid
    public Guid PeriodId { get; private set; }  // PeriodGuid
    public decimal Debit { get; private set; }
    public decimal Credit { get; private set; }
    public int Security { get; private set; }
    public Guid ParentId { get; private set; }  // ParentGUID
    public Guid Branch { get; private set; }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        Guid? costCenterId = null, Guid? periodId = null, decimal? debit = null, decimal? credit = null,
        int? security = null, Guid? branch = null)
    {
        CostCenterId = costCenterId ?? CostCenterId;
        PeriodId = periodId ?? PeriodId;
        Debit = debit ?? Debit;
        Credit = credit ?? Credit;
        Security = security ?? Security;
        Branch = branch ?? Branch;
    }

    internal void AttachTo(Guid parentId, int number)
    {
        ParentId = parentId;
        Number = number;
    }
}
