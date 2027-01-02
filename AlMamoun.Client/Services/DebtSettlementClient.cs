using AlMamoun.Contracts.DTOs.Payments;

namespace AlMamoun.Client.Services;

internal sealed class DebtSettlementClient(AlMamounConnection api) : IDebtSettlementService
{
    public Task<IReadOnlyList<DebtLineResponse>> GetLinesAsync(DebtLineFilter filter, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<DebtLineResponse>>("api/debt-settlements/lines" + new Query().Add(filter), ct);

    public Task<IReadOnlyList<SettlementResponse>> GetByLineAsync(Guid lineId, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<SettlementResponse>>($"api/debt-settlements/lines/{lineId}", ct);

    public Task<BillPaymentsResponse> GetByBillAsync(Guid billId, CancellationToken ct = default) =>
        api.GetAsync<BillPaymentsResponse>($"api/debt-settlements/bills/{billId}", ct);

    public Task<Guid> CreateAsync(SettlementRequest request, CancellationToken ct = default) =>
        api.PostAsync<Guid>("api/debt-settlements", ct, request);

    public Task<AutoSettlementResult> SettleAutomaticallyAsync(AutoSettlementRequest request, CancellationToken ct = default) =>
        api.PostAsync<AutoSettlementResult>("api/debt-settlements/auto", ct, request);

    public Task DeleteAsync(Guid id, CancellationToken ct = default) => api.DeleteAsync($"api/debt-settlements/{id}", ct);

    public Task<int> DeleteByBillAsync(Guid billId, CancellationToken ct = default) =>
        api.DeleteAsync<int>($"api/debt-settlements/bills/{billId}", ct);

    public Task<int> DeleteByAccountAsync(Guid accountId, bool isDebit, Guid? costCenterId = null, CancellationToken ct = default) =>
        api.DeleteAsync<int>($"api/debt-settlements/accounts/{accountId}" + new Query().Add("isDebit", isDebit).Add("costCenterId", costCenterId), ct);
}
