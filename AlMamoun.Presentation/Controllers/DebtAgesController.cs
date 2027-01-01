using AlMamoun.Contracts.DTOs.Accounts;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>أعمار الديون.</summary>
[ApiController, Screen(PermissionSubject.CustomerReports)]
[Route("api/debt-ages")]
public sealed class DebtAgesController(IDebtAgeService service) : ControllerBase
{
    /// <summary>الحسابات التي عليها ديون لم تُسدَّد، ورصيد كل منها موزعاً على الفترات.</summary>
    [HttpGet]
    public Task<IReadOnlyList<DebtAgeRow>> Get([FromQuery] DebtAgeFilter filter, CancellationToken ct) =>
        service.GetAsync(filter, ct);
}
