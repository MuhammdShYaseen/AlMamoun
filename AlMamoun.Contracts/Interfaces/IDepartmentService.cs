using AlMamoun.Contracts.DTOs.Branches;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>أقسام البيع ومجموعات موادها.</summary>
public interface IDepartmentService
{
    /// <summary>كل الأقسام.</summary>
    /// <param name="branchId">أقسام فرع واحد.</param>
    Task<IReadOnlyList<DepartmentResponse>> GetAllAsync(Guid? branchId = null, CancellationToken ct = default);

    /// <summary>بطاقة قسم واحد مع مجموعات مواده.</summary>
    Task<DepartmentDetails> GetAsync(Guid id, CancellationToken ct = default);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    Task<Guid> CreateAsync(DepartmentRequest request, CancellationToken ct = default);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    Task UpdateAsync(Guid id, DepartmentRequest request, CancellationToken ct = default);

    /// <summary>نقل تحت أب آخر. اتركه فارغاً ليصبح جذراً.</summary>
    Task MoveAsync(Guid id, Guid newParentId, CancellationToken ct = default);

    /// <summary>حذف. يُرفض إذا كان تحته أقسام أو كان مستعملاً.</summary>
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
