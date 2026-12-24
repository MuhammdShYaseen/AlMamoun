using AlMamoun.Contracts.DTOs.Materials;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>تعديل أسعار المواد بالجملة، وسجل أسعارها.</summary>
public interface IMaterialPriceService
{
    /// <summary>تعديل سعر في كل المواد المختارة. تعيد المواد التي تغيّر سعرها. المواد التي لا ينطبق عليها التعديل لا تظهر.</summary>
    Task<IReadOnlyList<MaterialPriceChange>> UpdateAsync(MaterialPriceUpdateRequest request, CancellationToken ct = default);

    /// <summary>سجل أسعار مادة، الأحدث أولاً.</summary>
    Task<IReadOnlyList<MaterialPriceHistoryRow>> GetHistoryAsync(Guid materialId, CancellationToken ct = default);

    /// <summary>
    /// تسجيل أسعار كل المواد كما هي الآن بتاريخ معيّن، لتُقيَّم بها البضاعة في ذلك التاريخ. تعيد عدد المواد.
    /// السجل السابق بالتاريخ نفسه يُستبدل.
    /// </summary>
    Task<int> RecordHistoryAsync(DateTime? date = null, CancellationToken ct = default);

    /// <summary>حذف سجل تاريخ كامل.</summary>
    Task DeleteHistoryAsync(DateTime date, CancellationToken ct = default);
}
