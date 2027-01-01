using AlMamoun.Contracts.DTOs.Security;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>سجل العمليات: من أضاف أو عدّل أو حذف ومتى. يُفعّل من إعدادات الملف.</summary>
public interface IUserLogService
{
    Task<PagedResult<UserLogRow>> GetListAsync(UserLogFilter filter, int page = 1, int pageSize = 100, CancellationToken ct = default);

    /// <summary>كل ما حدث لمستند أو بطاقة منذ إضافتها، ومعه متى أُوقف التسجيل أو أُفرغ.</summary>
    Task<IReadOnlyList<UserLogRow>> GetHistoryAsync(Guid recordId, CancellationToken ct = default);

    /// <summary>يحذف ما يحقق الشروط ويعيد عدده. لا يمكن التراجع عنه، ويُكتب في السجل.</summary>
    Task<int> ClearAsync(UserLogClearRequest request, CancellationToken ct = default);

    /// <summary>يسجّل عملية نجحت في شاشة. ما لا يغيّر شيئاً لا يُسجّل.</summary>
    Task RecordScreenAsync(PermissionSubject screen, PermissionOperation operation, Guid recordId, string path, CancellationToken ct = default);
}
