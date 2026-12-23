namespace AlMamoun.Domain.Distribution.Distributors;

/// <summary>نوع مستوى في هرم التوزيع. الجدول: DistHt000</summary>
public class DistributionHierarchyType : AggregateRoot
{
    public int Number { get; private set; }  // Number (float)
    public string Name { get; private set; } = string.Empty;

    private DistributionHierarchyType() { }

    public DistributionHierarchyType(string name)
    {
        Name = NotBlank(name, Name, 250);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(int? number = null, string? name = null)
    {
        Number = number ?? Number;
        Name = NotBlank(name, Name, 250);
    }
}
