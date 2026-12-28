using AlMamoun.Contracts.DTOs.Orders;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>تقييم الموردين ومعاييره.</summary>
public interface ISupplierEvaluationService
{
    Task<IReadOnlyList<EvaluationCriterionResponse>> GetCriteriaAsync(CancellationToken ct = default);
    Task<Guid> CreateCriterionAsync(EvaluationCriterionRequest request, CancellationToken ct = default);
    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    Task UpdateCriterionAsync(Guid id, EvaluationCriterionRequest request, CancellationToken ct = default);
    /// <summary>يُرفض إذا استُعمل في تقييم.</summary>
    Task DeleteCriterionAsync(Guid id, CancellationToken ct = default);

    /// <summary>التقييمات، الأحدث أولاً.</summary>
    Task<IReadOnlyList<SupplierEvaluationResponse>> GetListAsync(SupplierEvaluationFilter filter, CancellationToken ct = default);
    Task<SupplierEvaluationResponse> GetAsync(Guid id, CancellationToken ct = default);
    Task<Guid> CreateAsync(SupplierEvaluationRequest request, CancellationToken ct = default);
    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    Task UpdateAsync(Guid id, SupplierEvaluationRequest request, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
