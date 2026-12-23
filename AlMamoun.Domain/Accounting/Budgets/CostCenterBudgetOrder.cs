namespace AlMamoun.Domain.Accounting.Budgets;

/// <summary>ترتيب مراكز الكلفة في الموازنة. الجدول: CostBugetOrderCard000</summary>
public class CostCenterBudgetOrder : AggregateRoot
{
    public Guid Cost { get; private set; }
    public int Number { get; private set; }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(Guid? cost = null, int? number = null)
    {
        Cost = cost ?? Cost;
        Number = number ?? Number;
    }
}
