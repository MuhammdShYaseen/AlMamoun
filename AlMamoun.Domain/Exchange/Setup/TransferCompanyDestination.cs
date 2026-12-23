namespace AlMamoun.Domain.Exchange.Setup;

/// <summary>وجهة لشركة حوالات. الجدول: TrnCompanyDestination000</summary>
public class TransferCompanyDestination : AggregateRoot
{
    public int Number { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Code { get; private set; } = string.Empty;

    private TransferCompanyDestination() { }

    public TransferCompanyDestination(string name)
    {
        Name = NotBlank(name, Name, 250);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(int? number = null, string? name = null, string? code = null)
    {
        Number = number ?? Number;
        Name = NotBlank(name, Name, 250);
        Code = Limit(code, Code, 250);
    }
}
