namespace AlMamoun.Domain.Hospital.Radiology;

/// <summary>نوع أشعة. الجدول: hosRadioGraphyType000</summary>
public class RadiographyType : CardEntity
{
    public string Notes { get; private set; } = string.Empty;

    protected override int NameLength => 100;

    private RadiographyType() { }

    public RadiographyType(string code, string name)
    {
        SetCard(code, name);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? code = null, string? name = null, string? latinName = null, int? number = null, int? security = null,
        string? notes = null)
    {
        SetCard(code, name, latinName, number, security);
        Notes = Limit(notes, Notes, 100);
    }
}
