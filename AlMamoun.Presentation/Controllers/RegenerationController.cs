using AlMamoun.Contracts.DTOs.Maintenance;
using AlMamoun.Contracts.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>إعادة ترحيل الفواتير وتوليد القيود. خذ نسخة احتياطية قبلها.</summary>
[ApiController]
[Route("api/regeneration")]
public sealed class RegenerationController(IRegenerationService service) : ControllerBase
{
    /// <summary>ما يخالف الفواتير في كميات المواد وأسعارها، دون تغييره.</summary>
    [HttpGet("stock")]
    public Task<StockRebuildResult> CheckStock(bool resetsUnmovedPrices, CancellationToken ct) => service.CheckStockAsync(resetsUnmovedPrices, ct);

    /// <summary>إعادة حساب الكميات والوسطي وآخر الأسعار والأرباح من أول فاتورة.</summary>
    [HttpPost("stock")]
    public Task<StockRebuildResult> RebuildStock(bool resetsUnmovedPrices, CancellationToken ct) => service.RebuildStockAsync(resetsUnmovedPrices, ct);

    /// <summary>إعادة توليد قيود الفواتير.</summary>
    [HttpPost("bill-entries")]
    public Task<RegenerationResult> RegenerateBillEntries(DocumentSelection request, CancellationToken ct) => service.RegenerateBillEntriesAsync(request, ct);

    /// <summary>إعادة توليد قيود السندات.</summary>
    [HttpPost("voucher-entries")]
    public Task<RegenerationResult> RegenerateVoucherEntries(DocumentSelection request, CancellationToken ct) => service.RegenerateVoucherEntriesAsync(request, ct);

    /// <summary>إعادة توليد قيود إصدار الأوراق المالية.</summary>
    [HttpPost("cheque-entries")]
    public Task<RegenerationResult> RegenerateChequeEntries(DocumentSelection request, CancellationToken ct) => service.RegenerateChequeEntriesAsync(request, ct);

    /// <summary>إعادة تسعير الفواتير.</summary>
    [HttpPost("bill-prices")]
    public Task<BillRepricingResult> RepriceBills(BillRepricingRequest request, CancellationToken ct) => service.RepriceBillsAsync(request, ct);
}
