using AlMamoun.Contracts.Common;
using AlMamoun.Contracts.DTOs.Messaging;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>سجل الرسائل. المدير يرى الجميع، وغيره يرى عملياته وحدها.</summary>
[ApiController, Screen]
[Route("api/message-logs")]
public sealed class MessageLogsController(IMessageLogService service) : ControllerBase
{
    /// <summary>الإرسال والرد والتحويل والحذف والاستعادة والإنجاز والإفراغ، الأحدث أولاً.</summary>
    [HttpGet]
    public Task<PagedResult<MessageLogRow>> GetList([FromQuery] MessageLogFilter filter, int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        service.GetListAsync(filter, page, pageSize, ct);

    /// <summary>الرسائل المحذوفة التي لم تُفرَّغ بعد.</summary>
    [HttpGet("deletions")]
    public Task<PagedResult<MessageDeletionRow>> GetDeletions(
        DateTime? from = null, DateTime? to = null, Guid? userId = null, int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        service.GetDeletionsAsync(from, to, userId, page, pageSize, ct);

    /// <summary>إفراغ مدة من السجل. لا يمكن التراجع عنه. يعيد عدد ما حُذف.</summary>
    [HttpPost("clear")]
    public Task<int> Clear(MessageLogClearRequest request, CancellationToken ct) => service.ClearAsync(request, ct);
}
