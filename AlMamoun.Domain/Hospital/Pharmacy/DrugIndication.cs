namespace AlMamoun.Domain.Hospital.Pharmacy;

/// <summary>استطباب دواء. الجدول: DrugIndications000</summary>
public class DrugIndication : AggregateRoot
{
    public Guid MaterialId { get; private set; }  // MatGuid
    public string Indication { get; private set; } = string.Empty;

    private DrugIndication() { }

    public DrugIndication(Guid materialId)
    {
        MaterialId = NotEmpty(materialId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(string? indication = null)
    {
        Indication = Limit(indication, Indication, 1000);
    }
}
