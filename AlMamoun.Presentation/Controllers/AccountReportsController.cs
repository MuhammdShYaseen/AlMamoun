using AlMamoun.Contracts.DTOs.Reports;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>أرصدة الحسابات وحركتها. ما لم تُرسل عملة فالأرقام بالعملة الأساسية، وما لم يُطلب غيره فمن القيود المرحّلة.</summary>
[ApiController, Screen(PermissionSubject.AccountReports)]
[Route("api/account-reports")]
public sealed class AccountReportsController(IAccountReportService service) : ControllerBase
{
    /// <summary>أرصدة الحسابات: ميزان المراجعة بكل خياراته، والأرصدة المدينة والدائنة، وما تجاوز سقفه، وورقة العمل.</summary>
    [HttpGet("balances")]
    public Task<AccountBalancesReport> GetBalances([FromQuery] AccountBalancesFilter filter, CancellationToken ct) => service.GetBalancesAsync(filter, ct);

    /// <summary>حركة الحسابات يومية أو أسبوعية أو شهرية أو ربعية أو سنوية.</summary>
    [HttpGet("movement")]
    public Task<AccountMovementReport> GetMovement([FromQuery] AccountMovementFilter filter, CancellationToken ct) => service.GetMovementAsync(filter, ct);

    /// <summary>شجرة الحسابات بترتيب العرض.</summary>
    [HttpGet("tree")]
    public Task<IReadOnlyList<AccountTreeRow>> GetTree(Guid? accountId = null, Guid? finalAccountId = null, bool usedOnly = false, CancellationToken ct = default) =>
        service.GetTreeAsync(accountId, finalAccountId, usedOnly, ct);

    /// <summary>رصيد كل حساب تحت الحساب المطلوب بكل عملة سُجّلت عليه.</summary>
    [HttpGet("currency-balances/{accountId:guid}")]
    public Task<IReadOnlyList<CurrencyBalanceRow>> GetCurrencyBalances(
        Guid accountId, DateTime? to = null, bool includeUnposted = false, int? salesmanNumber = null, CancellationToken ct = default) =>
        service.GetCurrencyBalancesAsync(accountId, to, includeUnposted, salesmanNumber, ct);

    /// <summary>مقبوضات الصناديق ومدفوعاتها حسب الحساب المقابل، والقيود التي حسابها المقابل ناقص.</summary>
    [HttpGet("cash-movement")]
    public Task<CashMovementReport> GetCashMovement([FromQuery] CashMovementFilter filter, CancellationToken ct) => service.GetCashMovementAsync(filter, ct);

    /// <summary>أرصدة الحسابات المفضلة.</summary>
    [HttpGet("favorites")]
    public Task<IReadOnlyList<FavoriteAccountRow>> GetFavorites([FromQuery] FavoriteAccountsFilter filter, CancellationToken ct) => service.GetFavoritesAsync(filter, ct);
}
