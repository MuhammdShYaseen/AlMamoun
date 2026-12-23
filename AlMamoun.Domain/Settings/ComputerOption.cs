namespace AlMamoun.Domain.Settings;

/// <summary>خيار جهاز. الجدول: PcOP000</summary>
public class ComputerOption : AggregateRoot
{
    public string CompName { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string Value { get; private set; } = string.Empty;

    private ComputerOption() { }

    public ComputerOption(string name)
    {
        Name = NotBlank(name, Name, 250);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(string? compName = null, string? name = null, string? value = null)
    {
        CompName = Limit(compName, CompName, 250);
        Name = NotBlank(name, Name, 250);
        Value = Limit(value, Value, 250);
    }
}
