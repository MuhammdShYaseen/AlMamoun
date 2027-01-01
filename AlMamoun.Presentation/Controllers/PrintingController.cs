using AlMamoun.Contracts.DTOs.Printing;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>بيانات الطباعة: المستند بأسمائه وعملته ومبلغه كتابةً، واللصاقات، وعلامة «طُبع».</summary>
[ApiController, Screen]
[Route("api/printing")]
public sealed class PrintingController(IPrintService service) : ControllerBase
{
    /// <summary>المستندات التي تُطبع معاً: بالأرقام أو بالتواريخ.</summary>
    [HttpGet("documents")]
    public Task<IReadOnlyList<PrintDocument>> GetDocuments([FromQuery] PrintDocumentFilter filter, CancellationToken ct) =>
        service.GetDocumentsAsync(filter, ct);

    /// <summary>علامة «طُبع». تعيد عدد ما عُلّم.</summary>
    [HttpPost("printed")]
    public Task<int> MarkPrinted(MarkPrintedRequest request, CancellationToken ct) =>
        service.MarkPrintedAsync(request, ct);

    /// <summary>فاتورة أو طلبية كما تُطبع.</summary>
    [HttpGet("bills/{id:guid}")]
    public Task<BillPrintData> GetBill(Guid id, CancellationToken ct) =>
        service.GetBillAsync(id, ct);

    /// <summary>سند كما يُطبع.</summary>
    [HttpGet("vouchers/{id:guid}")]
    public Task<VoucherPrintData> GetVoucher(Guid id, CancellationToken ct) =>
        service.GetVoucherAsync(id, ct);

    /// <summary>قيد كما يُطبع.</summary>
    [HttpGet("journal-entries/{id:guid}")]
    public Task<EntryPrintData> GetEntry(Guid id, CancellationToken ct) =>
        service.GetEntryAsync(id, ct);

    /// <summary>ورقة مالية كما تُطبع.</summary>
    [HttpGet("cheques/{id:guid}")]
    public Task<ChequePrintData> GetCheque(Guid id, CancellationToken ct) =>
        service.GetChequeAsync(id, ct);

    /// <summary>مبلغ كتابةً بلغة الواجهة. دون عملة: بالعملة الأساسية.</summary>
    [HttpGet("amount-in-words")]
    public Task<AmountInWordsResponse> GetAmountInWords(decimal amount, Guid? currencyId, CancellationToken ct) =>
        service.GetAmountInWordsAsync(amount, currencyId, ct);

    /// <summary>اللصاقات وعددها لمادة أو مجموعة أو زبائن أو فاتورة.</summary>
    [HttpPost("labels"), Screen(PermissionSubject.LabelPrinting, PermissionOperation.Browse)]
    public Task<LabelsResponse> GetLabels(LabelRequest request, CancellationToken ct) =>
        service.GetLabelsAsync(request, ct);
}
