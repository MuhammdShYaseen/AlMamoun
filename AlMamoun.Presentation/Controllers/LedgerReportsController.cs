using AlMamoun.Contracts.DTOs.Reports;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>تقارير أسطر القيود. ما لم تُرسل عملة فالأرقام بالعملة الأساسية، وما لم يُطلب غيره فمن القيود المرحّلة.</summary>
[ApiController, Screen(PermissionSubject.AccountReports)]
[Route("api/account-reports")]
public sealed class LedgerReportsController(ILedgerReportService service) : ControllerBase
{
    /// <summary>دفتر الأستاذ لحساب وما تحته.</summary>
    [HttpGet("ledger/{accountId:guid}")]
    public Task<LedgerReport> GetLedger(Guid accountId, [FromQuery] LedgerFilter filter, CancellationToken ct) => service.GetLedgerAsync(accountId, filter, ct);

    /// <summary>اليومية: القيود بأسطرها.</summary>
    [HttpGet("journal")]
    public Task<JournalReport> GetJournal([FromQuery] JournalFilter filter, CancellationToken ct) => service.GetJournalAsync(filter, ct);

    /// <summary>اليومية مجموعة حسب الحساب.</summary>
    [HttpGet("journal/accounts")]
    public Task<IReadOnlyList<JournalAccountRow>> GetJournalAccounts([FromQuery] JournalFilter filter, CancellationToken ct) => service.GetJournalAccountsAsync(filter, ct);

    /// <summary>حركة صندوق في يوم واحد، بقيوده كاملة.</summary>
    [HttpGet("cash-day/{accountId:guid}")]
    public Task<CashDay> GetCashDay(Guid accountId, DateTime date, Guid? currencyId = null, CancellationToken ct = default) =>
        service.GetCashDayAsync(accountId, date, currencyId, ct);

    /// <summary>أول وآخر رقم وتاريخ في القيود.</summary>
    [HttpGet("entry-range"), Screen]
    public Task<EntryRange> GetEntryRange(CancellationToken ct) => service.GetEntryRangeAsync(ct);

    /// <summary>رصيد زبون فاتورة حتى تاريخها.</summary>
    [HttpGet("bill-balance/{billId:guid}"), Screen]
    public Task<BillAccountBalance> GetBillBalance(Guid billId, Guid? currencyId = null, CancellationToken ct = default) => service.GetBillBalanceAsync(billId, currencyId, ct);
}
