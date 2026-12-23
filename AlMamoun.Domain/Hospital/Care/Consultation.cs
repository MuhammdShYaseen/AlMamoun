namespace AlMamoun.Domain.Hospital.Care;

/// <summary>استشارة طبية. الجدول: hosCons000</summary>
public class Consultation : AggregateRoot
{
    public int Number { get; private set; }  // Number (float)
    public Guid FileId { get; private set; }  // FileGUID
    public Guid DoctorId { get; private set; }  // DoctorGUID
    public DateTime Date { get; private set; } = NoDate;
    public string Notes { get; private set; } = string.Empty;
    public decimal Cost { get; private set; }
    public int Security { get; private set; }

    private Consultation() { }

    public Consultation(Guid fileId, Guid doctorId)
    {
        FileId = NotEmpty(fileId);
        DoctorId = NotEmpty(doctorId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, DateTime? date = null, string? notes = null, decimal? cost = null, int? security = null)
    {
        Number = number ?? Number;
        Date = date ?? Date;
        Notes = Limit(notes, Notes, 250);
        Cost = cost ?? Cost;
        Security = security ?? Security;
    }
}
