namespace AlMamoun.Domain.Distribution.Visits;

/// <summary>قائمة أسباب وملاحظات الزيارات. الجدول: DistLookup000</summary>
public class VisitLookup : AggregateRoot
{
    public int Number { get; private set; }  // Number (float)
    public string Name { get; private set; } = string.Empty;
    public bool Used { get; private set; }
    public int Type { get; private set; }

    private VisitLookup() { }

    public VisitLookup(string name)
    {
        Name = NotBlank(name, Name, 250);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, string? name = null, bool? used = null, int? type = null)
    {
        Number = number ?? Number;
        Name = NotBlank(name, Name, 250);
        Used = used ?? Used;
        Type = type ?? Type;
    }
}
