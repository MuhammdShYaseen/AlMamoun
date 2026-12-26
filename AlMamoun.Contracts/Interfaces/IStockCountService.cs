using AlMamoun.Contracts.DTOs.Stores;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>الجرد: ما في المستودع، ومحاضر الجرد، وتسوية الفرق بفاتورتي إدخال وإخراج.</summary>
public interface IStockCountService
{
    /// <summary>قائمة الجرد: ما في المستودع حتى نهاية يوم، مفصّلاً حسب الصلاحية والرقم التسلسلي.</summary>
    Task<IReadOnlyList<StockSheetRow>> GetSheetAsync(Guid storeId, DateTime? date = null, Guid? materialId = null, Guid? groupId = null, Guid? conditionId = null, bool includeEmpty = false, CancellationToken ct = default);

    /// <summary>قائمة المحاضر.</summary>
    Task<PagedResult<StockCountSummary>> GetListAsync(DateTime? from = null, DateTime? to = null, int page = 1, int pageSize = 100, CancellationToken ct = default);

    /// <summary>محضر واحد مع أسطره والفرق في كل سطر.</summary>
    Task<StockCountDetails> GetAsync(Guid id, CancellationToken ct = default);

    /// <summary>إضافة محضر. لا تغيّر الكميات حتى تُنفّذ التسوية.</summary>
    Task<Guid> CreateAsync(StockCountRequest request, CancellationToken ct = default);

    /// <summary>تعديل محضر لم يُسوَّ: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    Task UpdateAsync(Guid id, StockCountRequest request, CancellationToken ct = default);

    /// <summary>حذف محضر لم يُسوَّ.</summary>
    Task DeleteAsync(Guid id, CancellationToken ct = default);

    /// <summary>تسوية الفرق: فاتورة إدخال للزيادة وفاتورة إخراج للنقص، بتاريخ المحضر.</summary>
    Task<StockAdjustmentResult> AdjustAsync(Guid id, Guid storeId, CancellationToken ct = default);

    /// <summary>إلغاء التسوية: حذف فاتورتيها مع أثرهما.</summary>
    Task CancelAdjustmentAsync(Guid id, CancellationToken ct = default);

    /// <summary>إعدادات فاتورتي التسوية: العام، والخاص بكل مستودع.</summary>
    Task<IReadOnlyList<StockAdjustmentSettingsResponse>> GetSettingsAsync(CancellationToken ct = default);

    /// <summary>حفظ إعداد مستودع. المعرّف الصفري للإعداد العام.</summary>
    Task SaveSettingsAsync(Guid storeId, StockAdjustmentSettingsRequest request, CancellationToken ct = default);

    /// <summary>حذف إعداد مستودع، فيعود إلى الإعداد العام أو إلى نمطي إدخال المستودع وإخراجه.</summary>
    Task DeleteSettingsAsync(Guid storeId, CancellationToken ct = default);
}
