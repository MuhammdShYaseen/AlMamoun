using AlMamoun.Contracts.DTOs.Reports;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>مطابقة حسابات المخزون مع قيمة البضاعة، في الجرد المستمر.</summary>
[ApiController, Screen(PermissionSubject.Maintenance)]
[Route("api/stock-account-check")]
public sealed class StockAccountCheckController(IStockAccountCheckService service) : ControllerBase
{
    /// <summary>أول يوم اختلف فيه رصيد الحسابات عن قيمة البضاعة، وما تحرك فيه.</summary>
    [HttpGet]
    public Task<StockAccountCheck> Check([FromQuery] StockAccountCheckFilter filter, CancellationToken ct) => service.CheckAsync(filter, ct);
}
