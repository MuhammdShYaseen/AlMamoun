using AlMamoun.Contracts.Common;
using AlMamoun.Contracts.DTOs.Security;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>سجل العمليات: من أضاف أو عدّل أو حذف ومتى. يُفعّل بـ operationsAreLogged في options/settings.</summary>
[ApiController, Screen]
[Route("api/user-logs")]
public sealed class UserLogsController(IUserLogService service) : ControllerBase
{
    /// <summary>العمليات، الأحدث أولاً. من له صلاحية سجله وحده يرى عملياته فقط.</summary>
    [HttpGet]
    public Task<PagedResult<UserLogRow>> GetList([FromQuery] UserLogFilter filter, int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        service.GetListAsync(filter, page, pageSize, ct);

    /// <summary>كل ما حدث لمستند أو بطاقة منذ إضافتها، الأقدم أولاً.</summary>
    [HttpGet("records/{recordId:guid}")]
    public Task<IReadOnlyList<UserLogRow>> GetHistory(Guid recordId, CancellationToken ct) => service.GetHistoryAsync(recordId, ct);

    /// <summary>إفراغ ما يحقق الشروط. لا يمكن التراجع عنه، ويُكتب في السجل من أفرغه. يعيد عدد ما حُذف.</summary>
    [HttpPost("clear")]
    public Task<int> Clear(UserLogClearRequest request, CancellationToken ct) => service.ClearAsync(request, ct);
}
