namespace AlMamoun.Domain.Settings.CustomFields;

/// <summary>مجموعة حقول إضافية. لكل مجموعة جدول قيم خاص بها يُنشأ معها، وأعمدته حقولها. الجدول: CFGroup000</summary>
public class CustomFieldGroup : AggregateRoot
{
    public string Name { get; private set; } = string.Empty;
    public string LatinName { get; private set; } = string.Empty;
    /// <summary>جدول القيم. لا يتغير بعد الإنشاء.</summary>
    public string TableName { get; private set; } = string.Empty;

    private CustomFieldGroup() { }

    /// <param name="usedTables">جداول المجموعات الموجودة، لاختيار اسم جديد.</param>
    public CustomFieldGroup(string name, IEnumerable<string> usedTables)
    {
        Name = NotBlank(name, Name, 250);
        TableName = CustomFieldTables.ValueTablePrefix + (usedTables.Select(t => CustomFieldTables.IsValueTable(t)
            && int.TryParse(t.AsSpan(CustomFieldTables.ValueTablePrefix.Length), out var number) ? number : 0).Append(0).Max() + 1);
    }

    public override string ToString() => Name;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(string? name = null, string? latinName = null)
    {
        Name = NotBlank(name, Name, 250);
        LatinName = Limit(latinName, LatinName, 250);
    }
}
