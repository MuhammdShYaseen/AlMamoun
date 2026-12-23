namespace AlMamoun.Domain.Accounting.Allotments;

/// <summary>سطر تخصيص لحساب. الجدول: Allocations000</summary>
public class Allocation : AggregateRoot
{
    public Guid AllotmentId { get; private set; }  // AllotmentGuid
    public Guid AccountId { get; private set; }  // AccountGuid
    public decimal Total { get; private set; }
    public Guid CounterAccountId { get; private set; }  // CounterAccountGuid
    public int PaymentsCount { get; private set; }
    public decimal MonthPortion { get; private set; }
    public DateTime FromMonth { get; private set; } = NoDate;
    public DateTime ToMonth { get; private set; } = NoDate;
    public Guid BranchId { get; private set; }  // BranchGuid
    public string BranchName { get; private set; } = string.Empty;
    public int EntryGenerated { get; private set; }  // EntryGenrated
    public long BranchMask { get; private set; }
    public int RowState { get; private set; }
    public int AllocNumber { get; private set; }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        Guid? allotmentId = null, Guid? accountId = null, decimal? total = null, Guid? counterAccountId = null,
        int? paymentsCount = null, decimal? monthPortion = null, DateTime? fromMonth = null, DateTime? toMonth = null,
        Guid? branchId = null, string? branchName = null, int? entryGenerated = null, long? branchMask = null,
        int? rowState = null, int? allocNumber = null)
    {
        AllotmentId = allotmentId ?? AllotmentId;
        AccountId = accountId ?? AccountId;
        Total = total ?? Total;
        CounterAccountId = counterAccountId ?? CounterAccountId;
        PaymentsCount = paymentsCount ?? PaymentsCount;
        MonthPortion = monthPortion ?? MonthPortion;
        FromMonth = fromMonth ?? FromMonth;
        ToMonth = toMonth ?? ToMonth;
        BranchId = branchId ?? BranchId;
        BranchName = Limit(branchName, BranchName, 250);
        EntryGenerated = entryGenerated ?? EntryGenerated;
        BranchMask = branchMask ?? BranchMask;
        RowState = rowState ?? RowState;
        AllocNumber = allocNumber ?? AllocNumber;
    }
}
