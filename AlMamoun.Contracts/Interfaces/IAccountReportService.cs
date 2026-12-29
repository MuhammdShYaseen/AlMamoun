using AlMamoun.Contracts.DTOs.Reports;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>التقارير التي تجمع حركة الحسابات وأرصدتها.</summary>
public interface IAccountReportService
{
    /// <summary>أرصدة الحسابات بكل خياراتها.</summary>
    Task<AccountBalancesReport> GetBalancesAsync(AccountBalancesFilter filter, CancellationToken ct = default);

    /// <summary>حركة الحسابات يومية أو أسبوعية أو شهرية أو ربعية أو سنوية.</summary>
    Task<AccountMovementReport> GetMovementAsync(AccountMovementFilter filter, CancellationToken ct = default);

    /// <summary>شجرة الحسابات.</summary>
    /// <param name="accountId">إذا لم يُرسل فكل الحسابات.</param>
    /// <param name="finalAccountId">الحسابات التي تصب في هذا الحساب الختامي وحدها.</param>
    /// <param name="usedOnly">الحسابات التي عليها قيود، وآباؤها.</param>
    Task<IReadOnlyList<AccountTreeRow>> GetTreeAsync(Guid? accountId = null, Guid? finalAccountId = null, bool usedOnly = false, CancellationToken ct = default);

    /// <summary>رصيد كل حساب تحت الحساب المطلوب بكل عملة سُجّلت عليه.</summary>
    /// <param name="salesmanNumber">أسطر هذا البائع وحدها، كصندوق نقطة بيع.</param>
    Task<IReadOnlyList<CurrencyBalanceRow>> GetCurrencyBalancesAsync(
        Guid accountId, DateTime? to = null, bool includeUnposted = false, int? salesmanNumber = null, CancellationToken ct = default);

    /// <summary>مقبوضات الصناديق ومدفوعاتها حسب الحساب المقابل.</summary>
    Task<CashMovementReport> GetCashMovementAsync(CashMovementFilter filter, CancellationToken ct = default);

    /// <summary>أرصدة الحسابات المفضلة.</summary>
    Task<IReadOnlyList<FavoriteAccountRow>> GetFavoritesAsync(FavoriteAccountsFilter filter, CancellationToken ct = default);
}
