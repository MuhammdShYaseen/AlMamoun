using AlMamoun.Contracts.DTOs.Materials;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>شجرة مجموعات المواد.</summary>
public interface IMaterialGroupService
{
    /// <summary>كل المجموعات.</summary>
    Task<IReadOnlyList<MaterialGroupResponse>> GetAllAsync(CancellationToken ct = default);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    Task<Guid> CreateAsync(MaterialGroupRequest request, CancellationToken ct = default);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    Task UpdateAsync(Guid id, MaterialGroupRequest request, CancellationToken ct = default);

    /// <summary>نقل تحت أب آخر. اتركه فارغاً ليصبح جذراً.</summary>
    Task MoveAsync(Guid id, Guid newParentId, CancellationToken ct = default);

    /// <summary>حذف. يُرفض إذا كان السجل مستخدماً.</summary>
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
