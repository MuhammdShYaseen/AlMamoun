using AlMamoun.Contracts.DTOs.Reports;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>ضريبة الفواتير والسندات، والهدايا، وكلف الاعتمادات، ومطابقة قيود الفواتير.</summary>
[ApiController, Screen(PermissionSubject.SalesReports)]
[Route("api/bill-reports")]
public sealed class BillReportsController(IBillReportService service) : ControllerBase
{
    /// <summary>ضريبة الفواتير: المدخلات والمخرجات وما يُستحق منها، مع مجاميع حسب أي أبعاد في by.</summary>
    [HttpGet("vat")]
    public Task<VatReport> GetVat([FromQuery] VatFilter filter, CancellationToken ct) => service.GetVatAsync(filter, ct);

    /// <summary>ضريبة السندات.</summary>
    [HttpGet("voucher-tax")]
    public Task<VoucherTaxReport> GetVoucherTax([FromQuery] EntryReportFilter filter, Guid? accountId = null, CancellationToken ct = default) =>
        service.GetVoucherTaxAsync(filter, accountId, ct);

    /// <summary>حركة الهدايا وقيمتها بالكلفة أو بسعر الفاتورة أو بأي سعر.</summary>
    [HttpGet("bonuses")]
    public Task<BonusReport> GetBonuses([FromQuery] BonusFilter filter, CancellationToken ct) => service.GetBonusesAsync(filter, ct);

    /// <summary>كلف الاعتمادات المستندية وتوزيعها على أقلام فواتيرها.</summary>
    [HttpGet("letter-costs")]
    public Task<LetterCostReport> GetLetterCosts([FromQuery] StockReportFilter filter, CancellationToken ct) => service.GetLetterCostsAsync(filter, ct);

    /// <summary>الفواتير المترابطة، مثل المرتجع وفاتورته.</summary>
    [HttpGet("related")]
    public Task<IReadOnlyList<RelatedBillsRow>> GetRelated([FromQuery] RelatedBillsFilter filter, CancellationToken ct) => service.GetRelatedAsync(filter, ct);

    /// <summary>الفواتير التي لا يطابق قيدها أقلامها على حساب المواد أو الكلفة أو الهدايا.</summary>
    [HttpGet("entry-check")]
    public Task<IReadOnlyList<BillEntryCheckRow>> CheckEntries([FromQuery] BillEntryCheckFilter filter, CancellationToken ct) => service.CheckEntriesAsync(filter, ct);
}
