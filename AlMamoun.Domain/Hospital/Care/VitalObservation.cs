namespace AlMamoun.Domain.Hospital.Care;

/// <summary>مراقبة علامات حيوية. الجدول: hosObservation000</summary>
public class VitalObservation : AggregateRoot
{
    public int Number { get; private set; }  // Number (float)
    public Guid FileId { get; private set; }  // FileGUID
    public DateTime Date { get; private set; } = NoDate;
    public string Bp { get; private set; } = string.Empty;
    public string Pulse { get; private set; } = string.Empty;
    public decimal Temperature { get; private set; }  // Tempreture
    public decimal Water { get; private set; }
    public decimal Serum { get; private set; }
    public decimal Exp { get; private set; }
    public string Dejection { get; private set; } = string.Empty;
    public string Vomit { get; private set; } = string.Empty;
    public string Notes { get; private set; } = string.Empty;
    public Guid NurseId { get; private set; }  // NurseGUID
    public int Security { get; private set; }

    private VitalObservation() { }

    public VitalObservation(Guid fileId)
    {
        FileId = NotEmpty(fileId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, DateTime? date = null, string? bp = null, string? pulse = null,
        decimal? temperature = null, decimal? water = null, decimal? serum = null, decimal? exp = null,
        string? dejection = null, string? vomit = null, string? notes = null, Guid? nurseId = null,
        int? security = null)
    {
        Number = number ?? Number;
        Date = date ?? Date;
        Bp = Limit(bp, Bp, 100);
        Pulse = Limit(pulse, Pulse, 100);
        Temperature = temperature ?? Temperature;
        Water = water ?? Water;
        Serum = serum ?? Serum;
        Exp = exp ?? Exp;
        Dejection = Limit(dejection, Dejection, 100);
        Vomit = Limit(vomit, Vomit, 100);
        Notes = Limit(notes, Notes, 250);
        NurseId = nurseId ?? NurseId;
        Security = security ?? Security;
    }
}
