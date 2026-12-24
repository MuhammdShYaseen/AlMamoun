using AlMamoun.Contracts.DTOs.Cheques;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>
/// الشيكات والأوراق المالية: إصدارها وكل عملية عليها. كل عملية تُحفظ مع قيدها، وإلغاؤها يحذف قيدها.
/// </summary>
public interface IChequeService
{
    /// <summary>شيك واحد مع سجل عملياته والعمليات الممكنة الآن.</summary>
    Task<ChequeResponse> GetAsync(Guid id, CancellationToken ct = default);

    /// <param name="dueTo">الشيكات المستحقة حتى هذا التاريخ.</param>
    Task<PagedResult<ChequeSummary>> GetListAsync(
        ChequeDirection? direction = null, ChequeState? state = null, Guid? accountId = null, DateTime? dueFrom = null,
        DateTime? dueTo = null, Guid? branchId = null, int page = 1, int pageSize = 100, CancellationToken ct = default);

    /// <summary>إضافة شيك مع قيده، إلا إذا كان نمطه يترك توليد القيد للمستخدم.</summary>
    Task<SaveResult> CreateAsync(ChequeRequest request, CancellationToken ct = default);

    /// <summary>ينفذ عملية على الشيك. العمليات الممكنة موجودة في ChequeResponse.AvailableOperations.</summary>
    Task<SaveResult> ExecuteAsync(Guid id, ChequeOperationRequest request, CancellationToken ct = default);

    /// <summary>يلغي آخر عملية ويحذف قيدها. إذا كانت دفعة جزئية تُلغى الدفعة الأخيرة.</summary>
    Task CancelLastOperationAsync(Guid id, CancellationToken ct = default);

    /// <summary>يولّد قيد إصدار الشيك، أو يعيد توليده بالرقم نفسه. قيود العمليات لا تتأثر.</summary>
    Task<SaveResult> GenerateEntryAsync(Guid id, CancellationToken ct = default);

    /// <summary>يحذف قيد إصدار الشيك، ويبقى الشيك وقيود عملياته.</summary>
    Task DeleteEntryAsync(Guid id, CancellationToken ct = default);

    /// <summary>يحذف الشيك وكل قيوده.</summary>
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
