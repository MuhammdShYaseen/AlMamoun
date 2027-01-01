using AlMamoun.Contracts.DTOs.Reports;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>تقارير الزبائن. مبيعات كل زبون وحركته حسب الأنماط والأشهر والمدن من stock-reports/movement، وأرباحه من sales-reports/profits.</summary>
[ApiController, Screen(PermissionSubject.CustomerReports)]
[Route("api/customer-reports")]
public sealed class CustomerReportsController(ICustomerReportService service) : ControllerBase
{
    /// <summary>أرصدة الزبائن مع السقف وآخر الحركات.</summary>
    [HttpGet("balances")]
    public Task<CustomerBalancesReport> GetBalances([FromQuery] CustomerBalancesFilter filter, CancellationToken ct) => service.GetBalancesAsync(filter, ct);

    /// <summary>نسب التحصيل، أو نسب السداد مع isReceivable=false.</summary>
    [HttpGet("collection-rates")]
    public Task<CollectionReport> GetCollectionRates([FromQuery] CollectionRatesFilter filter, CancellationToken ct) => service.GetCollectionRatesAsync(filter, ct);

    /// <summary>الزبائن الذين لم يتحركوا في المدة.</summary>
    [HttpGet("idle")]
    public Task<IReadOnlyList<IdleCustomerRow>> GetIdle([FromQuery] IdleCustomersFilter filter, CancellationToken ct) => service.GetIdleAsync(filter, ct);

    /// <summary>الزبائن الجدد: أول حركة لهم في المدة.</summary>
    [HttpGet("new")]
    public Task<IReadOnlyList<NewCustomerRow>> GetNew([FromQuery] NewCustomersFilter filter, CancellationToken ct) => service.GetNewAsync(filter, ct);

    /// <summary>حركة الزبائن حسب السندات والأوراق والقيود اليدوية.</summary>
    [HttpGet("activity")]
    public Task<CustomerActivityReport> GetActivity([FromQuery] CustomerActivityFilter filter, CancellationToken ct) => service.GetActivityAsync(filter, ct);

    /// <summary>ملخص الاستحقاق في كل فترة.</summary>
    [HttpGet("dues")]
    public Task<CustomerDuesReport> GetDues([FromQuery] CustomerDuesFilter filter, CancellationToken ct) => service.GetDuesAsync(filter, ct);
}
