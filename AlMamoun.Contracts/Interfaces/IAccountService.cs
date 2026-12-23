using AlMamoun.Contracts.DTOs.Accounts;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>شجرة الحسابات.</summary>
public interface IAccountService
{
    /// <summary>حساب واحد مع رصيده.</summary>
    Task<AccountResponse> GetAsync(Guid id, CancellationToken ct = default);

    /// <summary>الحسابات مرتبة حسب الرمز.</summary>
    /// <param name="search">جزء من الرمز أو الاسم.</param>
    /// <param name="parentId">أبناء هذا الحساب المباشرون فقط. Guid.Empty للجذور.</param>
    Task<PagedResult<AccountResponse>> GetListAsync(
        string? search = null, Guid? parentId = null, int page = 1, int pageSize = 100, CancellationToken ct = default);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    Task<Guid> CreateAsync(AccountRequest request, CancellationToken ct = default);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    Task UpdateAsync(Guid id, AccountRequest request, CancellationToken ct = default);

    /// <summary>ينقل الحساب مع أبنائه وأرصدته تحت أب آخر. Guid.Empty تجعله جذراً.</summary>
    Task MoveAsync(Guid id, Guid newParentId, CancellationToken ct = default);

    /// <summary>حذف. يُرفض إذا كان السجل مستخدماً.</summary>
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
