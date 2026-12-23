namespace AlMamoun.Domain.Customers;

/// <summary>زبون برنامج النقاط. الجدول: SCCustomers000</summary>
public class LoyaltyCustomer : AggregateRoot
{
    public int Number { get; private set; }  // Number (float)
    public string Code { get; private set; } = string.Empty;
    public string FirstName { get; private set; } = string.Empty;
    public string MidName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public string LatinFirstName { get; private set; } = string.Empty;
    public string LatinMidName { get; private set; } = string.Empty;
    public string LatinLastName { get; private set; } = string.Empty;
    public string NationalIdentityNumber { get; private set; } = string.Empty;
    public string SubscriptionCode { get; private set; } = string.Empty;  // subscriptionCode
    public DateTime BestTime { get; private set; } = NoDate;
    public string Residence { get; private set; } = string.Empty;
    public string Address { get; private set; } = string.Empty;
    public string City { get; private set; } = string.Empty;
    public string State { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string PostalAddress { get; private set; } = string.Empty;
    public Guid OfferedBranch { get; private set; }  // OfferedBransh
    public Guid DealtWithBranch { get; private set; }
    public DateTime FormReceiptDate { get; private set; } = NoDate;
    public DateTime FormSubmitDate { get; private set; } = NoDate;
    public string Profession { get; private set; } = string.Empty;
    public string Phone1 { get; private set; } = string.Empty;
    public string Phone2 { get; private set; } = string.Empty;
    public string Note { get; private set; } = string.Empty;
    public string Hobbies { get; private set; } = string.Empty;
    public DateTime BirthDate { get; private set; } = NoDate;
    public string Interests { get; private set; } = string.Empty;
    public Guid CustomerSupplier { get; private set; }
    public int Security { get; private set; }  // Security (float)

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, string? code = null, string? firstName = null, string? midName = null,
        string? lastName = null, string? latinFirstName = null, string? latinMidName = null,
        string? latinLastName = null, string? nationalIdentityNumber = null, string? subscriptionCode = null,
        DateTime? bestTime = null, string? residence = null, string? address = null, string? city = null,
        string? state = null, string? email = null, string? postalAddress = null, Guid? offeredBranch = null,
        Guid? dealtWithBranch = null, DateTime? formReceiptDate = null, DateTime? formSubmitDate = null,
        string? profession = null, string? phone1 = null, string? phone2 = null, string? note = null,
        string? hobbies = null, DateTime? birthDate = null, string? interests = null, Guid? customerSupplier = null,
        int? security = null)
    {
        Number = number ?? Number;
        Code = Limit(code, Code, 100);
        FirstName = Limit(firstName, FirstName, 250);
        MidName = Limit(midName, MidName, 250);
        LastName = Limit(lastName, LastName, 250);
        LatinFirstName = Limit(latinFirstName, LatinFirstName, 250);
        LatinMidName = Limit(latinMidName, LatinMidName, 250);
        LatinLastName = Limit(latinLastName, LatinLastName, 250);
        NationalIdentityNumber = Limit(nationalIdentityNumber, NationalIdentityNumber, 250);
        SubscriptionCode = Limit(subscriptionCode, SubscriptionCode, 250);
        BestTime = bestTime ?? BestTime;
        Residence = Limit(residence, Residence, 250);
        Address = Limit(address, Address, 250);
        City = Limit(city, City, 250);
        State = Limit(state, State, 250);
        Email = Limit(email, Email, 250);
        PostalAddress = Limit(postalAddress, PostalAddress, 250);
        OfferedBranch = offeredBranch ?? OfferedBranch;
        DealtWithBranch = dealtWithBranch ?? DealtWithBranch;
        FormReceiptDate = formReceiptDate ?? FormReceiptDate;
        FormSubmitDate = formSubmitDate ?? FormSubmitDate;
        Profession = Limit(profession, Profession, 250);
        Phone1 = Limit(phone1, Phone1, 250);
        Phone2 = Limit(phone2, Phone2, 250);
        Note = Limit(note, Note, 250);
        Hobbies = Limit(hobbies, Hobbies, 250);
        BirthDate = birthDate ?? BirthDate;
        Interests = Limit(interests, Interests, 250);
        CustomerSupplier = customerSupplier ?? CustomerSupplier;
        Security = security ?? Security;
    }
}
