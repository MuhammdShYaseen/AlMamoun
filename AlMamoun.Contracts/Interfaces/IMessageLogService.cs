using AlMamoun.Contracts.DTOs.Messaging;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>سجل الرسائل. المدير يرى الجميع، وغيره يرى عملياته وحدها.</summary>
public interface IMessageLogService
{
    Task<PagedResult<MessageLogRow>> GetListAsync(MessageLogFilter filter, int page = 1, int pageSize = 100, CancellationToken ct = default);

    /// <summary>ما في محذوفات المستخدمين الآن: العنوان والوقت، لا النص.</summary>
    Task<PagedResult<MessageDeletionRow>> GetDeletionsAsync(
        DateTime? from = null, DateTime? to = null, Guid? userId = null, int page = 1, int pageSize = 100, CancellationToken ct = default);

    /// <summary>يحذف ما في المدة ويعيد عدده. لا يمكن التراجع عنه، ويُكتب في السجل.</summary>
    Task<int> ClearAsync(MessageLogClearRequest request, CancellationToken ct = default);
}
