namespace AlMamoun.Domain.Accounting.Budgets;

/// <summary>فترة زمنية في شجرة الفترات. الجدول: bdp000</summary>
public class BudgetPeriod : CardEntity
{
    public string Notes { get; private set; } = string.Empty;
    public DateTime StartDate { get; private set; } = NoDate;
    public DateTime EndDate { get; private set; } = NoDate;
    public Guid ParentId { get; private set; }  // ParentGuid

    private BudgetPeriod() { }

    public BudgetPeriod(string code, string name)
    {
        SetCard(code, name);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? code = null, string? name = null, string? latinName = null, int? number = null, int? security = null,
        string? notes = null, DateTime? startDate = null, DateTime? endDate = null)
    {
        SetCard(code, name, latinName, number, security);
        Notes = Limit(notes, Notes, 250);
        StartDate = startDate?.Date ?? StartDate;
        EndDate = endDate?.Date ?? EndDate;
        Ensure(StartDate <= EndDate, "Period", Messages.PeriodEndBeforeStart);
    }

    public bool Contains(DateTime date) => date.Date >= StartDate.Date && date.Date <= EndDate.Date;

    /// <summary>الفترة الفرعية لا تخرج عن مدة الفترة التي فوقها، حتى يكون مجموع الفروع جزءاً منها.</summary>
    public void EnsureContains(BudgetPeriod child) =>
        Ensure(Contains(child.StartDate) && Contains(child.EndDate), "PeriodOutside", Messages.PeriodOutsideParent, child, this);

    public void MoveTo(Guid newParentId, Func<Guid, Guid?> parentOf)
    {
        Hierarchy.EnsureValidParent(Id, newParentId, parentOf, "PeriodParent", "PeriodCycle");
        ParentId = newParentId;
    }

    public void EnsureCanDelete(bool hasChildren, bool isUsed)
    {
        Ensure(!hasChildren, "PeriodChildren", Messages.PeriodHasChildren, this);
        Ensure(!isUsed, "InUse", Messages.CardInUse, this);
    }
}
