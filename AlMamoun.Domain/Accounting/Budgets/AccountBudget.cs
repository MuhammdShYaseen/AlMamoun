namespace AlMamoun.Domain.Accounting.Budgets;

/// <summary>موازنة حساب. الجدول: ab000</summary>
public class AccountBudget : AggregateRoot
{
    public int Number { get; private set; }
    public Guid AccountId { get; private set; }  // AccGuid
    public int Security { get; private set; }

    private AccountBudget() { }

    public AccountBudget(Guid accountId)
    {
        AccountId = NotEmpty(accountId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(int? number = null, int? security = null)
    {
        Number = number ?? Number;
        Security = security ?? Security;
    }

    private readonly List<AccountBudgetLine> _lines = [];

    public IReadOnlyList<AccountBudgetLine> Lines => _lines;

    public void AddLine(AccountBudgetLine line)
    {
        line.AttachTo(Id, _lines.Count == 0 ? 1 : _lines.Max(x => x.Number) + 1);
        _lines.Add(line);
    }

    public void RemoveLine(Guid id) => _lines.RemoveAll(x => x.Id == id);
}
