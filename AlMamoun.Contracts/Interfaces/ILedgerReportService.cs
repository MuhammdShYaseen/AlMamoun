using AlMamoun.Contracts.DTOs.Reports;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>التقارير التي تعرض أسطر القيود: دفتر الأستاذ واليومية وحركة الصندوق.</summary>
public interface ILedgerReportService
{
    /// <summary>دفتر الأستاذ لحساب وما تحته، أو لما يجمعه إذا كان تجميعياً.</summary>
    Task<LedgerReport> GetLedgerAsync(Guid accountId, LedgerFilter filter, CancellationToken ct = default);

    /// <summary>اليومية: القيود بأسطرها.</summary>
    Task<JournalReport> GetJournalAsync(JournalFilter filter, CancellationToken ct = default);

    /// <summary>اليومية مجموعة حسب الحساب، المدين والدائن كل في سطر.</summary>
    Task<IReadOnlyList<JournalAccountRow>> GetJournalAccountsAsync(JournalFilter filter, CancellationToken ct = default);

    /// <summary>حركة صندوق في يوم واحد.</summary>
    Task<CashDay> GetCashDayAsync(Guid accountId, DateTime date, Guid? currencyId = null, CancellationToken ct = default);

    /// <summary>أول وآخر رقم وتاريخ، لتعبئة شاشات التقارير.</summary>
    Task<EntryRange> GetEntryRangeAsync(CancellationToken ct = default);

    /// <summary>رصيد زبون فاتورة حتى تاريخها، ليُطبع عليها.</summary>
    /// <param name="currencyId">إذا لم تُرسل فعملة الفاتورة.</param>
    Task<BillAccountBalance> GetBillBalanceAsync(Guid billId, Guid? currencyId = null, CancellationToken ct = default);
}
