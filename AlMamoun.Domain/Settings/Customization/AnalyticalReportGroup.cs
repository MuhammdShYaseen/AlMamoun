namespace AlMamoun.Domain.Settings.Customization;

/// <summary>مجموعة تقارير تحليلية. الجدول: rg000</summary>
public class AnalyticalReportGroup : AggregateRoot
{
    public string Name { get; private set; } = string.Empty;
    public string LatinName { get; private set; } = string.Empty;
    public int Number { get; private set; }

    private AnalyticalReportGroup() { }

    public AnalyticalReportGroup(string name, int number)
    {
        Name = NotBlank(name, Name, 250);
        Number = number;
    }

    public override string ToString() => Name;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(string? name = null, string? latinName = null, int? number = null)
    {
        Name = NotBlank(name, Name, 250);
        LatinName = Limit(latinName, LatinName, 250);
        Number = number ?? Number;
    }
}
