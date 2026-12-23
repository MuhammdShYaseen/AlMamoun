namespace AlMamoun.Domain.Offers;

/// <summary>قيد فترة لعقد العرض. الجدول: SOContractPeriodEntries000</summary>
public class SpecialOfferPeriodEntry : AggregateRoot
{
    public Guid EntryId { get; private set; }  // EntryGUID
    public DateTime FromDate { get; private set; } = NoDate;
    public DateTime ToDate { get; private set; } = NoDate;
    public int Type { get; private set; }
    public Guid BranchId { get; private set; }  // BranchGUID

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        Guid? entryId = null, DateTime? fromDate = null, DateTime? toDate = null, int? type = null,
        Guid? branchId = null)
    {
        EntryId = entryId ?? EntryId;
        FromDate = fromDate ?? FromDate;
        ToDate = toDate ?? ToDate;
        Type = type ?? Type;
        BranchId = branchId ?? BranchId;
    }
}
