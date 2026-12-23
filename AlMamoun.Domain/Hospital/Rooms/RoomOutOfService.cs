namespace AlMamoun.Domain.Hospital.Rooms;

/// <summary>خروج غرفة من الخدمة. الجدول: hosSiteOut000</summary>
public class RoomOutOfService : AggregateRoot
{
    public int Number { get; private set; }  // Number (float)
    public Guid SiteId { get; private set; }  // SiteGuid
    public DateTime StartDate { get; private set; } = NoDate;
    public DateTime EndDate { get; private set; } = NoDate;
    public string Notes { get; private set; } = string.Empty;
    public int Security { get; private set; }

    private RoomOutOfService() { }

    public RoomOutOfService(Guid siteId)
    {
        SiteId = NotEmpty(siteId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, DateTime? startDate = null, DateTime? endDate = null, string? notes = null,
        int? security = null)
    {
        Number = number ?? Number;
        StartDate = startDate ?? StartDate;
        EndDate = endDate ?? EndDate;
        Notes = Limit(notes, Notes, 250);
        Security = security ?? Security;
    }
}
