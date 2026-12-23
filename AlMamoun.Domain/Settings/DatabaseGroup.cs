namespace AlMamoun.Domain.Settings;

/// <summary>مجموعة ملفات مدمجة. الجدول: dbc</summary>
public class DatabaseGroup : AggregateRoot
{
    public string Name { get; private set; } = string.Empty;
    public string LatinName { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public string LatinDescription { get; private set; } = string.Empty;

    private DatabaseGroup() { }

    public DatabaseGroup(string name)
    {
        Name = NotBlank(name, Name, 128);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? name = null, string? latinName = null, string? description = null, string? latinDescription = null)
    {
        Name = NotBlank(name, Name, 128);
        LatinName = Limit(latinName, LatinName, 128);
        Description = Limit(description, Description, 2000);
        LatinDescription = Limit(latinDescription, LatinDescription, 2000);
    }
}
