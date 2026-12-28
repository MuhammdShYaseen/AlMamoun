using AlMamoun.Contracts.DTOs.Allotments;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>تخصيص مصروف مدفوع مقدماً، كإيجار سنة، على أشهره بقيود شهرية.</summary>
public interface IAllotmentService
{
    Task<IReadOnlyList<AllotmentSummary>> GetAllAsync(CancellationToken ct = default);

    /// <summary>البطاقة وأسطرها وأشهرها وقيد كل شهر.</summary>
    Task<AllotmentDetails> GetAsync(Guid id, CancellationToken ct = default);

    Task<Guid> CreateAsync(AllotmentRequest request, CancellationToken ct = default);

    Task UpdateAsync(Guid id, AllotmentRequest request, CancellationToken ct = default);

    /// <summary>تُرفض ما دامت لها قيود.</summary>
    Task DeleteAsync(Guid id, CancellationToken ct = default);

    /// <summary>يولّد قيود شهر واحد أو كل الأشهر، ويرحّلها.</summary>
    Task<IReadOnlyList<AllotmentMonthResult>> GenerateEntriesAsync(Guid id, AllotmentEntriesRequest request, CancellationToken ct = default);

    /// <summary>يحذف القيود المولّدة وسنداتها.</summary>
    /// <param name="month">أي يوم في الشهر المطلوب. وnull لكل الأشهر.</param>
    /// <returns>عدد القيود المحذوفة.</returns>
    Task<int> DeleteEntriesAsync(Guid id, DateTime? month = null, CancellationToken ct = default);
}
