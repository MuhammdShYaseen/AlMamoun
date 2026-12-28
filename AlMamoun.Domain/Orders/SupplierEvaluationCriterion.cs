namespace AlMamoun.Domain.Orders;

/// <summary>معيار تقييم الموردين، مثل الالتزام بالموعد. الجدول: EVC000</summary>
public class SupplierEvaluationCriterion : AggregateRoot
{
    public int Number { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string LatinName { get; private set; } = string.Empty;
    /// <summary>وزنه بين المعايير.</summary>
    public int Importance { get; private set; }
    /// <summary>أقل درجة مقبولة.</summary>
    public int LowDegree { get; private set; }
    /// <summary>يظهر في التقييمات الجديدة.</summary>
    public int Selected { get; private set; }
    public int Security { get; private set; }

    private SupplierEvaluationCriterion() { }

    public SupplierEvaluationCriterion(string name, int number)
    {
        Name = NotBlank(name, Name, 250);
        Number = number;
        Importance = Selected = 1;
    }

    public override string ToString() => Name;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(string? name = null, string? latinName = null, int? importance = null, int? lowDegree = null, bool? isSelected = null)
    {
        Ensure(importance is not < 0, "Negative", Messages.ValueNegative, nameof(importance));
        Ensure(lowDegree is not < 0, "Negative", Messages.ValueNegative, nameof(lowDegree));
        Name = NotBlank(name, Name, 250);
        LatinName = Limit(latinName, LatinName, 250);
        Importance = importance ?? Importance;
        LowDegree = lowDegree ?? LowDegree;
        Selected = isSelected is { } selected ? (selected ? 1 : 0) : Selected;
    }
}
