namespace AlMamoun.Domain.Hospital.Patients;

/// <summary>طبيب أو عامل في المشفى. الجدول: hosEmployee000</summary>
public class HospitalEmployee : AggregateRoot
{
    public int Number { get; private set; }  // Number (float)
    public string Code { get; private set; } = string.Empty;
    public Guid PersonId { get; private set; }  // PersonGUID
    public string Speciality { get; private set; } = string.Empty;
    public int Type { get; private set; }
    public int Security { get; private set; }
    public int WorkNature { get; private set; }
    public Guid AccountId { get; private set; }  // AccGUID

    private HospitalEmployee() { }

    public HospitalEmployee(Guid personId)
    {
        PersonId = NotEmpty(personId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, string? code = null, string? speciality = null, int? type = null, int? security = null,
        int? workNature = null, Guid? accountId = null)
    {
        Number = number ?? Number;
        Code = Limit(code, Code, 100);
        Speciality = Limit(speciality, Speciality, 100);
        Type = type ?? Type;
        Security = security ?? Security;
        WorkNature = workNature ?? WorkNature;
        AccountId = accountId ?? AccountId;
    }

    public void EnsureCanDelete(bool isUsed) =>
        Ensure(!isUsed, "MamE0502", Messages.HospitalEmployeeInUse);
}
