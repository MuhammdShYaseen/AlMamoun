using AlMamoun.Contracts.DTOs.Reports;

namespace AlMamoun.Client.Services;

internal sealed class BillReportClient(AlMamounConnection api) : IBillReportService
{
    public Task<VatReport> GetVatAsync(VatFilter filter, CancellationToken ct = default) =>
        api.GetAsync<VatReport>("api/bill-reports/vat" + new Query().Add(filter), ct);

    public Task<VoucherTaxReport> GetVoucherTaxAsync(EntryReportFilter filter, Guid? accountId = null, CancellationToken ct = default) =>
        api.GetAsync<VoucherTaxReport>("api/bill-reports/voucher-tax" + new Query().Add(filter).Add("accountId", accountId), ct);

    public Task<BonusReport> GetBonusesAsync(BonusFilter filter, CancellationToken ct = default) =>
        api.GetAsync<BonusReport>("api/bill-reports/bonuses" + new Query().Add(filter), ct);

    public Task<LetterCostReport> GetLetterCostsAsync(StockReportFilter filter, CancellationToken ct = default) =>
        api.GetAsync<LetterCostReport>("api/bill-reports/letter-costs" + new Query().Add(filter), ct);

    public Task<IReadOnlyList<RelatedBillsRow>> GetRelatedAsync(RelatedBillsFilter filter, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<RelatedBillsRow>>("api/bill-reports/related" + new Query().Add(filter), ct);

    public Task<IReadOnlyList<BillEntryCheckRow>> CheckEntriesAsync(BillEntryCheckFilter filter, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<BillEntryCheckRow>>("api/bill-reports/entry-check" + new Query().Add(filter), ct);
}
