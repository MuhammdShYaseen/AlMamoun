namespace AlMamoun.Domain.Hospital.Radiology;

/// <summary>صورة أشعة. الجدول: hosRadioGraphy000</summary>
public class Radiography : CardEntity
{
    public Guid ParentId { get; private set; }  // ParentGUID
    public int Type { get; private set; }  // type
    public decimal Price { get; private set; }
    public string Unit { get; private set; } = string.Empty;
    public string Notes { get; private set; } = string.Empty;
    public Guid CurrencyId { get; private set; }  // CurrencyGuid
    public decimal CurrencyRate { get; private set; }  // CurrencyVal
    public Guid TypeId { get; private set; }  // TypeGUID

    protected override int NameLength => 100;

    private Radiography() { }

    public Radiography(string code, string name)
    {
        SetCard(code, name);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? code = null, string? name = null, string? latinName = null, int? number = null, int? security = null,
        Guid? parentId = null, int? type = null, decimal? price = null, string? unit = null, string? notes = null,
        Guid? currencyId = null, decimal? currencyRate = null, Guid? typeId = null)
    {
        SetCard(code, name, latinName, number, security);
        ParentId = parentId ?? ParentId;
        Type = type ?? Type;
        Price = price ?? Price;
        Unit = Limit(unit, Unit, 100);
        Notes = Limit(notes, Notes, 100);
        CurrencyId = currencyId ?? CurrencyId;
        CurrencyRate = currencyRate ?? CurrencyRate;
        TypeId = typeId ?? TypeId;
    }

    private readonly List<RadiographyMaterial> _materials = [];

    public IReadOnlyList<RadiographyMaterial> Materials => _materials;

    public void AddMaterial(RadiographyMaterial material)
    {
        material.AttachTo(Id);
        _materials.Add(material);
    }

    public void RemoveMaterial(Guid id) => _materials.RemoveAll(x => x.Id == id);

    public void EnsureCanDelete(bool isUsed) =>
        Ensure(!isUsed, "MamE0505", Messages.RadiographyInUse);
}
