using AlMamoun.Contracts.DTOs.Reports;

namespace AlMamoun.Client.Services;

internal sealed class LedgerReportClient(AlMamounConnection api) : ILedgerReportService
{
    public Task<LedgerReport> GetLedgerAsync(Guid accountId, LedgerFilter filter, CancellationToken ct = default) =>
        api.GetAsync<LedgerReport>($"api/account-reports/ledger/{accountId}" + new Query().Add(filter), ct);

    public Task<JournalReport> GetJournalAsync(JournalFilter filter, CancellationToken ct = default) =>
        api.GetAsync<JournalReport>("api/account-reports/journal" + new Query().Add(filter), ct);

    public Task<IReadOnlyList<JournalAccountRow>> GetJournalAccountsAsync(JournalFilter filter, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<JournalAccountRow>>("api/account-reports/journal/accounts" + new Query().Add(filter), ct);

    public Task<CashDay> GetCashDayAsync(Guid accountId, DateTime date, Guid? currencyId = null, CancellationToken ct = default) =>
        api.GetAsync<CashDay>($"api/account-reports/cash-day/{accountId}" + new Query().Add("date", date).Add("currencyId", currencyId), ct);

    public Task<EntryRange> GetEntryRangeAsync(CancellationToken ct = default) => api.GetAsync<EntryRange>("api/account-reports/entry-range", ct);

    public Task<BillAccountBalance> GetBillBalanceAsync(Guid billId, Guid? currencyId = null, CancellationToken ct = default) =>
        api.GetAsync<BillAccountBalance>($"api/account-reports/bill-balance/{billId}" + new Query().Add("currencyId", currencyId), ct);
}
