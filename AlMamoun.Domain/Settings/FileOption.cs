namespace AlMamoun.Domain.Settings;

/// <summary>خيار ملف. الجدول: FileOP000</summary>
public class FileOption : AggregateRoot
{
    public string Name { get; private set; } = string.Empty;
    public string Value { get; private set; } = string.Empty;

    private FileOption() { }

    public FileOption(string name)
    {
        Name = NotBlank(name, Name, 250);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(string? name = null, string? value = null)
    {
        Name = NotBlank(name, Name, 250);
        Value = Limit(value, Value, 250);
    }
}
