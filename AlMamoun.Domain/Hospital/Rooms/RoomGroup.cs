namespace AlMamoun.Domain.Hospital.Rooms;

/// <summary>مجموعة غرف. الجدول: HosGroupSite000</summary>
public class RoomGroup : CardEntity
{
    public Guid ParentId { get; private set; }  // ParentGUID
    public string Description { get; private set; } = string.Empty;  // Desc

    private RoomGroup() { }

    public RoomGroup(string code, string name)
    {
        SetCard(code, name);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? code = null, string? name = null, string? latinName = null, int? number = null, int? security = null,
        Guid? parentId = null, string? description = null)
    {
        SetCard(code, name, latinName, number, security);
        ParentId = parentId ?? ParentId;
        Description = Limit(description, Description, 100);
    }
}
