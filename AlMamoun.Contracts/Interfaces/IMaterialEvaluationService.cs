using AlMamoun.Contracts.DTOs.Orders;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>تقييم عينات المواد من الموردين.</summary>
public interface IMaterialEvaluationService
{
    /// <summary>التقييمات، الأحدث أولاً.</summary>
    Task<IReadOnlyList<MaterialEvaluationResponse>> GetListAsync(MaterialEvaluationFilter filter, CancellationToken ct = default);
    Task<MaterialEvaluationResponse> GetAsync(Guid id, CancellationToken ct = default);
    Task<Guid> CreateAsync(MaterialEvaluationRequest request, CancellationToken ct = default);
    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    Task UpdateAsync(Guid id, MaterialEvaluationRequest request, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
