namespace AlMamoun.Domain.Hospital.Rooms;

/// <summary>حجز. الجدول: hosReservation000</summary>
public class Reservation : AggregateRoot
{
    public int Number { get; private set; }  // Number (float)
    public string Code { get; private set; } = string.Empty;
    public Guid AccountId { get; private set; }  // AccGuid
    public DateTime Date { get; private set; } = NoDate;
    public string Notes { get; private set; } = string.Empty;
    public Guid Status { get; private set; }
    public int State { get; private set; }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, string? code = null, Guid? accountId = null, DateTime? date = null, string? notes = null,
        Guid? status = null, int? state = null)
    {
        Number = number ?? Number;
        Code = Limit(code, Code, 100);
        AccountId = accountId ?? AccountId;
        Date = date ?? Date;
        Notes = Limit(notes, Notes, 100);
        Status = status ?? Status;
        State = state ?? State;
    }
}
