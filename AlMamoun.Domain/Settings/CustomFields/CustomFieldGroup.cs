namespace AlMamoun.Domain.Settings.CustomFields;

/// <summary>مجموعة حقول إضافية. الجدول: CFGroup000</summary>
public class CustomFieldGroup : AggregateRoot
{
    public string Name { get; private set; } = string.Empty;
    public string LatinName { get; private set; } = string.Empty;
    public string TableName { get; private set; } = string.Empty;

    private CustomFieldGroup() { }

    public CustomFieldGroup(string name)
    {
        Name = NotBlank(name, Name, 250);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(string? name = null, string? latinName = null, string? tableName = null)
    {
        Name = NotBlank(name, Name, 250);
        LatinName = Limit(latinName, LatinName, 250);
        TableName = Limit(tableName, TableName, 250);
    }
}
