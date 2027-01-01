using AlMamoun.Contracts.DTOs.Messaging;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>المراسلات بين المستخدمين. كل مستخدم يرى رسائله وحدها، ولو كان مديراً.</summary>
public interface IMessageService
{
    /// <summary>من يمكن الإرسال إليهم.</summary>
    Task<IReadOnlyList<MessageUser>> GetUsersAsync(CancellationToken ct = default);

    /// <param name="useView">يطبّق إعداد العرض المحفوظ للمستخدم.</param>
    Task<PagedResult<MessageRow>> GetInboxAsync(bool useView = true, int page = 1, int pageSize = 100, CancellationToken ct = default);

    Task<PagedResult<MessageRow>> GetDeletedAsync(int page = 1, int pageSize = 100, CancellationToken ct = default);
    Task<PagedResult<SentMessageRow>> GetSentAsync(int page = 1, int pageSize = 100, CancellationToken ct = default);

    /// <summary>القراءة لا تغيّر الحالة: تُعلَّم مقروءة بـ UpdateAsync.</summary>
    Task<MessageDetails> GetAsync(Guid id, CancellationToken ct = default);

    Task<int> GetUnreadCountAsync(CancellationToken ct = default);

    Task<Guid> SendAsync(MessageSendRequest request, CancellationToken ct = default);
    Task<Guid> ReplyAsync(Guid id, MessageReplyRequest request, CancellationToken ct = default);
    Task<Guid> ForwardAsync(Guid id, MessageForwardRequest request, CancellationToken ct = default);
    Task UpdateAsync(Guid id, MessageUpdateRequest request, CancellationToken ct = default);

    /// <summary>علامة المرسل على رسالة أرسلها.</summary>
    Task SetSentFlagAsync(Guid id, int flag, CancellationToken ct = default);

    /// <summary>إلى المحذوفات.</summary>
    Task DeleteAsync(Guid id, CancellationToken ct = default);
    Task RestoreAsync(Guid id, CancellationToken ct = default);

    /// <summary>يحذف محذوفات المستخدم نهائياً ويعيد عددها.</summary>
    Task<int> EmptyDeletedAsync(CancellationToken ct = default);

    Task<MessageViewSettings> GetViewAsync(CancellationToken ct = default);
    Task SetViewAsync(MessageViewSettings settings, CancellationToken ct = default);

    /// <summary>رسائل الصيغة القديمة التي قد تأتي مع نسخة احتياطية.</summary>
    Task<PagedResult<OldMessageRow>> GetOldAsync(bool? isRead = null, int? priority = null, int? type = null, int page = 1, int pageSize = 100, CancellationToken ct = default);
}
