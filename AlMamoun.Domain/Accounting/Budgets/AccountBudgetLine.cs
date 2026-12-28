namespace AlMamoun.Domain.Accounting.Budgets;

/// <summary>قيمة الموازنة لفترة ومركز كلفة. الجدول: abd000</summary>
public class AccountBudgetLine : Entity
{
    public int Number { get; private set; }
    /// <summary>يشمل ما تحته من مراكز. والفارغ يعني الحركات التي لا مركز لها.</summary>
    public Guid CostCenterId { get; private set; }  // CostGuid
    /// <summary>الفارغ يعني كل المدة.</summary>
    public Guid PeriodId { get; private set; }  // PeriodGuid
    public decimal Debit { get; private set; }
    public decimal Credit { get; private set; }
    public int Security { get; private set; }
    public Guid ParentId { get; private set; }  // ParentGUID
    /// <summary>الفارغ يعني كل الفروع.</summary>
    public Guid BranchId { get; private set; }  // Branch

    private AccountBudgetLine() { }

    public AccountBudgetLine(Guid costCenterId, Guid periodId, Guid branchId, decimal debit, decimal credit)
    {
        CostCenterId = costCenterId;
        PeriodId = periodId;
        BranchId = branchId;
        Security = 1;
        SetAmounts(debit, credit);
    }

    public static bool AreValid(decimal debit, decimal credit) => debit >= 0 && credit >= 0 && debit != credit;

    public void SetAmounts(decimal debit, decimal credit)
    {
        Ensure(AreValid(debit, credit), "BudgetAmount", Messages.BudgetAmountInvalid);
        Debit = debit;
        Credit = credit;
    }

    /// <summary>صافي الموازنة: موجب للمدين (المصاريف مثلاً)، وسالب للدائن.</summary>
    public decimal Amount => Debit - Credit;

    /// <summary>كم تجاوز الرصيد الموازنة في جهتها، أو صفر إذا لم يتجاوزها. المصدر: trg_ce000_post.</summary>
    /// <param name="balance">صافي الحركات: موجب للمدين وسالب للدائن.</param>
    public decimal OverBy(decimal balance)
    {
        var over = Amount > 0 ? balance - Amount : Amount - balance;
        return over > Tolerance.Price ? over : 0;
    }

    /// <summary>هل تزيد هذه الحركة ما صُرف من الموازنة؟ الحركة المعاكسة لا تستدعي تنبيهاً.</summary>
    public bool IsConsumedBy(decimal change) => Math.Sign(change) == Math.Sign(Amount);

    internal void AttachTo(Guid parentId, int number)
    {
        ParentId = parentId;
        Number = number;
    }
}
