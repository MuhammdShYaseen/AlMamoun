using AlMamoun.Contracts.DTOs.Maintenance;
using AlMamoun.Contracts.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>صيانة البيانات.</summary>
[ApiController]
[Route("api/maintenance")]
public sealed class MaintenanceController(IMaintenanceService service) : ControllerBase
{
    /// <summary>فحص الأرصدة: يعرض الحسابات ومراكز الكلفة التي رصيدها لا يطابق القيود، ولا يغيّر شيئاً.</summary>
    [HttpGet("balances")]
    public Task<BalanceCheck> CheckBalances(CancellationToken ct) =>
        service.CheckBalancesAsync(ct);

    /// <summary>إعادة حساب الأرصدة من القيود المرحّلة. يعيد ما صُحّح.</summary>
    [HttpPost("balances/rebuild")]
    public Task<BalanceCheck> RebuildBalances(CancellationToken ct) =>
        service.RebuildBalancesAsync(ct);
}
