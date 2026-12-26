using AlMamoun.Contracts.DTOs.Stores;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>أنماط المناقلات بين المستودعات. كل نمط هو نمطا فاتورتين: إخراج وإدخال.</summary>
public interface IStoreTransferTypeService
{
    /// <summary>كل الأنماط.</summary>
    Task<IReadOnlyList<StoreTransferTypeResponse>> GetAllAsync(CancellationToken ct = default);

    /// <summary>نمط واحد مع كل خيارات فاتورتيه.</summary>
    Task<StoreTransferTypeDetails> GetAsync(Guid id, CancellationToken ct = default);

    /// <summary>إضافة نمط مع نمطي فاتورتيه. تعيد معرّف السجل الجديد.</summary>
    Task<Guid> CreateAsync(StoreTransferTypeRequest request, CancellationToken ct = default);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    Task UpdateAsync(Guid id, StoreTransferTypeRequest request, CancellationToken ct = default);

    /// <summary>حذف النمط مع نمطي فاتورتيه. يُرفض إذا استُعمل في مناقلة.</summary>
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
