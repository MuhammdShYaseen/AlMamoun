namespace AlMamoun.Domain.Settings.Conditions;

/// <summary>بند في الشرط. الجدول: CondItems000</summary>
public class SavedConditionItem : Entity
{
    public Guid ParentId { get; private set; }  // ParentGUID
    public string SearchStr { get; private set; } = string.Empty;
    public int FieldNumber { get; private set; }  // FieldNum
    public int ConditionType { get; private set; }  // CondType
    public int Link { get; private set; }
    public int Number { get; private set; }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? searchStr = null, int? fieldNumber = null, int? conditionType = null, int? link = null)
    {
        SearchStr = Limit(searchStr, SearchStr, 250);
        FieldNumber = fieldNumber ?? FieldNumber;
        ConditionType = conditionType ?? ConditionType;
        Link = link ?? Link;
    }

    internal void AttachTo(Guid parentId, int number)
    {
        ParentId = parentId;
        Number = number;
    }
}
