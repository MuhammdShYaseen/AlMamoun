using AlMamoun.Contracts.DTOs.Reports;

namespace AlMamoun.Client.Services;

internal sealed class ChequeReportClient(AlMamounConnection api) : IChequeReportService
{
    public Task<ChequePapersReport> GetPapersAsync(ChequePapersFilter filter, CancellationToken ct = default) =>
        api.GetAsync<ChequePapersReport>("api/cheque-reports/papers" + new Query().Add(filter), ct);

    public Task<ChequeDuesReport> GetDuesAsync(ChequeDuesFilter filter, CancellationToken ct = default) =>
        api.GetAsync<ChequeDuesReport>("api/cheque-reports/dues" + new Query().Add(filter), ct);

    public Task<ChequeMovesReport> GetMovesAsync(ChequeMovesFilter filter, CancellationToken ct = default) =>
        api.GetAsync<ChequeMovesReport>("api/cheque-reports/moves" + new Query().Add(filter), ct);

    public Task<PortfolioCheckReport> CheckPortfoliosAsync(DateTime? date = null, CancellationToken ct = default) =>
        api.GetAsync<PortfolioCheckReport>("api/cheque-reports/portfolio-check" + new Query().Add("date", date), ct);

    public Task<IReadOnlyList<AccruedChequesRow>> GetAccruedAsync(AccruedChequesFilter filter, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<AccruedChequesRow>>("api/cheque-reports/accrued" + new Query().Add(filter), ct);
}
