using AlMamoun.Contracts.DTOs.Security;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>دخول مستخدمي القاعدة بكلمات مرور برنامجنا. الجلسة في cookie.</summary>
public interface IAuthService
{
    /// <summary>أول ما يسأله الـ client: هل يلزم إنشاء المدير، ومن المستخدم الآن.</summary>
    Task<SessionResponse> GetSessionAsync(CancellationToken ct = default);

    /// <summary>يعيّن كلمة مرور المدير الأول ويسجّل دخوله. يُرفض إذا كان لأي مدير كلمة مرور.</summary>
    Task<SignedInUser> CreateFirstAdminAsync(FirstAdminRequest request, CancellationToken ct = default);

    /// <summary>خمس محاولات خاطئة توقف الحساب ربع ساعة.</summary>
    Task<SignedInUser> LoginAsync(LoginRequest request, CancellationToken ct = default);

    Task LogoutAsync(CancellationToken ct = default);

    /// <summary>ينهي جلسات المستخدم على الأجهزة الأخرى.</summary>
    Task ChangePasswordAsync(ChangePasswordRequest request, CancellationToken ct = default);
}
