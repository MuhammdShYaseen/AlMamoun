using AlMamoun.Contracts.DTOs.Settings;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>مجموعات الأنماط في القوائم: شجرة تجمع أنماط الفواتير والسندات والأوراق المالية.</summary>
public interface ITypeGroupService
{
    /// <summary>كل المجموعات مع أنماطها.</summary>
    Task<IReadOnlyList<TypeGroupResponse>> GetAllAsync(CancellationToken ct = default);

    /// <summary>مجموعة واحدة مع أنماطها.</summary>
    Task<TypeGroupResponse> GetAsync(Guid id, CancellationToken ct = default);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    Task<Guid> CreateAsync(TypeGroupRequest request, CancellationToken ct = default);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    Task UpdateAsync(Guid id, TypeGroupRequest request, CancellationToken ct = default);

    /// <summary>نقل تحت أب آخر. اتركه فارغاً لتصبح مجموعة رئيسية.</summary>
    Task MoveAsync(Guid id, Guid newParentId, CancellationToken ct = default);

    /// <summary>حذف المجموعة دون أنماطها. يُرفض إذا كانت تحتها مجموعات.</summary>
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
