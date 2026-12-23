namespace AlMamoun.Domain.Inventory.Materials;

/// <summary>بطاقة مواد بديلة. الجدول: AlternativeMats000</summary>
public class AlternativeMaterialGroup : CardEntity
{
    public string Notes { get; private set; } = string.Empty;

    private AlternativeMaterialGroup() { }

    public AlternativeMaterialGroup(string code, string name)
    {
        SetCard(code, name);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? code = null, string? name = null, string? latinName = null, int? number = null, int? security = null,
        string? notes = null)
    {
        SetCard(code, name, latinName, number, security);
        Notes = Limit(notes, Notes, 1000);
    }
}
