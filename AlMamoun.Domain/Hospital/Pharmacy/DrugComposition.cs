namespace AlMamoun.Domain.Hospital.Pharmacy;

/// <summary>تركيب دواء. الجدول: DrugCompositions000</summary>
public class DrugComposition : AggregateRoot
{
    public Guid MaterialId { get; private set; }  // MatGuid
    public string Composition { get; private set; } = string.Empty;

    private DrugComposition() { }

    public DrugComposition(Guid materialId)
    {
        MaterialId = NotEmpty(materialId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(string? composition = null)
    {
        Composition = Limit(composition, Composition, 1000);
    }
}
