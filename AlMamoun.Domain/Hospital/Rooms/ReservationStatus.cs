namespace AlMamoun.Domain.Hospital.Rooms;

/// <summary>حالة حجز. الجدول: HosReservationStatus000</summary>
public class ReservationStatus : CardEntity
{
    public Guid SiteStatusId { get; private set; }  // SiteStatusGUID
    public string Notes { get; private set; } = string.Empty;
    public int Color { get; private set; }  // Color (float)

    protected override int NameLength => 100;

    private ReservationStatus() { }

    public ReservationStatus(string code, string name)
    {
        SetCard(code, name);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? code = null, string? name = null, string? latinName = null, int? number = null, int? security = null,
        Guid? siteStatusId = null, string? notes = null, int? color = null)
    {
        SetCard(code, name, latinName, number, security);
        SiteStatusId = siteStatusId ?? SiteStatusId;
        Notes = Limit(notes, Notes, 100);
        Color = color ?? Color;
    }
}
