namespace AlMamoun.Domain.Hospital.Rooms;

/// <summary>حالة غرفة. الجدول: HosSiteStatus000</summary>
public class RoomStatus : CardEntity
{
    public string Notes { get; private set; } = string.Empty;
    public int Color { get; private set; }  // Color (float)
    public int CanUse { get; private set; }
    public int Type { get; private set; }

    protected override int NameLength => 100;

    private RoomStatus() { }

    public RoomStatus(string code, string name)
    {
        SetCard(code, name);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? code = null, string? name = null, string? latinName = null, int? number = null, int? security = null,
        string? notes = null, int? color = null, int? canUse = null, int? type = null)
    {
        SetCard(code, name, latinName, number, security);
        Notes = Limit(notes, Notes, 100);
        Color = color ?? Color;
        CanUse = canUse ?? CanUse;
        Type = type ?? Type;
    }

    public void EnsureCanDelete(bool isUsed) =>
        Ensure(!isUsed, "MamE0503", Messages.RoomStatusInUse);
}
