namespace AlMamoun.Domain.Hospital.Patients;

/// <summary>حساب مشارك في فاتورة المريض. الجدول: hosPatientAccounts000</summary>
public class PatientAccount : AggregateRoot
{
    public int Number { get; private set; }  // Number (float)
    public Guid PatientId { get; private set; }  // PatientGuid
    public Guid AccountId { get; private set; }  // AccGuid
    public decimal Ratio { get; private set; }
    public string Notes { get; private set; } = string.Empty;

    private PatientAccount() { }

    public PatientAccount(Guid patientId, Guid accountId)
    {
        PatientId = NotEmpty(patientId);
        AccountId = NotEmpty(accountId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(int? number = null, decimal? ratio = null, string? notes = null)
    {
        Number = number ?? Number;
        Ratio = ratio ?? Ratio;
        Notes = Limit(notes, Notes, 250);
    }
}
