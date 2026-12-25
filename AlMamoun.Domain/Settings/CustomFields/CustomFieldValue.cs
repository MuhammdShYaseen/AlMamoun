namespace AlMamoun.Domain.Settings.CustomFields;

/// <summary>قيمة من القائمة التي يُختار منها حقل من نوع List. الجدول: CFMultiVal000</summary>
public class CustomFieldValue : AggregateRoot
{
    public Guid CustomFieldId { get; private set; }  // CFGuid
    public string Value { get; private set; } = string.Empty;

    private CustomFieldValue() { }

    public CustomFieldValue(Guid customFieldId, string value)
    {
        CustomFieldId = NotEmpty(customFieldId);
        Value = NotBlank(value, Value, 250);
    }
}
