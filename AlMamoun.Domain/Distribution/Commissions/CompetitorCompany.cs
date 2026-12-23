namespace AlMamoun.Domain.Distribution.Commissions;

/// <summary>شركة منافسة. الجدول: DistCompanies000</summary>
public class CompetitorCompany : AggregateRoot
{
    public int Number { get; private set; }
    public string Name { get; private set; } = string.Empty;

    private CompetitorCompany() { }

    public CompetitorCompany(string name)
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
