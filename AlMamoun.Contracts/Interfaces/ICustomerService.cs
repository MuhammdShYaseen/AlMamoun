using AlMamoun.Contracts.DTOs.Customers;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>الزبائن والموردون. لكل منهم حساب في شجرة الحسابات.</summary>
public interface ICustomerService
{
    /// <summary>زبون واحد.</summary>
    Task<CustomerResponse> GetAsync(Guid id, CancellationToken ct = default);

    /// <param name="search">جزء من الاسم أو رقم الهاتف.</param>
    Task<PagedResult<CustomerResponse>> GetListAsync(
        string? search = null, int page = 1, int pageSize = 100, CancellationToken ct = default);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    Task<Guid> CreateAsync(CustomerRequest request, CancellationToken ct = default);

    /// <summary>حساب الزبون لا يتغير بعد إنشائه.</summary>
    Task UpdateAsync(Guid id, CustomerRequest request, CancellationToken ct = default);

    /// <summary>يحذف بطاقة الزبون ويبقى حسابه، ويمكن حذفه من شجرة الحسابات إذا لم يكن مستخدماً.</summary>
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
