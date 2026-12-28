using AlMamoun.Contracts.DTOs.Files;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>بطاقات الأنماط المقابلة: أي نمط هنا يقابل نمطاً في ملف آخر.</summary>
public interface IContraTypeService
{
    Task<IReadOnlyList<ContraTypeCardResponse>> GetAllAsync(CancellationToken ct = default);
    Task<ContraTypeCardResponse> GetAsync(Guid id, CancellationToken ct = default);
    Task<Guid> CreateAsync(ContraTypeCardRequest request, CancellationToken ct = default);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    Task UpdateAsync(Guid id, ContraTypeCardRequest request, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
