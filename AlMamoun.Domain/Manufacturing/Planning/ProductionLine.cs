namespace AlMamoun.Domain.Manufacturing.Planning;

/// <summary>خط إنتاج. الجدول: ProductionLine000</summary>
public class ProductionLine : CardEntity
{
    public decimal ActualCost { get; private set; }
    public Guid ExpensesAccount { get; private set; }
    public decimal EstimatedCost { get; private set; }
    public decimal CalculationMethod { get; private set; }
    public Guid IndustrialAccount { get; private set; }
    public Guid DeviationAccount { get; private set; }
    public decimal ProductionCapacity { get; private set; }

    protected override int CodeLength => 250;

    private ProductionLine() { }

    public ProductionLine(string code, string name)
    {
        SetCard(code, name);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? code = null, string? name = null, string? latinName = null, int? number = null, int? security = null,
        decimal? actualCost = null, Guid? expensesAccount = null, decimal? estimatedCost = null,
        decimal? calculationMethod = null, Guid? industrialAccount = null, Guid? deviationAccount = null,
        decimal? productionCapacity = null)
    {
        SetCard(code, name, latinName, number, security);
        ActualCost = actualCost ?? ActualCost;
        ExpensesAccount = expensesAccount ?? ExpensesAccount;
        EstimatedCost = estimatedCost ?? EstimatedCost;
        CalculationMethod = calculationMethod ?? CalculationMethod;
        IndustrialAccount = industrialAccount ?? IndustrialAccount;
        DeviationAccount = deviationAccount ?? DeviationAccount;
        ProductionCapacity = productionCapacity ?? ProductionCapacity;
    }
}
