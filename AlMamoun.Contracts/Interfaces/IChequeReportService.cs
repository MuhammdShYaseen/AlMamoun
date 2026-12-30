using AlMamoun.Contracts.DTOs.Reports;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>تقارير الأوراق المالية. سجل ورقة واحدة ودفعاتها في IChequeService.GetAsync.</summary>
public interface IChequeReportService
{
    /// <summary>الأوراق وما قُبض منها وما بقي وما أُعيد، ومجاميعها حسب أي حقل.</summary>
    Task<ChequePapersReport> GetPapersAsync(ChequePapersFilter filter, CancellationToken ct = default);

    /// <summary>ما يستحق في كل فترة لنا وعلينا، والرصيد المتراكم.</summary>
    Task<ChequeDuesReport> GetDuesAsync(ChequeDuesFilter filter, CancellationToken ct = default);

    /// <summary>عمليات الأوراق في مدة بحساباتها وقيودها وفروق صرفها.</summary>
    Task<ChequeMovesReport> GetMovesAsync(ChequeMovesFilter filter, CancellationToken ct = default);

    /// <summary>ما في حسابات المحافظ من أوراق حتى يوم مقابل أرصدتها.</summary>
    /// <param name="date">إذا لم يُرسل فاليوم.</param>
    Task<PortfolioCheckReport> CheckPortfoliosAsync(DateTime? date = null, CancellationToken ct = default);

    /// <summary>الأوراق المستحقة والقريبة الاستحقاق، للتنبيه.</summary>
    Task<IReadOnlyList<AccruedChequesRow>> GetAccruedAsync(AccruedChequesFilter filter, CancellationToken ct = default);
}
