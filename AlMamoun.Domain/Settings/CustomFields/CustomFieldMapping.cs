namespace AlMamoun.Domain.Settings.CustomFields;

/// <summary>ربط مجموعة الحقول بجدول، مثل جدول المواد. للجدول مجموعة واحدة، وللمجموعة أكثر من جدول. الجدول: CFMapping000</summary>
public class CustomFieldMapping : AggregateRoot
{
    public Guid CustomFieldGroupId { get; private set; }  // CFGroup_Guid
    public string CustomFieldTable { get; private set; } = string.Empty;  // CFGroup_Table
    public string OriginalTable { get; private set; } = string.Empty;  // Orginal_Table
    public bool IsMapped { get; private set; }  // isMapped (int)

    private CustomFieldMapping() { }

    public CustomFieldMapping(CustomFieldGroup group, CustomFieldTarget target)
    {
        CustomFieldGroupId = group.Id;
        CustomFieldTable = group.TableName;
        OriginalTable = CustomFieldTables.NameOf(target);
        IsMapped = true;
    }
}
