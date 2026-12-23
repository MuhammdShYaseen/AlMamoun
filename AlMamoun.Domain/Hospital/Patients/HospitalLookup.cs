namespace AlMamoun.Domain.Hospital.Patients;

/// <summary>بطاقة تعريف بسيطة. الجدول: HosMiniCard000</summary>
public class HospitalLookup : CardEntity
{
    public string Notes { get; private set; } = string.Empty;
    public int Type { get; private set; }

    protected override int NameLength => 100;

    private HospitalLookup() { }

    public HospitalLookup(string code, string name)
    {
        SetCard(code, name);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? code = null, string? name = null, string? latinName = null, int? number = null, int? security = null,
        string? notes = null, int? type = null)
    {
        SetCard(code, name, latinName, number, security);
        Notes = Limit(notes, Notes, 250);
        Type = type ?? Type;
    }
}
