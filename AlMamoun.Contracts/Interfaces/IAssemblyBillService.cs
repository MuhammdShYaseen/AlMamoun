using AlMamoun.Contracts.DTOs.Bills;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>
/// فواتير التجميع: تُخرج المكوّنات، وتُدخل المادة المجمّعة بكلفتها، وتبيعها إذا كان في النمط نمط بيع.
/// فواتيرها تُحفظ وتُرحّل وتُحذف معاً، وتظهر في الفواتير للقراءة.
/// </summary>
public interface IAssemblyBillService
{
    /// <summary>قائمة فواتير التجميع، الأحدث أولاً.</summary>
    /// <param name="materialId">مادة مجمّعة أو مكوّن.</param>
    Task<PagedResult<AssemblyBillSummary>> GetListAsync(Guid? typeId = null, Guid? materialId = null, Guid? customerId = null,
        DateTime? from = null, DateTime? to = null, bool? isPosted = null, Guid? branchId = null, int page = 1, int pageSize = 100, CancellationToken ct = default);

    /// <summary>فاتورة تجميع مع فواتيرها كاملة ومكوّنات كل مادة.</summary>
    Task<AssemblyBillResponse> GetAsync(Guid id, CancellationToken ct = default);

    /// <summary>إضافة، مع الترحيل والقيد حسب خيارات كل نمط.</summary>
    Task<SaveResult> CreateAsync(AssemblyBillRequest request, CancellationToken ct = default);

    /// <summary>استبدال فاتورة التجميع كلها. تبقى مرحّلة ولها قيد إذا كانت كذلك.</summary>
    Task<SaveResult> UpdateAsync(Guid id, AssemblyBillRequest request, CancellationToken ct = default);

    /// <summary>حذفها مع فواتيرها وقيودها وأثرها في المستودعات.</summary>
    Task DeleteAsync(Guid id, CancellationToken ct = default);

    /// <summary>ترحيل فواتيرها إلى المستودعات.</summary>
    Task<SaveResult> PostAsync(Guid id, CancellationToken ct = default);

    /// <summary>فك ترحيل فواتيرها.</summary>
    Task<SaveResult> UnpostAsync(Guid id, CancellationToken ct = default);

    /// <summary>توليد قيود فواتيرها من جديد، لكل نمط يولّد قيداً.</summary>
    Task<SaveResult> GenerateEntriesAsync(Guid id, CancellationToken ct = default);
}
