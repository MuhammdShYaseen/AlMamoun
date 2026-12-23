namespace AlMamoun.Domain.Settings.CustomFields;

/// <summary>قيمة من قائمة الحقل. الجدول: CFMultiVal000</summary>
public class CustomFieldValue : AggregateRoot
{
    public Guid CfId { get; private set; }  // CFGuid
    public string Value { get; private set; } = string.Empty;

    private CustomFieldValue() { }

    public CustomFieldValue(Guid cfId)
    {
        CfId = NotEmpty(cfId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(string? value = null)
    {
        Value = Limit(value, Value, 250);
    }
}
