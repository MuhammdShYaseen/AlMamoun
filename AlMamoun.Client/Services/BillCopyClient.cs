using AlMamoun.Contracts.DTOs.Bills;

namespace AlMamoun.Client.Services;

internal sealed class BillCopyClient(AlMamounConnection api) : IBillCopyService
{
    public Task<IReadOnlyList<SelectedBill>> FindAsync(BillSelection selection, CancellationToken ct = default) =>
        api.PostAsync<IReadOnlyList<SelectedBill>>("api/bill-copies/find", ct, selection);

    public Task<BillCopyResult> CopyAsync(BillCopyRequest request, CancellationToken ct = default) =>
        api.PostAsync<BillCopyResult>("api/bill-copies", ct, request);

    public Task<BillCopyResult> CollectAsync(BillCollectRequest request, CancellationToken ct = default) =>
        api.PostAsync<BillCopyResult>("api/bill-copies/collect", ct, request);

    public Task<SaveResult> GenerateAsync(Guid billId, GenerateBillRequest request, CancellationToken ct = default) =>
        api.PostAsync<SaveResult>($"api/bill-copies/from/{billId}", ct, request);
}
