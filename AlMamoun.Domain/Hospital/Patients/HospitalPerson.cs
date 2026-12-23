namespace AlMamoun.Domain.Hospital.Patients;

/// <summary>بيانات شخص. الجدول: hosPerson000</summary>
public class HospitalPerson : AggregateRoot
{
    public int Number { get; private set; }  // Number (float)
    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string LatinName { get; private set; } = string.Empty;
    public string FatherName { get; private set; } = string.Empty;
    public string MotherName { get; private set; } = string.Empty;
    public string Nationality { get; private set; } = string.Empty;  // Nation
    public string Job { get; private set; } = string.Empty;
    public string Tel1 { get; private set; } = string.Empty;
    public string Tel2 { get; private set; } = string.Empty;
    public string Tel3 { get; private set; } = string.Empty;
    public string Address { get; private set; } = string.Empty;
    public string IdentityCard { get; private set; } = string.Empty;  // IDCard
    public DateTime IdentityDate { get; private set; } = NoDate;  // IDDate
    public string IdentityPlace { get; private set; } = string.Empty;  // IDPlace
    public DateTime BirthDate { get; private set; } = NoDate;  // BirthDay
    public string BirthPlace { get; private set; } = string.Empty;
    public string WebSite { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public int Type { get; private set; }
    public string Note { get; private set; } = string.Empty;

    private HospitalPerson() { }

    public HospitalPerson(string name)
    {
        Name = NotBlank(name, Name, 250);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, string? code = null, string? name = null, string? latinName = null,
        string? fatherName = null, string? motherName = null, string? nationality = null, string? job = null,
        string? tel1 = null, string? tel2 = null, string? tel3 = null, string? address = null,
        string? identityCard = null, DateTime? identityDate = null, string? identityPlace = null,
        DateTime? birthDate = null, string? birthPlace = null, string? webSite = null, string? email = null,
        int? type = null, string? note = null)
    {
        Number = number ?? Number;
        Code = Limit(code, Code, 100);
        Name = NotBlank(name, Name, 250);
        LatinName = Limit(latinName, LatinName, 250);
        FatherName = Limit(fatherName, FatherName, 250);
        MotherName = Limit(motherName, MotherName, 250);
        Nationality = Limit(nationality, Nationality, 250);
        Job = Limit(job, Job, 250);
        Tel1 = Limit(tel1, Tel1, 250);
        Tel2 = Limit(tel2, Tel2, 250);
        Tel3 = Limit(tel3, Tel3, 250);
        Address = Limit(address, Address, 250);
        IdentityCard = Limit(identityCard, IdentityCard, 250);
        IdentityDate = identityDate ?? IdentityDate;
        IdentityPlace = Limit(identityPlace, IdentityPlace, 250);
        BirthDate = birthDate ?? BirthDate;
        BirthPlace = Limit(birthPlace, BirthPlace, 250);
        WebSite = Limit(webSite, WebSite, 250);
        Email = Limit(email, Email, 250);
        Type = type ?? Type;
        Note = Limit(note, Note, 250);
    }
}
