using AlMamoun.Contracts.DTOs.Security;
using AlMamoun.Contracts.DTOs.Vouchers;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>سندات القبض والدفع واليومية. يُحفظ السند ومعه قيده، ويُرحّل القيد إذا كان النمط يرحّل آلياً.</summary>
public interface IVoucherService
{
    /// <summary>سند واحد. أسطره في قيده: journal-entries/by-document.</summary>
    Task<VoucherResponse> GetAsync(Guid id, CancellationToken ct = default);

    /// <summary>قائمة السندات المطابقة للشروط، الأحدث أولاً.</summary>
    Task<PagedResult<VoucherResponse>> GetListAsync(
        VoucherFilter? filter = null, int page = 1, int pageSize = 100, CancellationToken ct = default);

    /// <summary>إضافة سند مع قيده.</summary>
    Task<SaveResult> CreateAsync(VoucherRequest request, CancellationToken ct = default);

    /// <summary>يعدّل السند ويعيد توليد قيده بالرقم نفسه. نمط السند لا يتغير.</summary>
    Task<SaveResult> UpdateAsync(Guid id, VoucherRequest request, CancellationToken ct = default);

    /// <summary>حذف السند مع قيده.</summary>
    Task DeleteAsync(Guid id, CancellationToken ct = default);

    /// <summary>يغيّر سرية سندات نمط في مدة، ومعها قيودها إذا طُلب. يعيد عدد ما تغيّر.</summary>
    Task<int> SetSecurityAsync(DocumentSecurityRequest request, CancellationToken ct = default);
}
