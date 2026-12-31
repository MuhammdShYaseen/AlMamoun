namespace AlMamoun.Domain.Security;

/// <summary>مستخدم أو دور. الجدول: us000</summary>
public class User : AggregateRoot
{
    /// <summary>قيمتا Type: المستخدم والدور في الجدول نفسه.</summary>
    public const int UserType = 0;
    public const int RoleType = 1;

    public int Number { get; private set; }
    public string LoginName { get; private set; } = string.Empty;
    public string Password { get; private set; } = string.Empty;
    public string PosPassword { get; private set; } = string.Empty;  // POSPassword
    public bool Admin { get; private set; }  // bAdmin
    public decimal MaxDiscount { get; private set; }
    public int MinPrice { get; private set; }
    public bool Active { get; private set; }  // bActive: صفر حتى للمدير الذي يعمل في القاعدة الأصلية، ومعناه غير مؤكد فلا نكتبه
    public string FirstName { get; private set; } = string.Empty;
    public string LastName { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;  // EMail
    public string WebSite { get; private set; } = string.Empty;
    public string Organization { get; private set; } = string.Empty;
    public string Department { get; private set; } = string.Empty;
    public string Responsibility { get; private set; } = string.Empty;
    public string Address { get; private set; } = string.Empty;
    public string Phone1 { get; private set; } = string.Empty;
    public string Phone2 { get; private set; } = string.Empty;
    public int Type { get; private set; }
    public bool IsDirty { get; private set; }  // Dirty
    public DateTime FixedDate { get; private set; } = NoDate;

    private User() { }

    public User(string loginName)
    {
        LoginName = NotBlank(loginName, LoginName, 250);
    }

    /// <summary>الاسم الكامل، أو اسم الدخول إذا لم يُكتب.</summary>
    public string DisplayName => $"{FirstName} {LastName}".Trim() is { Length: > 0 } name ? name : LoginName;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, string? loginName = null, string? password = null, string? posPassword = null,
        bool? admin = null, decimal? maxDiscount = null, int? minPrice = null, bool? active = null,
        string? firstName = null, string? lastName = null, string? email = null, string? webSite = null,
        string? organization = null, string? department = null, string? responsibility = null, string? address = null,
        string? phone1 = null, string? phone2 = null, int? type = null, bool? isDirty = null,
        DateTime? fixedDate = null)
    {
        Number = number ?? Number;
        LoginName = NotBlank(loginName, LoginName, 250);
        Password = Limit(password, Password, 250);
        PosPassword = Limit(posPassword, PosPassword, 250);
        Admin = admin ?? Admin;
        MaxDiscount = maxDiscount ?? MaxDiscount;
        MinPrice = minPrice ?? MinPrice;
        Active = active ?? Active;
        FirstName = Limit(firstName, FirstName, 250);
        LastName = Limit(lastName, LastName, 250);
        Email = Limit(email, Email, 250);
        WebSite = Limit(webSite, WebSite, 250);
        Organization = Limit(organization, Organization, 250);
        Department = Limit(department, Department, 250);
        Responsibility = Limit(responsibility, Responsibility, 250);
        Address = Limit(address, Address, 250);
        Phone1 = Limit(phone1, Phone1, 250);
        Phone2 = Limit(phone2, Phone2, 250);
        Type = type ?? Type;
        IsDirty = isDirty ?? IsDirty;
        FixedDate = fixedDate ?? FixedDate;
    }

    /// <summary>الدور مخزّن في الجدول نفسه، ولا يحذف ما دام مسنداً إلى مستخدمين.</summary>
    public void EnsureCanDelete(bool isRoleWithUsers) =>
        Ensure(!isRoleWithUsers, "MamE0300", Messages.RoleInUse, LoginName);
}
