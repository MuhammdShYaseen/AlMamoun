namespace AlMamoun.Domain.Accounting.Budgets;

/// <summary>ترتيب مراكز الكلفة في الموازنة. الجدول: CostBugetOrderCard000</summary>
public class CostCenterBudgetOrder : AggregateRoot
{
    public Guid CostCenterId { get; private set; }  // Cost
    public int Number { get; private set; }

    private CostCenterBudgetOrder() { }

    public CostCenterBudgetOrder(Guid costCenterId, int number)
    {
        CostCenterId = NotEmpty(costCenterId);
        Number = number;
    }
}
