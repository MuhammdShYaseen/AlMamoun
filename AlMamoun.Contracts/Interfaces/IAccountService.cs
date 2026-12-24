using AlMamoun.Contracts.DTOs.Accounts;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>شجرة الحسابات.</summary>
public interface IAccountService
{
    /// <summary>بطاقة حساب واحد كاملة.</summary>
    Task<AccountDetails> GetAsync(Guid id, CancellationToken ct = default);

    /// <summary>الحسابات مرتبة حسب الرمز.</summary>
    /// <param name="search">جزء من الرمز أو الاسم.</param>
    /// <param name="parentId">أبناء هذا الحساب المباشرون فقط. Guid.Empty للجذور.</param>
    Task<PagedResult<AccountResponse>> GetListAsync(
        string? search = null, Guid? parentId = null, AccountType? type = null, int page = 1, int pageSize = 100, CancellationToken ct = default);

    /// <summary>الحساب وكل ما يدخل في رصيده: أبناؤه بكل مستوياتهم، وفروعه إذا كان تجميعياً.</summary>
    Task<IReadOnlyList<AccountNode>> GetDescendantsAsync(Guid id, CancellationToken ct = default);

    /// <summary>الرمز المقترح لحساب جديد تحت هذا الأب.</summary>
    Task<string> GetNextCodeAsync(Guid? parentId = null, CancellationToken ct = default);

    /// <summary>هل يتجاوز الحساب سقفه إذا سُجّل عليه هذا المبلغ؟ يُحسب معه ما على الحساب من قيود غير مرحّلة.</summary>
    /// <returns>التنبيهات، أو قائمة فارغة إذا كان المبلغ ضمن السقف.</returns>
    Task<IReadOnlyList<DomainWarning>> CheckLimitAsync(Guid id, decimal debit = 0, decimal credit = 0, CancellationToken ct = default);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    Task<Guid> CreateAsync(AccountRequest request, CancellationToken ct = default);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    Task UpdateAsync(Guid id, AccountRequest request, CancellationToken ct = default);

    /// <summary>ينقل الحساب مع أبنائه وأرصدته تحت أب آخر. Guid.Empty تجعله جذراً.</summary>
    Task MoveAsync(Guid id, Guid newParentId, CancellationToken ct = default);

    /// <summary>حذف. يُرفض إذا كان السجل مستخدماً.</summary>
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
