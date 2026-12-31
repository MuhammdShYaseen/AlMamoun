using System.ComponentModel.DataAnnotations;

namespace AlMamoun.Contracts.DTOs.Security;

/// <summary>في التعديل: الحقل الذي لا يُرسل يبقى كما هو. كلمة المرور لها طلب مستقل.</summary>
public sealed record UserRequest
{
    /// <summary>اسم الدخول. مطلوب عند الإضافة، ولا يتكرر.</summary>
    public string? UserName { get; init; }
    public string? FirstName { get; init; }
    public string? LastName { get; init; }
    /// <summary>مدير بنفسه. ومن كان أحد أدواره دور مدير فهو مدير أيضاً.</summary>
    public bool? IsAdmin { get; init; }
    /// <summary>القائمة المرسلة تحل محل القائمة السابقة كلها.</summary>
    public IReadOnlyList<Guid>? RoleIds { get; init; }
    public string? Email { get; init; }
    public string? WebSite { get; init; }
    public string? Organization { get; init; }
    public string? Department { get; init; }
    public string? Responsibility { get; init; }
    public string? Address { get; init; }
    public string? Phone1 { get; init; }
    public string? Phone2 { get; init; }
}

public sealed record UserFilter
{
    /// <summary>من لهم هذا الدور، مباشرة أو عبر دور آخر.</summary>
    public Guid? RoleId { get; init; }
    /// <summary>من لا دور لهم وليسوا مدراء.</summary>
    public bool WithoutRole { get; init; }
    /// <summary>من لا كلمة مرور لهم بعد، مثل مستخدمي نسخة مستعادة من البرنامج القديم.</summary>
    public bool WithoutPassword { get; init; }
}

public sealed record RoleName(Guid Id, string Name);

/// <param name="IsAdmin">مدير بنفسه أو عبر أحد أدواره.</param>
/// <param name="Roles">الأدوار المسندة إليه مباشرة.</param>
/// <param name="HasPassword">false: لا يستطيع الدخول حتى تُعيَّن له كلمة مرور.</param>
/// <param name="LockedUntil">مقفل مؤقتاً بسبب محاولات خاطئة، أو null.</param>
public sealed record UserResponse(
    Guid Id, int Number, string UserName, string FullName, bool IsAdmin, IReadOnlyList<RoleName> Roles,
    bool HasPassword, bool IsStopped, DateTime? LockedUntil, DateTime? LastLoginAt);

/// <param name="IsAdminHimself">مدير بنفسه، لا عبر دور.</param>
/// <param name="AllRoles">كل أدواره، ومعها ما تتبعه أدواره.</param>
public sealed record UserDetails(
    UserResponse User, bool IsAdminHimself, IReadOnlyList<RoleName> AllRoles, string FirstName, string LastName, string Email, string WebSite,
    string Organization, string Department, string Responsibility, string Address, string Phone1, string Phone2);

public sealed record SetPasswordRequest
{
    [Required, MaxLength(200)]
    public required string NewPassword { get; init; }

    public override string ToString() => nameof(SetPasswordRequest);
}

/// <summary>ما يُنسخ من مستخدم إلى آخر. المنسوخ يحل محل السابق.</summary>
public sealed record CopyUserRequest
{
    [Required]
    public required Guid SourceUserId { get; init; }
    /// <summary>الصلاحيات والأدوار. صفة المدير لا تُنسخ.</summary>
    public bool Permissions { get; init; } = true;
    /// <summary>سقوف الحسم وأدنى سعر.</summary>
    public bool Limits { get; init; }
    public bool FavoriteAccounts { get; init; }
}

/// <summary>في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
public sealed record RoleRequest
{
    /// <summary>مطلوب عند الإضافة، ولا يتكرر.</summary>
    public string? Name { get; init; }
    /// <summary>كل من له هذا الدور مدير.</summary>
    public bool? IsAdmin { get; init; }
    /// <summary>أدوار يأخذ هذا الدور صلاحياتها أيضاً. القائمة المرسلة تحل محل السابقة.</summary>
    public IReadOnlyList<Guid>? RoleIds { get; init; }
}

/// <param name="Roles">الأدوار التي يتبعها.</param>
/// <param name="UserCount">من أُسند إليهم مباشرة.</param>
public sealed record RoleResponse(Guid Id, int Number, string Name, bool IsAdmin, IReadOnlyList<RoleName> Roles, int UserCount);

/// <param name="Users">من أُسند إليهم مباشرة.</param>
/// <param name="ChildRoles">الأدوار التي تتبعه مباشرة.</param>
public sealed record RoleDetails(RoleResponse Role, IReadOnlyList<RoleName> Users, IReadOnlyList<RoleName> ChildRoles);

/// <summary>حساب، أو مركز كلفة وحده، أو حساب ضمن مركز.</summary>
public sealed record FavoriteAccountItem
{
    public Guid AccountId { get; init; }
    public Guid CostCenterId { get; init; }
}
