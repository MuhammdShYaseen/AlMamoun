using AlMamoun.Domain.Accounting.JournalEntries;

namespace AlMamoun.Domain.Accounting.Allotments;

/// <summary>حصة شهر من سطر تخصيص، والقيد الذي سجّلها. الجدول: AllocationEntries000</summary>
public class AllocationEntry : AggregateRoot
{
    public Guid JournalEntryId { get; private set; }  // BondGuid
    public Guid AllocationId { get; private set; }  // AllocationGuid
    public Guid CreditAccountId { get; private set; }  // AccountGuid
    public Guid DebitAccountId { get; private set; }  // CounterAccountGuid
    public DateTime Date { get; private set; } = NoDate;
    public Guid BranchId { get; private set; }  // BranchGuid
    public decimal MonthPortion { get; private set; }
    public int StateFlag { get; private set; }

    private AllocationEntry() { }

    public AllocationEntry(Allocation allocation, JournalEntry entry)
    {
        JournalEntryId = entry.Id;
        AllocationId = allocation.Id;
        CreditAccountId = allocation.CreditAccountId;
        DebitAccountId = allocation.DebitAccountId;
        Date = entry.Date;
        BranchId = entry.BranchId;
        MonthPortion = allocation.MonthPortion;
    }
}
