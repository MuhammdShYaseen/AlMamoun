using AlMamoun.Domain.Accounting.Accounts;

namespace AlMamoun.Domain.Accounting.Budgets;

/// <summary>موازنة حساب، وتشمل ما تحته من حسابات. الجدول: ab000</summary>
public class AccountBudget : AggregateRoot
{
    public int Number { get; private set; }
    public Guid AccountId { get; private set; }  // AccGuid
    public int Security { get; private set; }

    private AccountBudget() { }

    public AccountBudget(Account account, int number)
    {
        EnsureCanHaveBudget(account);
        AccountId = account.Id;
        Number = number;
        Security = 1;
    }

    private readonly List<AccountBudgetLine> _lines = [];

    public IReadOnlyList<AccountBudgetLine> Lines => _lines;

    /// <summary>الحركات على الحسابات العادية وحدها، والتجميعي والتوزيعي والختامي لا حركة عليها.</summary>
    public static bool CanHaveBudget(Account account) => account.AcceptsEntries;

    public static void EnsureCanHaveBudget(Account account) =>
        Ensure(CanHaveBudget(account), "MamE0045", Messages.AccountNotForEntries, account);

    public void ChangeSecurity(int security) => Security = security;

    /// <summary>قيمة المركز والفترة والفرع نفسها، أو null.</summary>
    public AccountBudgetLine? FindLine(Guid costCenterId, Guid periodId, Guid branchId) =>
        _lines.Find(l => l.CostCenterId == costCenterId && l.PeriodId == periodId && l.BranchId == branchId);

    public void AddLine(AccountBudgetLine line)
    {
        Ensure(FindLine(line.CostCenterId, line.PeriodId, line.BranchId) is null, "BudgetLine", Messages.BudgetLineRepeated);
        line.AttachTo(Id, _lines.Count == 0 ? 1 : _lines.Max(x => x.Number) + 1);
        _lines.Add(line);
    }

    /// <summary>القائمة المرسلة تحل محل السابقة، وما بقي منها يبقى بمعرّفه.</summary>
    public void SetLines(IReadOnlyList<AccountBudgetLine> lines)
    {
        Ensure(lines.DistinctBy(l => (l.CostCenterId, l.PeriodId, l.BranchId)).Count() == lines.Count, "BudgetLine", Messages.BudgetLineRepeated);
        _lines.RemoveAll(l => lines.All(n => (n.CostCenterId, n.PeriodId, n.BranchId) != (l.CostCenterId, l.PeriodId, l.BranchId)));
        foreach (var line in lines)
        {
            if (FindLine(line.CostCenterId, line.PeriodId, line.BranchId) is { } current)
                current.SetAmounts(line.Debit, line.Credit);
            else
                AddLine(line);
        }
    }
}
