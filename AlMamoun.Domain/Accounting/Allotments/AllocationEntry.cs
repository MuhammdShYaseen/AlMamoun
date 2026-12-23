namespace AlMamoun.Domain.Accounting.Allotments;

/// <summary>قيد شهري مولّد من التخصيص. الجدول: AllocationEntries000</summary>
public class AllocationEntry : AggregateRoot
{
    public Guid BondId { get; private set; }  // BondGuid
    public Guid AllocationId { get; private set; }  // AllocationGuid
    public Guid AccountId { get; private set; }  // AccountGuid
    public Guid CounterAccountId { get; private set; }  // CounterAccountGuid
    public DateTime Date { get; private set; } = NoDate;
    public Guid BranchId { get; private set; }  // BranchGuid
    public decimal MonthPortion { get; private set; }
    public int StateFlag { get; private set; }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        Guid? bondId = null, Guid? allocationId = null, Guid? accountId = null, Guid? counterAccountId = null,
        DateTime? date = null, Guid? branchId = null, decimal? monthPortion = null, int? stateFlag = null)
    {
        BondId = bondId ?? BondId;
        AllocationId = allocationId ?? AllocationId;
        AccountId = accountId ?? AccountId;
        CounterAccountId = counterAccountId ?? CounterAccountId;
        Date = date ?? Date;
        BranchId = branchId ?? BranchId;
        MonthPortion = monthPortion ?? MonthPortion;
        StateFlag = stateFlag ?? StateFlag;
    }
}
