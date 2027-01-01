using AlMamoun.Contracts.DTOs.Printing;
using AlMamoun.Kernel.Enums;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>بيانات الطباعة: المستند بأسمائه وعملته ومبلغه كتابةً، واللصاقات، وعلامة «طُبع».</summary>
public interface IPrintService
{
    /// <summary>المستندات التي تُطبع معاً: بالأرقام أو بالتواريخ.</summary>
    Task<IReadOnlyList<PrintDocument>> GetDocumentsAsync(PrintDocumentFilter filter, CancellationToken ct = default);

    /// <summary>علامة «طُبع». تعيد عدد ما عُلّم.</summary>
    Task<int> MarkPrintedAsync(MarkPrintedRequest request, CancellationToken ct = default);

    /// <summary>فاتورة أو طلبية كما تُطبع.</summary>
    Task<BillPrintData> GetBillAsync(Guid id, CancellationToken ct = default);

    /// <summary>سند كما يُطبع.</summary>
    Task<VoucherPrintData> GetVoucherAsync(Guid id, CancellationToken ct = default);

    /// <summary>قيد كما يُطبع.</summary>
    Task<EntryPrintData> GetEntryAsync(Guid id, CancellationToken ct = default);

    /// <summary>ورقة مالية كما تُطبع.</summary>
    Task<ChequePrintData> GetChequeAsync(Guid id, CancellationToken ct = default);

    /// <summary>مبلغ كتابةً بلغة الواجهة. دون عملة: بالعملة الأساسية.</summary>
    Task<AmountInWordsResponse> GetAmountInWordsAsync(decimal amount, Guid? currencyId = null, CancellationToken ct = default);

    /// <summary>اللصاقات وعددها لمادة أو مجموعة أو زبائن أو فاتورة.</summary>
    Task<LabelsResponse> GetLabelsAsync(LabelRequest request, CancellationToken ct = default);
}
