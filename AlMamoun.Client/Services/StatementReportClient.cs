using AlMamoun.Contracts.DTOs.Reports;

namespace AlMamoun.Client.Services;

internal sealed class StatementReportClient(AlMamounConnection api) : IStatementReportService
{
    public Task<StatementReport> GetIncomeAsync(StatementFilter filter, CancellationToken ct = default) =>
        api.GetAsync<StatementReport>("api/statement-reports/income" + new Query().Add(filter), ct);

    public Task<StatementReport> GetPositionAsync(StatementFilter filter, bool withEquity = false, CancellationToken ct = default) =>
        api.GetAsync<StatementReport>("api/statement-reports/position" + new Query().Add(filter).Add("withEquity", withEquity), ct);

    public Task<StatementReport> GetEquityAsync(StatementFilter filter, CancellationToken ct = default) =>
        api.GetAsync<StatementReport>("api/statement-reports/equity" + new Query().Add(filter), ct);

    public Task<StatementReport> GetCashFlowAsync(StatementFilter filter, CancellationToken ct = default) =>
        api.GetAsync<StatementReport>("api/statement-reports/cash-flow" + new Query().Add(filter), ct);

    public Task<IReadOnlyList<SectionBalanceRow>> GetSectionsAsync(StatementFilter filter, Guid? finalAccountId = null, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<SectionBalanceRow>>("api/statement-reports/sections" + new Query().Add(filter).Add("finalAccountId", finalAccountId), ct);
}
