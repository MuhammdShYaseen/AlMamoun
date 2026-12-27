using AlMamoun.Contracts.DTOs.Accounts;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>مطابقة الحسابات: الرصيد الذي وافق عليه صاحب الحساب حتى تاريخ، وهل بقي كما هو.</summary>
public interface IAccountReconciliationService
{
    /// <summary>الأقدم أولاً.</summary>
    Task<IReadOnlyList<ReconciliationResponse>> GetListAsync(ReconciliationFilter filter, CancellationToken ct = default);

    Task<ReconciliationResponse> GetAsync(Guid id, CancellationToken ct = default);

    /// <summary>الحسابات التي طوبقت في مدة أو لم تُطابَق، مع آخر مطابقة والرصيد الحالي. الحسابات الفرعية فقط.</summary>
    Task<IReadOnlyList<ReconciliationStatusRow>> GetStatusAsync(ReconciliationStatusFilter filter, CancellationToken ct = default);

    /// <summary>بعدها يعطي ترحيل قيد بتاريخ أقدم على الحساب نفسه التنبيه MamW0044.</summary>
    Task<Guid> CreateAsync(ReconciliationRequest request, CancellationToken ct = default);

    Task UpdateAsync(Guid id, ReconciliationUpdateRequest request, CancellationToken ct = default);

    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
