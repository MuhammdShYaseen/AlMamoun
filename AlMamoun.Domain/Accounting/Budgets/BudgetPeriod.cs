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
        string? notes = null, DateTime? startDate = null, DateTime? endDate = null, Guid? parentId = null)
    {
        SetCard(code, name, latinName, number, security);
        Notes = Limit(notes, Notes, 250);
        StartDate = startDate ?? StartDate;
        EndDate = endDate ?? EndDate;
        ParentId = parentId ?? ParentId;
    }
}
