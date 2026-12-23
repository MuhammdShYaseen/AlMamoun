namespace AlMamoun.Domain.Hospital.Radiology;

/// <summary>قالب تقرير أشعة. الجدول: HosRadioGraphyTemplate000</summary>
public class RadiographyTemplate : CardEntity
{
    public string Template { get; private set; } = string.Empty;

    private RadiographyTemplate() { }

    public RadiographyTemplate(string code, string name)
    {
        SetCard(code, name);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? code = null, string? name = null, string? latinName = null, int? number = null, int? security = null,
        string? template = null)
    {
        SetCard(code, name, latinName, number, security);
        Template = Limit(template, Template, 1000);
    }
}
