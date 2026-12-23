namespace AlMamoun.Domain.Restaurant.Setup;

/// <summary>نادل أو سائق. الجدول: RestVendor000</summary>
public class RestaurantStaff : CardEntity
{
    public int Type { get; private set; }
    public string Phone { get; private set; } = string.Empty;
    public string Address { get; private set; } = string.Empty;
    public string Certificate { get; private set; } = string.Empty;
    public DateTime BirthDate { get; private set; } = NoDate;
    public string Work { get; private set; } = string.Empty;
    public string Notes { get; private set; } = string.Empty;
    public Guid AccountId { get; private set; }  // AccountGUID
    public long BranchMask { get; private set; }
    public Guid DepartmentId { get; private set; }  // DepartID

    private RestaurantStaff() { }

    public RestaurantStaff(string code, string name)
    {
        SetCard(code, name);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? code = null, string? name = null, string? latinName = null, int? number = null, int? security = null,
        int? type = null, string? phone = null, string? address = null, string? certificate = null,
        DateTime? birthDate = null, string? work = null, string? notes = null, Guid? accountId = null,
        long? branchMask = null, Guid? departmentId = null)
    {
        SetCard(code, name, latinName, number, security);
        Type = type ?? Type;
        Phone = Limit(phone, Phone, 100);
        Address = Limit(address, Address, 250);
        Certificate = Limit(certificate, Certificate, 250);
        BirthDate = birthDate ?? BirthDate;
        Work = Limit(work, Work, 250);
        Notes = Limit(notes, Notes, 250);
        AccountId = accountId ?? AccountId;
        BranchMask = branchMask ?? BranchMask;
        DepartmentId = departmentId ?? DepartmentId;
    }
}
