namespace AlMamoun.Domain.Accounting.CostCenters;

/// <summary>فرع ضمن مركز كلفة تجميعي. الجدول: CostItem000</summary>
public class CostCenterItem : AggregateRoot
{
    public int Number { get; private set; }
    public Guid ParentId { get; private set; }  // ParentGUID
    public Guid ItemCostCenterId { get; private set; }  // SonGUID
    public decimal Rate { get; private set; }

    private CostCenterItem() { }

    public CostCenterItem(Guid parentId)
    {
        ParentId = NotEmpty(parentId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(int? number = null, Guid? itemCostCenterId = null, decimal? rate = null)
    {
        Number = number ?? Number;
        ItemCostCenterId = itemCostCenterId ?? ItemCostCenterId;
        Rate = rate ?? Rate;
    }
}
