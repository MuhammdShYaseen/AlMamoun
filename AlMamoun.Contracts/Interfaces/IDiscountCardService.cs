using AlMamoun.Contracts.DTOs.Bills;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>بطاقات حسم الزبائن، وأنماطها وحالاتها.</summary>
public interface IDiscountCardService
{
    /// <summary>البطاقات، الأحدث أولاً. لأحدث بطاقة لزبون أرسل معرّفه وخذ الأولى.</summary>
    /// <param name="search">الرمز كاملاً، أو جزء من اسم الزبون.</param>
    /// <param name="validOn">الصالحة في هذا اليوم فقط: غير مقفلة وضمن تاريخها.</param>
    Task<PagedResult<DiscountCardResponse>> GetListAsync(string? search = null, Guid? customerId = null, Guid? cardTypeId = null, Guid? statusId = null,
        DateTime? validOn = null, int page = 1, int pageSize = 100, CancellationToken ct = default);

    /// <summary>بطاقة واحدة.</summary>
    Task<DiscountCardResponse> GetAsync(Guid id, CancellationToken ct = default);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    Task<Guid> CreateAsync(DiscountCardRequest request, CancellationToken ct = default);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    Task UpdateAsync(Guid id, DiscountCardRequest request, CancellationToken ct = default);

    /// <summary>حذف. يُرفض إذا كان السجل مستعملاً.</summary>
    Task DeleteAsync(Guid id, CancellationToken ct = default);

    /// <summary>قفل البطاقة أو فتحها. المقفلة لا تعطي حسماً.</summary>
    Task SetLockedAsync(Guid id, bool isLocked, CancellationToken ct = default);

    /// <summary>الحسم الذي تعطيه البطاقة لأقلام فاتورة. لا يحفظ شيئاً.</summary>
    Task<DiscountCalculation> CalculateAsync(Guid id, DiscountCalculationRequest request, CancellationToken ct = default);

    /// <summary>أنماط البطاقات.</summary>
    Task<IReadOnlyList<DiscountCardTypeResponse>> GetTypesAsync(CancellationToken ct = default);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    Task<Guid> CreateTypeAsync(DiscountCardTypeRequest request, CancellationToken ct = default);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    Task UpdateTypeAsync(Guid id, DiscountCardTypeRequest request, CancellationToken ct = default);

    /// <summary>حذف. يُرفض إذا كان السجل مستعملاً.</summary>
    Task DeleteTypeAsync(Guid id, CancellationToken ct = default);

    /// <summary>حالات البطاقات.</summary>
    Task<IReadOnlyList<DiscountCardStatusResponse>> GetStatusesAsync(CancellationToken ct = default);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    Task<Guid> CreateStatusAsync(DiscountCardStatusRequest request, CancellationToken ct = default);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    Task UpdateStatusAsync(Guid id, DiscountCardStatusRequest request, CancellationToken ct = default);

    /// <summary>حذف. يُرفض إذا كان السجل مستعملاً.</summary>
    Task DeleteStatusAsync(Guid id, CancellationToken ct = default);
}
