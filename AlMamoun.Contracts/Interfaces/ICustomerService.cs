using AlMamoun.Contracts.DTOs.Customers;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>الزبائن والموردون. لكل منهم حساب في شجرة الحسابات.</summary>
public interface ICustomerService
{
    /// <summary>بطاقة زبون واحد كاملة.</summary>
    Task<CustomerDetails> GetAsync(Guid id, CancellationToken ct = default);

    /// <param name="search">جزء من الاسم أو رقم الهاتف، أو الباركود كاملاً.</param>
    /// <param name="accountId">زبائن هذا الحساب وكل ما تحته، أو كل ما يجمعه إذا كان تجميعياً.</param>
    /// <param name="conditionId">شرط زبائن محفوظ. يُطبَّق مع بقية الشروط.</param>
    Task<PagedResult<CustomerResponse>> GetListAsync(
        string? search = null, Guid? accountId = null, bool includeHidden = true, Guid? conditionId = null, int page = 1, int pageSize = 100,
        CancellationToken ct = default);

    /// <summary>آخر سعر لكل مادة عند الزبون.</summary>
    Task<IReadOnlyList<CustomerPriceResponse>> GetPricesAsync(Guid id, CancellationToken ct = default);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    Task<Guid> CreateAsync(CustomerRequest request, CancellationToken ct = default);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو. تغيير الحساب يؤثر في الحركات الجديدة فقط.</summary>
    Task UpdateAsync(Guid id, CustomerRequest request, CancellationToken ct = default);

    /// <summary>حذف. يُرفض إذا كان السجل مستخدماً.</summary>
    /// <param name="withAccount">هل يُحذف حسابه معه؟ وإلا يبقى في شجرة الحسابات.</param>
    Task DeleteAsync(Guid id, bool withAccount = false, CancellationToken ct = default);
}
