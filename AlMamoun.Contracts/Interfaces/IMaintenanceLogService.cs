using AlMamoun.Contracts.DTOs.Maintenance;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>سجل عمليات الصيانة: من نفّذها ومتى، وما غيّرته.</summary>
public interface IMaintenanceLogService
{
    /// <summary>الأحدث أولاً.</summary>
    Task<PagedResult<MaintenanceLogSummary>> GetListAsync(MaintenanceLogFilter? filter = null, int page = 1, int pageSize = 100, CancellationToken ct = default);

    Task<MaintenanceLogDetails> GetAsync(Guid id, CancellationToken ct = default);

    /// <summary>يحذف ما بدأ قبل هذا اليوم، ويسجّل عملية الحذف نفسها. لا يمكن التراجع عنه.</summary>
    /// <returns>عدد العمليات المحذوفة.</returns>
    Task<int> DeleteAsync(DateTime before, CancellationToken ct = default);
}
