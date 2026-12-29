using AlMamoun.Contracts.DTOs.Reports;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>القوائم المالية الأربع، من تصنيف الحسابات في بطاقاتها.</summary>
public interface IStatementReportService
{
    /// <summary>قائمة الدخل عن مدة.</summary>
    Task<StatementReport> GetIncomeAsync(StatementFilter filter, CancellationToken ct = default);

    /// <summary>المركز المالي في آخر المدة. From لا أثر لها، لأن الأرصدة تتراكم من أول الملف.</summary>
    /// <param name="withEquity">يفصّل حقوق الملكية.</param>
    Task<StatementReport> GetPositionAsync(StatementFilter filter, bool withEquity = false, CancellationToken ct = default);

    /// <summary>حقوق الملكية في آخر المدة. From لا أثر لها.</summary>
    Task<StatementReport> GetEquityAsync(StatementFilter filter, CancellationToken ct = default);

    /// <summary>التدفقات النقدية عن مدة، بالطريقة غير المباشرة. From مطلوبة.</summary>
    Task<StatementReport> GetCashFlowAsync(StatementFilter filter, CancellationToken ct = default);

    /// <summary>أرصدة بنود القوائم المالية.</summary>
    /// <param name="finalAccountId">حسابات هذا الختامي وحدها.</param>
    Task<IReadOnlyList<SectionBalanceRow>> GetSectionsAsync(StatementFilter filter, Guid? finalAccountId = null, CancellationToken ct = default);
}
