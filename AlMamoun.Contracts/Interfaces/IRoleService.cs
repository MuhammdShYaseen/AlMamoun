using AlMamoun.Contracts.DTOs.Security;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>الأدوار: مجموعات صلاحيات يسمّيها المدير ويسندها إلى المستخدمين. للمدير وحده.</summary>
public interface IRoleService
{
    /// <summary>الأدوار بترتيب أسمائها.</summary>
    Task<IReadOnlyList<RoleResponse>> GetAllAsync(CancellationToken ct = default);

    /// <summary>الدور ومن أُسند إليهم.</summary>
    Task<RoleDetails> GetAsync(Guid id, CancellationToken ct = default);

    Task<Guid> CreateAsync(RoleRequest request, CancellationToken ct = default);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    Task UpdateAsync(Guid id, RoleRequest request, CancellationToken ct = default);

    /// <summary>حذف. يُرفض ما دام مسنداً إلى مستخدم أو يتبعه دور.</summary>
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
