using AlMamoun.Contracts.DTOs.Reports;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>علامات المراجعة على أسطر التقارير. تظهر في التقرير نفسه، ويُصفّى بها بـ IsChecked.</summary>
public interface IReportCheckService
{
    /// <summary>العلامات، الأحدث أولاً.</summary>
    Task<IReadOnlyList<ReportCheckResponse>> GetListAsync(ReportCheckFilter filter, CancellationToken ct = default);

    /// <summary>يضع العلامة على كل الأسطر المرسلة أو يزيلها.</summary>
    Task SetAsync(ReportCheckRequest request, CancellationToken ct = default);
}
