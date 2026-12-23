namespace AlMamoun.Domain.Hospital.Patients;

/// <summary>مرافق. الجدول: HosGuestCompanion000</summary>
public class GuestCompanion : AggregateRoot
{
    public int Number { get; private set; }  // Number (float)
    public Guid ParentId { get; private set; }  // ParentGuid
    public string Name { get; private set; } = string.Empty;
    public DateTime BirthDate { get; private set; } = NoDate;
    public string IdentityNumber { get; private set; } = string.Empty;  // Id

    private GuestCompanion() { }

    public GuestCompanion(string name)
    {
        Name = NotBlank(name, Name, 100);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, Guid? parentId = null, string? name = null, DateTime? birthDate = null,
        string? identityNumber = null)
    {
        Number = number ?? Number;
        ParentId = parentId ?? ParentId;
        Name = NotBlank(name, Name, 100);
        BirthDate = birthDate ?? BirthDate;
        IdentityNumber = Limit(identityNumber, IdentityNumber, 100);
    }
}
