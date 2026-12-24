using AlMamoun.Contracts.DTOs.Materials;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>أهداف مبيعات المواد حسب المستودع والفترة.</summary>
public interface IMaterialTargetService
{
    /// <summary>الأهداف المحددة.</summary>
    Task<IReadOnlyList<MaterialTargetResponse>> GetListAsync(
        Guid? periodId = null, Guid? storeId = null, Guid? materialId = null, Guid? groupId = null, CancellationToken ct = default);

    /// <summary>إضافة أو تعديل الأهداف المرسلة. بقية الأهداف لا تتغير.</summary>
    Task SetAsync(IReadOnlyList<MaterialTargetRequest> targets, CancellationToken ct = default);
}
