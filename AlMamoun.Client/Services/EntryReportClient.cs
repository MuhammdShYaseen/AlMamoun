using AlMamoun.Contracts.DTOs.Reports;

namespace AlMamoun.Client.Services;

internal sealed class EntryReportClient(AlMamounConnection api) : IEntryReportService
{
    public Task<EntryBalancesReport> GetBalancesAsync(EntryBalancesFilter filter, CancellationToken ct = default) =>
        api.GetAsync<EntryBalancesReport>("api/entry-reports/balances" + new Query().Add(filter), ct);

    public Task<IReadOnlyList<EntryLedgerGroup>> GetLedgerAsync(EntryLedgerFilter filter, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<EntryLedgerGroup>>("api/entry-reports/ledger" + new Query().Add(filter), ct);
}
