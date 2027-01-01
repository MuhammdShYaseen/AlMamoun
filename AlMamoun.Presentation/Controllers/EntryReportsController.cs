using AlMamoun.Contracts.DTOs.Reports;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>تقارير مراكز الكلفة والفروع والعملات. الأبعاد تُرسل في by مكررة، مثل by=CostCenter&amp;by=Account.</summary>
[ApiController, Screen(PermissionSubject.AccountReports)]
[Route("api/entry-reports")]
public sealed class EntryReportsController(IEntryReportService service) : ControllerBase
{
    /// <summary>الأرصدة والحركة حسب أي أبعاد: ميزان مراكز الكلفة، وحركة الفروع، والأرصدة بالعملات.</summary>
    [HttpGet("balances")]
    public Task<EntryBalancesReport> GetBalances([FromQuery] EntryBalancesFilter filter, CancellationToken ct) => service.GetBalancesAsync(filter, ct);

    /// <summary>دفتر كل مركز كلفة، أو كل عملة مع by=Currency.</summary>
    [HttpGet("ledger")]
    public Task<IReadOnlyList<EntryLedgerGroup>> GetLedger([FromQuery] EntryLedgerFilter filter, CancellationToken ct) => service.GetLedgerAsync(filter, ct);
}
