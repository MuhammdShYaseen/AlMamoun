using AlMamoun.Contracts.Common;
using AlMamoun.Contracts.DTOs.Messaging;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>المراسلات بين المستخدمين. مفتوحة لكل من سجّل الدخول، ولا يرى أحد رسائل غيره.</summary>
[ApiController, Screen]
[Route("api/messages")]
public sealed class MessagesController(IMessageService service) : ControllerBase
{
    /// <summary>من يمكن الإرسال إليهم.</summary>
    [HttpGet("users")]
    public Task<IReadOnlyList<MessageUser>> GetUsers(CancellationToken ct) => service.GetUsersAsync(ct);

    /// <summary>الوارد، حسب إعداد العرض المحفوظ. مع useView=false كل الوارد، الأحدث أولاً.</summary>
    [HttpGet("inbox")]
    public Task<PagedResult<MessageRow>> GetInbox(bool useView = true, int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        service.GetInboxAsync(useView, page, pageSize, ct);

    [HttpGet("deleted")]
    public Task<PagedResult<MessageRow>> GetDeleted(int page = 1, int pageSize = 100, CancellationToken ct = default) => service.GetDeletedAsync(page, pageSize, ct);

    /// <summary>الصادر، ومن قرأ كل رسالة أو أنجز مهمتها.</summary>
    [HttpGet("sent")]
    public Task<PagedResult<SentMessageRow>> GetSent(int page = 1, int pageSize = 100, CancellationToken ct = default) => service.GetSentAsync(page, pageSize, ct);

    /// <summary>عدد ما لم يُقرأ، للتنبيه.</summary>
    [HttpGet("unread-count")]
    public Task<int> GetUnreadCount(CancellationToken ct) => service.GetUnreadCountAsync(ct);

    /// <summary>رسالة واردة بنصها. لا تصير مقروءة إلا بـ PUT.</summary>
    [HttpGet("{id:guid}")]
    public Task<MessageDetails> Get(Guid id, CancellationToken ct) => service.GetAsync(id, ct);

    [HttpPost]
    public Task<Guid> Send(MessageSendRequest request, CancellationToken ct) => service.SendAsync(request, ct);

    /// <summary>رد على المرسل، أو على الجميع مع toAll.</summary>
    [HttpPost("{id:guid}/reply")]
    public Task<Guid> Reply(Guid id, MessageReplyRequest request, CancellationToken ct) => service.ReplyAsync(id, request, ct);

    [HttpPost("{id:guid}/forward")]
    public Task<Guid> Forward(Guid id, MessageForwardRequest request, CancellationToken ct) => service.ForwardAsync(id, request, ct);

    /// <summary>مقروءة أو لا، وعلامة المتلقي، وإنجاز المهمة.</summary>
    [HttpPut("{id:guid}")]
    public Task Update(Guid id, MessageUpdateRequest request, CancellationToken ct) => service.UpdateAsync(id, request, ct);

    /// <summary>علامة المرسل على رسالة من الصادر.</summary>
    [HttpPut("sent/{id:guid}/flag")]
    public Task SetSentFlag(Guid id, int flag, CancellationToken ct) => service.SetSentFlagAsync(id, flag, ct);

    /// <summary>إلى المحذوفات.</summary>
    [HttpDelete("{id:guid}")]
    public Task Delete(Guid id, CancellationToken ct) => service.DeleteAsync(id, ct);

    [HttpPost("{id:guid}/restore")]
    public Task Restore(Guid id, CancellationToken ct) => service.RestoreAsync(id, ct);

    /// <summary>حذف المحذوفات نهائياً. يعيد عددها.</summary>
    [HttpDelete("deleted")]
    public Task<int> EmptyDeleted(CancellationToken ct) => service.EmptyDeletedAsync(ct);

    /// <summary>إعداد عرض الوارد: ما يظهر منه وترتيبه.</summary>
    [HttpGet("view")]
    public Task<MessageViewSettings> GetView(CancellationToken ct) => service.GetViewAsync(ct);

    [HttpPut("view")]
    public Task SetView(MessageViewSettings settings, CancellationToken ct) => service.SetViewAsync(settings, ct);

    /// <summary>رسائل الصيغة القديمة، إن جاءت مع نسخة احتياطية. للقراءة وحدها.</summary>
    [HttpGet("old")]
    public Task<PagedResult<OldMessageRow>> GetOld(
        bool? isRead = null, int? priority = null, int? type = null, int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        service.GetOldAsync(isRead, priority, type, page, pageSize, ct);
}
