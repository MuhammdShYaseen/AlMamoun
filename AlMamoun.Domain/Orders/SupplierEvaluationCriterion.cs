namespace AlMamoun.Domain.Orders;

/// <summary>معيار تقييم الموردين. الجدول: EVC000</summary>
public class SupplierEvaluationCriterion : AggregateRoot
{
    public int Number { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string LatinName { get; private set; } = string.Empty;
    public int Importance { get; private set; }
    public int LowDegree { get; private set; }
    public int Selected { get; private set; }
    public int Security { get; private set; }

    private SupplierEvaluationCriterion() { }

    public SupplierEvaluationCriterion(string name)
    {
        Name = NotBlank(name, Name, 250);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, string? name = null, string? latinName = null, int? importance = null,
        int? lowDegree = null, int? selected = null, int? security = null)
    {
        Number = number ?? Number;
        Name = NotBlank(name, Name, 250);
        LatinName = Limit(latinName, LatinName, 250);
        Importance = importance ?? Importance;
        LowDegree = lowDegree ?? LowDegree;
        Selected = selected ?? Selected;
        Security = security ?? Security;
    }
}
