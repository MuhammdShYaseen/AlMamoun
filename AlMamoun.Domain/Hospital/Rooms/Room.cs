namespace AlMamoun.Domain.Hospital.Rooms;

/// <summary>غرفة أو سرير. الجدول: hosSite000</summary>
public class Room : CardEntity
{
    public Guid ParentId { get; private set; }  // ParentGUID
    public Guid TypeId { get; private set; }  // TypeGUID
    public int State { get; private set; }
    public Guid Status { get; private set; }
    public string Description { get; private set; } = string.Empty;  // Desc

    private Room() { }

    public Room(string code, string name)
    {
        SetCard(code, name);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? code = null, string? name = null, string? latinName = null, int? number = null, int? security = null,
        Guid? parentId = null, Guid? typeId = null, int? state = null, Guid? status = null, string? description = null)
    {
        SetCard(code, name, latinName, number, security);
        ParentId = parentId ?? ParentId;
        TypeId = typeId ?? TypeId;
        State = state ?? State;
        Status = status ?? Status;
        Description = Limit(description, Description, 100);
    }

    public void EnsureCanDelete(bool isUsed) =>
        Ensure(!isUsed, "MamE0520", Messages.RoomInUse);
}
