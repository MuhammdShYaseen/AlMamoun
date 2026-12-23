namespace AlMamoun.Domain.Hospital.Patients;

/// <summary>فئة تالمأمون. الجدول: hosInsuranceCategoryCard000</summary>
public class InsuranceCategory : CardEntity
{
    public Guid InsuranceId { get; private set; }  // InsuranceGuid
    public decimal MaxAmount { get; private set; }
    public string Note { get; private set; } = string.Empty;

    private InsuranceCategory() { }

    public InsuranceCategory(string code, string name)
    {
        SetCard(code, name);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? code = null, string? name = null, string? latinName = null, int? number = null, int? security = null,
        Guid? insuranceId = null, decimal? maxAmount = null, string? note = null)
    {
        SetCard(code, name, latinName, number, security);
        InsuranceId = insuranceId ?? InsuranceId;
        MaxAmount = maxAmount ?? MaxAmount;
        Note = Limit(note, Note, 250);
    }
}
