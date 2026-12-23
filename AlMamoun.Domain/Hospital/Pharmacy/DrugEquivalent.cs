namespace AlMamoun.Domain.Hospital.Pharmacy;

/// <summary>دواء مكافئ. الجدول: DrugEquivalents000</summary>
public class DrugEquivalent : AggregateRoot
{
    public int Number { get; private set; }
    public Guid MaterialId { get; private set; }  // MatGuid
    public Guid EquivalentId { get; private set; }  // EquivalentGuid
    public string Note { get; private set; } = string.Empty;

    private DrugEquivalent() { }

    public DrugEquivalent(Guid materialId, Guid equivalentId)
    {
        MaterialId = NotEmpty(materialId);
        EquivalentId = NotEmpty(equivalentId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(int? number = null, string? note = null)
    {
        Number = number ?? Number;
        Note = Limit(note, Note, 250);
    }
}
