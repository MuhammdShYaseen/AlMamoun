using AlMamoun.Contracts.DTOs.Security;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>حجب بطاقات بعينها عن مستخدم بعينه. يعمل إذا كان مفعّلاً في إعدادات الملف.</summary>
public interface ICardPermissionService
{
    /// <param name="allowed">null لكل البطاقات.</param>
    Task<PagedResult<CardPermissionResponse>> GetAsync(
        Guid userId, BranchCardKind kind, bool? allowed = null, int page = 1, int pageSize = 100, CancellationToken ct = default);

    Task SetAsync(Guid userId, CardPermissionsRequest request, CancellationToken ct = default);
}
