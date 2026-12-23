namespace AlMamoun.Domain.Exchange.Setup;

/// <summary>وجهة حوالات. الجدول: TrnDestination000</summary>
public class TransferDestination : AggregateRoot
{
    public int Number { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string LatinName { get; private set; } = string.Empty;
    public string State { get; private set; } = string.Empty;
    public string City { get; private set; } = string.Empty;
    public string Notes { get; private set; } = string.Empty;

    private TransferDestination() { }

    public TransferDestination(string name)
    {
        Name = NotBlank(name, Name, 250);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, string? name = null, string? latinName = null, string? state = null, string? city = null,
        string? notes = null)
    {
        Number = number ?? Number;
        Name = NotBlank(name, Name, 250);
        LatinName = Limit(latinName, LatinName, 250);
        State = Limit(state, State, 250);
        City = Limit(city, City, 250);
        Notes = Limit(notes, Notes, 250);
    }
}
