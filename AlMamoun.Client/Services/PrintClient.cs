using AlMamoun.Contracts.DTOs.Printing;

namespace AlMamoun.Client.Services;

internal sealed class PrintClient(AlMamounConnection api) : IPrintService
{
    public Task<IReadOnlyList<PrintDocument>> GetDocumentsAsync(PrintDocumentFilter filter, CancellationToken ct = default) =>
        api.GetAsync<IReadOnlyList<PrintDocument>>("api/printing/documents" + new Query().Add(filter), ct);

    public Task<int> MarkPrintedAsync(MarkPrintedRequest request, CancellationToken ct = default) =>
        api.PostAsync<int>("api/printing/printed", ct, request);

    public Task<BillPrintData> GetBillAsync(Guid id, CancellationToken ct = default) => api.GetAsync<BillPrintData>($"api/printing/bills/{id}", ct);

    public Task<VoucherPrintData> GetVoucherAsync(Guid id, CancellationToken ct = default) =>
        api.GetAsync<VoucherPrintData>($"api/printing/vouchers/{id}", ct);

    public Task<EntryPrintData> GetEntryAsync(Guid id, CancellationToken ct = default) =>
        api.GetAsync<EntryPrintData>($"api/printing/journal-entries/{id}", ct);

    public Task<ChequePrintData> GetChequeAsync(Guid id, CancellationToken ct = default) =>
        api.GetAsync<ChequePrintData>($"api/printing/cheques/{id}", ct);

    public Task<AmountInWordsResponse> GetAmountInWordsAsync(decimal amount, Guid? currencyId = null, CancellationToken ct = default) =>
        api.GetAsync<AmountInWordsResponse>("api/printing/amount-in-words" + new Query().Add("amount", amount).Add("currencyId", currencyId), ct);

    public Task<LabelsResponse> GetLabelsAsync(LabelRequest request, CancellationToken ct = default) =>
        api.PostAsync<LabelsResponse>("api/printing/labels", ct, request);
}
