namespace AlMamoun.Domain.Settings.CustomFields;

/// <summary>حقل إضافي. الجدول: CFFlds000</summary>
public class CustomField : AggregateRoot
{
    public int Number { get; private set; }
    public int FieldType { get; private set; }  // FldType
    public Guid CustomFieldGroupId { get; private set; }  // GGuid
    public int Format { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string LatinName { get; private set; } = string.Empty;
    public int SortNumber { get; private set; }
    public int Mandatory { get; private set; }
    public string ColumnName { get; private set; } = string.Empty;
    public string TextDefaultValue { get; private set; } = string.Empty;
    public int IntDefaultValue { get; private set; }
    public decimal FloatDefaultValue { get; private set; }
    public int IsUnique { get; private set; }

    private CustomField() { }

    public CustomField(string name)
    {
        Name = NotBlank(name, Name, 250);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, int? fieldType = null, Guid? customFieldGroupId = null, int? format = null,
        string? name = null, string? latinName = null, int? sortNumber = null, int? mandatory = null,
        string? columnName = null, string? textDefaultValue = null, int? intDefaultValue = null,
        decimal? floatDefaultValue = null, int? isUnique = null)
    {
        Number = number ?? Number;
        FieldType = fieldType ?? FieldType;
        CustomFieldGroupId = customFieldGroupId ?? CustomFieldGroupId;
        Format = format ?? Format;
        Name = NotBlank(name, Name, 250);
        LatinName = Limit(latinName, LatinName, 250);
        SortNumber = sortNumber ?? SortNumber;
        Mandatory = mandatory ?? Mandatory;
        ColumnName = Limit(columnName, ColumnName, 250);
        TextDefaultValue = Limit(textDefaultValue, TextDefaultValue, 250);
        IntDefaultValue = intDefaultValue ?? IntDefaultValue;
        FloatDefaultValue = floatDefaultValue ?? FloatDefaultValue;
        IsUnique = isUnique ?? IsUnique;
    }
}
