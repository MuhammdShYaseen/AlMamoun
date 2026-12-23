namespace AlMamoun.Domain.Settings.CustomFields;

/// <summary>ربط مجموعة الحقول بجدول. الجدول: CFMapping000</summary>
public class CustomFieldMapping : AggregateRoot
{
    public Guid CustomFieldGroupId { get; private set; }  // CFGroup_Guid
    public string CustomFieldTable { get; private set; } = string.Empty;  // CFGroup_Table
    public string OriginalTable { get; private set; } = string.Empty;  // Orginal_Table
    public int IsMapped { get; private set; }  // isMapped

    private CustomFieldMapping() { }

    public CustomFieldMapping(Guid customFieldGroupId)
    {
        CustomFieldGroupId = NotEmpty(customFieldGroupId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? customFieldTable = null, string? originalTable = null, int? isMapped = null)
    {
        CustomFieldTable = Limit(customFieldTable, CustomFieldTable, 250);
        OriginalTable = Limit(originalTable, OriginalTable, 250);
        IsMapped = isMapped ?? IsMapped;
    }
}
