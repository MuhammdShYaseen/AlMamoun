namespace AlMamoun.Domain.Manufacturing.Planning;

/// <summary>كلفة خط الإنتاج لفترة. الجدول: Plcosts000</summary>
/// <remarks>لا يوجد عمود GUID في هذا الجدول: المعرّف Id غير مخزّن فيه.</remarks>
public class ProductionLineCost : AggregateRoot
{
    public Guid ProductionLine { get; private set; }
    public Guid Period { get; private set; }
    public decimal EstimatedCost { get; private set; }
    public decimal ActualCost { get; private set; }

    private ProductionLineCost() { }

    public ProductionLineCost(Guid productionLine, Guid period)
    {
        ProductionLine = NotEmpty(productionLine);
        Period = NotEmpty(period);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(decimal? estimatedCost = null, decimal? actualCost = null)
    {
        EstimatedCost = estimatedCost ?? EstimatedCost;
        ActualCost = actualCost ?? ActualCost;
    }
}
