using AlMamoun.Contracts.DTOs.CostCenters;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>شجرة مراكز الكلفة.</summary>
public interface ICostCenterService
{
    /// <summary>كل المراكز مرتبة حسب الرمز.</summary>
    Task<IReadOnlyList<CostCenterResponse>> GetAllAsync(CancellationToken ct = default);

    /// <summary>بطاقة مركز واحد كاملة.</summary>
    Task<CostCenterDetails> GetAsync(Guid id, CancellationToken ct = default);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    Task<Guid> CreateAsync(CostCenterRequest request, CancellationToken ct = default);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    Task UpdateAsync(Guid id, CostCenterRequest request, CancellationToken ct = default);

    /// <summary>ينقل المركز مع أبنائه وأرصدته. Guid.Empty تجعله جذراً.</summary>
    Task MoveAsync(Guid id, Guid newParentId, CancellationToken ct = default);

    /// <summary>حذف. يُرفض إذا كان السجل مستخدماً.</summary>
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
