using AlMamoun.Contracts.DTOs.Stores;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>المناقلات بين المستودعات. فاتورتا المناقلة تُحفظان وتُرحّلان وتُحذفان معاً، وتظهران في الفواتير للقراءة.</summary>
public interface IStoreTransferService
{
    /// <summary>قائمة المناقلات. المستودع والفرع يُطابقان جهة الإخراج أو جهة الإدخال.</summary>
    Task<PagedResult<StoreTransferSummary>> GetListAsync(Guid? typeId = null, Guid? storeId = null, Guid? materialId = null,
        DateTime? from = null, DateTime? to = null, bool? isPosted = null, Guid? branchId = null, int page = 1, int pageSize = 100, CancellationToken ct = default);

    /// <summary>مناقلة واحدة مع فاتورتيها كاملتين.</summary>
    Task<StoreTransferResponse> GetAsync(Guid id, CancellationToken ct = default);

    /// <summary>إضافة، مع الترحيل والقيد حسب خيارات النمط.</summary>
    Task<SaveResult> CreateAsync(StoreTransferRequest request, CancellationToken ct = default);

    /// <summary>استبدال المناقلة كلها. تبقى مرحّلة ولها قيد إذا كانت كذلك.</summary>
    Task<SaveResult> UpdateAsync(Guid id, StoreTransferRequest request, CancellationToken ct = default);

    /// <summary>حذف المناقلة مع فاتورتيها وقيديهما وأثرهما في المستودعات.</summary>
    Task DeleteAsync(Guid id, CancellationToken ct = default);

    /// <summary>ترحيل الفاتورتين إلى المستودعات.</summary>
    Task<SaveResult> PostAsync(Guid id, CancellationToken ct = default);

    /// <summary>فك ترحيل الفاتورتين.</summary>
    Task<SaveResult> UnpostAsync(Guid id, CancellationToken ct = default);

    /// <summary>توليد قيدي الفاتورتين من جديد.</summary>
    Task<SaveResult> GenerateEntryAsync(Guid id, CancellationToken ct = default);
}
