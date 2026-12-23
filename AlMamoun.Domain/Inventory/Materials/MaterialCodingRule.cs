namespace AlMamoun.Domain.Inventory.Materials;

/// <summary>قاعدة توليد رمز المادة واسمها. الجدول: GenMatOp000</summary>
public class MaterialCodingRule : AggregateRoot
{
    public int Type { get; private set; }
    public int Number { get; private set; }  // Number (float)
    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string LatinName { get; private set; } = string.Empty;
    public string Notes { get; private set; } = string.Empty;

    private MaterialCodingRule() { }

    public MaterialCodingRule(string name)
    {
        Name = NotBlank(name, Name, 250);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? type = null, int? number = null, string? code = null, string? name = null, string? latinName = null,
        string? notes = null)
    {
        Type = type ?? Type;
        Number = number ?? Number;
        Code = Limit(code, Code, 100);
        Name = NotBlank(name, Name, 250);
        LatinName = Limit(latinName, LatinName, 250);
        Notes = Limit(notes, Notes, 250);
    }
}
