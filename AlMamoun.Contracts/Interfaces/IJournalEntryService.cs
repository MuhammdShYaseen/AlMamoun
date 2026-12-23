using AlMamoun.Contracts.DTOs.JournalEntries;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>
/// قيود اليومية. القيد المولّد من فاتورة أو سند أو شيك يُقرأ من هنا، لكنه يُعدّل ويُحذف عبر مستنده.
/// </summary>
public interface IJournalEntryService
{
    /// <summary>قيد كامل مع أسطره.</summary>
    Task<JournalEntryResponse> GetAsync(Guid id, CancellationToken ct = default);

    /// <summary>القيود المولّدة من فاتورة أو سند أو شيك.</summary>
    Task<IReadOnlyList<JournalEntryResponse>> GetByDocumentAsync(Guid documentId, CancellationToken ct = default);

    /// <summary>قائمة القيود، الأحدث أولاً.</summary>
    Task<PagedResult<JournalEntrySummary>> GetListAsync(
        DateTime? from = null, DateTime? to = null, bool? isPosted = null, int page = 1, int pageSize = 100, CancellationToken ct = default);

    /// <summary>إضافة قيد يدوي.</summary>
    Task<SaveResult> CreateAsync(JournalEntryRequest request, CancellationToken ct = default);

    /// <summary>يستبدل القيد كاملاً بقيد جديد يحمل الرقم نفسه.</summary>
    /// <returns>معرّف القيد الجديد: معرّف القيد القديم لم يعد موجوداً.</returns>
    Task<SaveResult> ReplaceAsync(Guid id, JournalEntryRequest request, CancellationToken ct = default);

    /// <summary>ترحيل القيد إلى الحسابات.</summary>
    Task<SaveResult> PostAsync(Guid id, CancellationToken ct = default);

    /// <summary>فك ترحيل القيد.</summary>
    Task UnpostAsync(Guid id, CancellationToken ct = default);

    /// <summary>يفك ترحيل القيد إذا كان مرحّلاً، ثم يحذفه.</summary>
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
