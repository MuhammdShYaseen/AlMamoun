using AlMamoun.Contracts.DTOs.Accounts;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>إعداد القوائم المالية: البنود، والحسابات التصحيحية، وتصنيف الحسابات.</summary>
public interface IFinancialStatementService
{
    /// <summary>الأسطر التي تُصنّف فيها الحسابات.</summary>
    Task<IReadOnlyList<StatementLineResponse>> GetLinesAsync(CancellationToken ct = default);

    Task<IReadOnlyList<StatementSectionResponse>> GetSectionsAsync(CancellationToken ct = default);

    Task<Guid> CreateSectionAsync(StatementSectionRequest request, CancellationToken ct = default);

    Task UpdateSectionAsync(Guid id, StatementSectionRequest request, CancellationToken ct = default);

    /// <summary>يُرفض ما دامت فيه حسابات.</summary>
    Task DeleteSectionAsync(Guid id, CancellationToken ct = default);

    Task<IReadOnlyList<CorrectiveAccountResponse>> GetCorrectiveAccountsAsync(CancellationToken ct = default);

    /// <summary>القائمة المرسلة تحل محل السابقة كلها.</summary>
    Task SetCorrectiveAccountsAsync(IReadOnlyList<CorrectiveAccountRequest> requested, CancellationToken ct = default);

    /// <summary>الحسابات الفرعية التي لن تظهر في القوائم، والسبب. قائمة فارغة تعني أن الإعداد كامل.</summary>
    /// <param name="withBalanceOnly">التي لها رصيد فقط.</param>
    Task<IReadOnlyList<UnclassifiedAccount>> GetUnclassifiedAsync(bool withBalanceOnly = false, CancellationToken ct = default);

    /// <summary>ينسخ إلى كل ما تحت الحساب حسابه الختامي وسطره ونشاطه النقدي وبنده. يعيد عدد الحسابات.</summary>
    Task<int> ApplyToDescendantsAsync(Guid accountId, CancellationToken ct = default);
}
