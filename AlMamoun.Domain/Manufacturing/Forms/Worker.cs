namespace AlMamoun.Domain.Manufacturing.Forms;

/// <summary>عامل إنتاج. الجدول: Workers000</summary>
public class Worker : AggregateRoot
{
    public int Number { get; private set; }
    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string LatinName { get; private set; } = string.Empty;
    public decimal CostPerHour { get; private set; }
    public int SecLevel { get; private set; }

    private Worker() { }

    public Worker(string name)
    {
        Name = NotBlank(name, Name, 250);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, string? code = null, string? name = null, string? latinName = null,
        decimal? costPerHour = null, int? secLevel = null)
    {
        Number = number ?? Number;
        Code = Limit(code, Code, 250);
        Name = NotBlank(name, Name, 250);
        LatinName = Limit(latinName, LatinName, 250);
        CostPerHour = costPerHour ?? CostPerHour;
        SecLevel = secLevel ?? SecLevel;
    }
}
