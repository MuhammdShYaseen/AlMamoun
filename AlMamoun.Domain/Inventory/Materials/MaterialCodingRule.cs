namespace AlMamoun.Domain.Inventory.Materials;

/// <summary>رمز قيمة من قيم خصائص المادة، مثل رمز اللون الأحمر. منه يتولد رمز المادة. الجدول: GenMatOp000</summary>
public class MaterialCodingRule : AggregateRoot
{
    public MaterialCodingField Type { get; private set; }
    public int Number { get; private set; }  // Number (float)
    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string LatinName { get; private set; } = string.Empty;
    public string Notes { get; private set; } = string.Empty;

    private MaterialCodingRule() { }

    public MaterialCodingRule(MaterialCodingField type, string name)
    {
        SetType(type);
        Name = NotBlank(name, Name, 250);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        MaterialCodingField? type = null, int? number = null, string? code = null, string? name = null, string? latinName = null,
        string? notes = null)
    {
        SetType(type ?? Type);
        Number = number ?? Number;
        Code = Limit(code, Code, 100);
        Name = NotBlank(name, Name, 250);
        LatinName = Limit(latinName, LatinName, 250);
        Notes = Limit(notes, Notes, 250);
    }

    private void SetType(MaterialCodingField type)
    {
        Ensure(type != MaterialCodingField.Name, "CodingField", Messages.CodingFieldNotAllowed, type);
        Type = type;
    }
}
