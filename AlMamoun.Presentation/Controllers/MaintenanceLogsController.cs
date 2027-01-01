using System.ComponentModel.DataAnnotations;
using AlMamoun.Contracts.Common;
using AlMamoun.Contracts.DTOs.Maintenance;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>سجل عمليات الصيانة.</summary>
[ApiController, Screen(PermissionSubject.Maintenance)]
[Route("api/maintenance-logs")]
public sealed class MaintenanceLogsController(IMaintenanceLogService service) : ControllerBase
{
    /// <summary>العمليات، الأحدث أولاً.</summary>
    [HttpGet]
    public Task<PagedResult<MaintenanceLogSummary>> GetList([FromQuery] MaintenanceLogFilter filter, int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        service.GetListAsync(filter, page, pageSize, ct);

    /// <summary>عملية وما غيّرته.</summary>
    [HttpGet("{id:guid}")]
    public Task<MaintenanceLogDetails> Get(Guid id, CancellationToken ct) => service.GetAsync(id, ct);

    /// <summary>حذف ما بدأ قبل يوم محدد. يعيد عدد العمليات المحذوفة. لا يمكن التراجع عنه.</summary>
    [HttpDelete]
    public Task<int> Delete([Required] DateTime? before, CancellationToken ct) => service.DeleteAsync(before!.Value, ct);
}
