using AlMamoun.Contracts.DTOs.Bills;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>
/// الفواتير. الحفظ عملية واحدة حسب خيارات النمط: حفظ الفاتورة، وترحيلها إلى المستودعات، وتوليد قيدها، وترحيله.
/// إذا فشلت أي خطوة لا يُحفظ شيء.
/// </summary>
public interface IBillService
{
    /// <summary>فاتورة كاملة مع أقلامها.</summary>
    Task<BillResponse> GetAsync(Guid id, CancellationToken ct = default);

    /// <summary>قائمة الفواتير، الأحدث أولاً.</summary>
    Task<PagedResult<BillSummary>> GetListAsync(
        Guid? billTypeId = null, Guid? customerId = null, DateTime? from = null, DateTime? to = null, bool? isPosted = null,
        Guid? branchId = null, int page = 1, int pageSize = 100, CancellationToken ct = default);

    /// <summary>إضافة فاتورة. تُرحّل ويُولّد قيدها حسب خيارات النمط.</summary>
    Task<SaveResult> CreateAsync(BillRequest request, CancellationToken ct = default);

    /// <summary>
    /// يستبدل محتوى الفاتورة مع بقاء رقمها ونمطها، ويعيدها إلى حالتها: مرحّلة إذا كانت مرحّلة، ولها قيد إذا كان لها قيد.
    /// </summary>
    Task<SaveResult> UpdateAsync(Guid id, BillRequest request, CancellationToken ct = default);

    /// <summary>يفك ترحيل الفاتورة إذا كانت مرحّلة، ثم يحذفها مع قيدها.</summary>
    Task DeleteAsync(Guid id, CancellationToken ct = default);

    /// <summary>يرحّل الفاتورة إلى المستودعات. في الجرد المستمر يُعاد توليد قيدها، لأن الكلفة تُعرف عند الترحيل.</summary>
    Task<SaveResult> PostAsync(Guid id, CancellationToken ct = default);

    /// <summary>فك الترحيل من المستودع.</summary>
    Task<SaveResult> UnpostAsync(Guid id, CancellationToken ct = default);

    /// <summary>يولّد قيد الفاتورة، ويستبدل القيد السابق إن وجد مع بقاء رقمه.</summary>
    Task<SaveResult> GenerateEntryAsync(Guid id, CancellationToken ct = default);

    /// <summary>حذف قيد الفاتورة مع بقائها.</summary>
    Task DeleteEntryAsync(Guid id, CancellationToken ct = default);
}
