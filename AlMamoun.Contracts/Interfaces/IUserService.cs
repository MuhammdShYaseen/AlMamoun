using AlMamoun.Contracts.DTOs.Security;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>مستخدمو البرنامج. للمدير وحده.</summary>
public interface IUserService
{
    /// <summary>المستخدمون بترتيب أرقامهم.</summary>
    Task<IReadOnlyList<UserResponse>> GetAllAsync(UserFilter filter, CancellationToken ct = default);

    Task<UserDetails> GetAsync(Guid id, CancellationToken ct = default);

    /// <summary>إضافة. لا يدخل المستخدم حتى تُعيَّن له كلمة مرور.</summary>
    Task<Guid> CreateAsync(UserRequest request, CancellationToken ct = default);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    Task UpdateAsync(Guid id, UserRequest request, CancellationToken ct = default);

    /// <summary>كلمة مرور أولى أو بديلة عن المنسية. تنتهي جلساته ويُفتح إذا كان مقفلاً.</summary>
    Task SetPasswordAsync(Guid id, SetPasswordRequest request, CancellationToken ct = default);

    /// <summary>يمنعه من الدخول وينهي جلساته فوراً. اسمه وصلاحياته وكلمة مروره تبقى.</summary>
    Task StopAsync(Guid id, CancellationToken ct = default);

    /// <summary>يعيد المستخدم الموقوف، أو يفتح المقفل قبل انتهاء مدته.</summary>
    Task ResumeAsync(Guid id, CancellationToken ct = default);

    /// <summary>ينسخ إليه إعدادات مستخدم آخر.</summary>
    Task CopyAsync(Guid id, CopyUserRequest request, CancellationToken ct = default);

    /// <summary>حذف. يُرفض إذا كانت له عمليات مسجّلة باسمه.</summary>
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
