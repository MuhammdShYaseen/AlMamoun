using System.ComponentModel.DataAnnotations;

namespace AlMamoun.Contracts.DTOs.Security;

public sealed record LoginRequest
{
    [Required]
    public required string UserName { get; init; }
    [Required, MaxLength(200)]
    public required string Password { get; init; }
    /// <summary>يبقى مسجّلاً بعد إغلاق المتصفح.</summary>
    public bool StaySignedIn { get; init; }

    /// <summary>كلمة المرور لا تظهر في أي سجل.</summary>
    public override string ToString() => UserName;
}

/// <summary>
/// كلمة مرور المدير الأول، من جهاز السيرفر نفسه. إذا كان في القاعدة مدراء (نسخة مستعادة) فالاسم اسم واحد منهم،
/// وإذا لم يكن فيها مدير يُنشأ بهذا الاسم.
/// </summary>
public sealed record FirstAdminRequest
{
    [Required]
    public required string UserName { get; init; }
    [Required, MaxLength(200)]
    public required string Password { get; init; }

    public override string ToString() => UserName;
}

public sealed record ChangePasswordRequest
{
    [Required, MaxLength(200)]
    public required string CurrentPassword { get; init; }
    [Required, MaxLength(200)]
    public required string NewPassword { get; init; }

    public override string ToString() => nameof(ChangePasswordRequest);
}

/// <param name="Id">معرّف المستخدم في القاعدة.</param>
public sealed record SignedInUser(Guid Id, string UserName, string FullName, bool IsAdmin);

/// <param name="NeedsFirstAdmin">لا كلمة مرور لأي مدير بعد: قاعدة جديدة، أو نسخة مستعادة من البرنامج القديم.</param>
/// <param name="User">null إذا لم يُسجّل الدخول.</param>
public sealed record SessionResponse(bool NeedsFirstAdmin, SignedInUser? User);
