namespace AlMamoun.Domain.Hospital.Care;

/// <summary>فحص سريري. الجدول: hosClinicalTests000</summary>
public class ClinicalTest : AggregateRoot
{
    public int Number { get; private set; }  // Number (float)
    public Guid FileId { get; private set; }  // FileGuid
    public Guid TestId { get; private set; }  // TestGuid
    public Guid DoctorId { get; private set; }  // DoctorGuid
    public string Result { get; private set; } = string.Empty;

    private ClinicalTest() { }

    public ClinicalTest(Guid fileId, Guid testId)
    {
        FileId = NotEmpty(fileId);
        TestId = NotEmpty(testId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(int? number = null, Guid? doctorId = null, string? result = null)
    {
        Number = number ?? Number;
        DoctorId = doctorId ?? DoctorId;
        Result = Limit(result, Result, 250);
    }
}
