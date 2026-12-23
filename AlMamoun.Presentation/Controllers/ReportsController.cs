using AlMamoun.Contracts.DTOs.Reports;
using AlMamoun.Contracts.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>التقارير. الأرقام بالعملة الأساسية.</summary>
[ApiController]
[Route("api/reports")]
public sealed class ReportsController(IReportService service) : ControllerBase
{
    /// <summary>ميزان المراجعة.</summary>
    [HttpGet("trial-balance")]
    public Task<TrialBalance> GetTrialBalance(DateTime? from = null, DateTime? to = null, CancellationToken ct = default) =>
        service.GetTrialBalanceAsync(from, to, ct);

    /// <summary>كشف حساب، ويشمل أبناءه إن وجدوا.</summary>
    [HttpGet("account-statement/{accountId:guid}")]
    public Task<AccountStatement> GetAccountStatement(Guid accountId, DateTime? from = null, DateTime? to = null, CancellationToken ct = default) =>
        service.GetAccountStatementAsync(accountId, from, to, ct);

    /// <summary>رصيد المواد في المستودعات.</summary>
    [HttpGet("stock")]
    public Task<IReadOnlyList<StockRow>> GetStock(Guid? storeId = null, Guid? materialId = null, CancellationToken ct = default) =>
        service.GetStockAsync(storeId, materialId, ct);
}
