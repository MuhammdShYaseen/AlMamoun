namespace AlMamoun.Domain.Exchange.Operations;

/// <summary>زبون صرافة. الجدول: TrnCustomer000</summary>
public class ExchangeCustomer : AggregateRoot
{
    public int Number { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string FatherName { get; private set; } = string.Empty;
    public string MotherName { get; private set; } = string.Empty;
    public string Nationality { get; private set; } = string.Empty;  // Nation
    public DateTime BirthDate { get; private set; } = NoDate;
    public string BirthPlace { get; private set; } = string.Empty;
    public string Phone { get; private set; } = string.Empty;
    public string IdentityType { get; private set; } = string.Empty;
    public string IdentityNo { get; private set; } = string.Empty;
    public DateTime IdentityDate { get; private set; } = NoDate;
    public string IdentityPlace { get; private set; } = string.Empty;
    public string Address { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;

    private ExchangeCustomer() { }

    public ExchangeCustomer(string name)
    {
        Name = NotBlank(name, Name, 250);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, string? name = null, string? fatherName = null, string? motherName = null,
        string? nationality = null, DateTime? birthDate = null, string? birthPlace = null, string? phone = null,
        string? identityType = null, string? identityNo = null, DateTime? identityDate = null,
        string? identityPlace = null, string? address = null, string? lastName = null)
    {
        Number = number ?? Number;
        Name = NotBlank(name, Name, 250);
        FatherName = Limit(fatherName, FatherName, 250);
        MotherName = Limit(motherName, MotherName, 250);
        Nationality = Limit(nationality, Nationality, 250);
        BirthDate = birthDate ?? BirthDate;
        BirthPlace = Limit(birthPlace, BirthPlace, 250);
        Phone = Limit(phone, Phone, 250);
        IdentityType = Limit(identityType, IdentityType, 250);
        IdentityNo = Limit(identityNo, IdentityNo, 250);
        IdentityDate = identityDate ?? IdentityDate;
        IdentityPlace = Limit(identityPlace, IdentityPlace, 250);
        Address = Limit(address, Address, 250);
        LastName = Limit(lastName, LastName, 250);
    }
}
