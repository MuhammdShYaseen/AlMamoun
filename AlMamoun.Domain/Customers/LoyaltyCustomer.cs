using System.Globalization;

namespace AlMamoun.Domain.Customers;

/// <summary>زبون في برنامج النقاط. الجدول: SCCustomers000</summary>
/// <remarks>بطاقاته هي بطاقات حسم الزبون المرتبط به، ومشترياته ونقاطه تتبع رقم اشتراكه.</remarks>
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

    /// <summary>رقم صحيح مخزّن نصاً، لأن المشتريات والنقاط تحفظه رقماً. المصدر: smartCardhistory.</summary>
    public string SubscriptionCode { get; private set; } = string.Empty;  // subscriptionCode
    public DateTime BestTime { get; private set; } = NoDate;
    public string Residence { get; private set; } = string.Empty;
    public string Address { get; private set; } = string.Empty;
    public string City { get; private set; } = string.Empty;
    public string State { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string PostalAddress { get; private set; } = string.Empty;
    public Guid OfferedBranchId { get; private set; }  // OfferedBransh
    public Guid DealtWithBranchId { get; private set; }  // DealtWithBranch
    public DateTime FormReceiptDate { get; private set; } = NoDate;
    public DateTime FormSubmitDate { get; private set; } = NoDate;
    public string Profession { get; private set; } = string.Empty;
    public string Phone1 { get; private set; } = string.Empty;
    public string Phone2 { get; private set; } = string.Empty;
    public string Note { get; private set; } = string.Empty;
    public string Hobbies { get; private set; } = string.Empty;
    public DateTime BirthDate { get; private set; } = NoDate;
    public string Interests { get; private set; } = string.Empty;
    public Guid CustomerId { get; private set; }  // CustomerSupplier
    public int Security { get; private set; }  // Security (float)

    private LoyaltyCustomer() { }

    public LoyaltyCustomer(string firstName, Guid customerId, int number, string subscriptionCode)
    {
        FirstName = NotBlank(firstName, FirstName, 250);
        CustomerId = NotEmpty(customerId);
        Number = number;
        SubscriptionCode = ParseCode(subscriptionCode).ToString(CultureInfo.InvariantCulture);
        Security = 1;
    }

    /// <summary>رقم الاشتراك كما تحفظه المشتريات والنقاط، أو 0 إذا لم يكن في البطاقة المنقولة رقم صالح.</summary>
    public int SubscriptionNumber => NumberOf(SubscriptionCode);

    public string FullName => Join(FirstName, MidName, LastName);

    public string LatinFullName => Join(LatinFirstName, LatinMidName, LatinLastName);

    public override string ToString() => FullName;

    /// <param name="hasMovements">هل للاشتراك الحالي مشتريات أو نقاط؟ تغيير رقمه يقطعها عن صاحبها.</param>
    public void ChangeSubscription(string code, bool hasMovements)
    {
        var number = ParseCode(code);
        if (number == SubscriptionNumber)
            return;
        Ensure(!hasMovements, "LoyaltyCodeLocked", Messages.LoyaltyCodeLocked, SubscriptionCode);
        SubscriptionCode = number.ToString(CultureInfo.InvariantCulture);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? code = null, string? firstName = null, string? midName = null, string? lastName = null, string? latinFirstName = null,
        string? latinMidName = null, string? latinLastName = null, string? nationalIdentityNumber = null, Guid? customerId = null,
        DateTime? birthDate = null, string? profession = null, string? hobbies = null, string? interests = null, string? note = null)
    {
        Code = Limit(code, Code, 100);
        FirstName = NotBlank(firstName, FirstName, 250);
        MidName = Limit(midName, MidName, 250);
        LastName = Limit(lastName, LastName, 250);
        LatinFirstName = Limit(latinFirstName, LatinFirstName, 250);
        LatinMidName = Limit(latinMidName, LatinMidName, 250);
        LatinLastName = Limit(latinLastName, LatinLastName, 250);
        NationalIdentityNumber = Limit(nationalIdentityNumber, NationalIdentityNumber, 250);
        CustomerId = NotEmpty(customerId ?? CustomerId);
        BirthDate = birthDate ?? BirthDate;
        Profession = Limit(profession, Profession, 250);
        Hobbies = Limit(hobbies, Hobbies, 250);
        Interests = Limit(interests, Interests, 250);
        Note = Limit(note, Note, 250);
    }

    /// <summary>العنوان ووسائل الاتصال. يعدّل القيم الممررة فقط.</summary>
    public void SetContact(
        string? phone1 = null, string? phone2 = null, string? email = null, string? residence = null, string? address = null,
        string? city = null, string? state = null, string? postalAddress = null, DateTime? bestTime = null)
    {
        Phone1 = Limit(phone1, Phone1, 250);
        Phone2 = Limit(phone2, Phone2, 250);
        Email = Limit(email, Email, 250);
        Residence = Limit(residence, Residence, 250);
        Address = Limit(address, Address, 250);
        City = Limit(city, City, 250);
        State = Limit(state, State, 250);
        PostalAddress = Limit(postalAddress, PostalAddress, 250);
        BestTime = bestTime ?? BestTime;
    }

    /// <summary>استمارة الانتساب. يعدّل القيم الممررة فقط.</summary>
    public void SetForm(DateTime? receiptDate = null, DateTime? submitDate = null, Guid? offeredBranchId = null, Guid? dealtWithBranchId = null)
    {
        FormReceiptDate = receiptDate ?? FormReceiptDate;
        FormSubmitDate = submitDate ?? FormSubmitDate;
        OfferedBranchId = offeredBranchId ?? OfferedBranchId;
        DealtWithBranchId = dealtWithBranchId ?? DealtWithBranchId;
    }

    /// <summary>رقم الاشتراك المكتوب في النص، أو 0 إذا لم يكن رقماً.</summary>
    public static int NumberOf(string code) =>
        int.TryParse(code, NumberStyles.AllowLeadingWhite | NumberStyles.AllowTrailingWhite, CultureInfo.InvariantCulture, out var number) ? number : 0;

    private static int ParseCode(string code)
    {
        var number = NumberOf(code);
        Ensure(number > 0, "LoyaltyCode", Messages.LoyaltyCodeInvalid, code);
        return number;
    }

    private static string Join(params string[] names) => string.Join(' ', names.Where(n => n.Length > 0));
}
