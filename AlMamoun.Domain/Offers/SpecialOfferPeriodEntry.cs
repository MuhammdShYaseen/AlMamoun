namespace AlMamoun.Domain.Offers;

/// <summary>فترة احتُسب فيها الحسم المشروط للعقود، وقيدها. الجدول: SOContractPeriodEntries000</summary>
public class SpecialOfferPeriodEntry : AggregateRoot
{
    /// <summary>فارغ إذا لم يكن في الفترة حسم.</summary>
    public Guid EntryId { get; private set; }  // EntryGUID
    public DateTime FromDate { get; private set; } = NoDate;
    public DateTime ToDate { get; private set; } = NoDate;
    public OfferPeriodKind Kind { get; private set; }  // Type
    public Guid BranchId { get; private set; }  // BranchGUID

    private SpecialOfferPeriodEntry() { }

    public SpecialOfferPeriodEntry(DateTime from, DateTime to, Guid branchId)
    {
        Ensure(to.Date >= from.Date, "PeriodOrder", Messages.PeriodEndBeforeStart);
        FromDate = from.Date;
        ToDate = to.Date;
        BranchId = branchId;
    }

    public void SetEntry(OfferPeriodKind kind, Guid entryId)
    {
        Kind = kind;
        EntryId = entryId;
    }

    /// <summary>أول أيام في السنة لا تغطيها الفترات، أو null إذا غطتها كلها.</summary>
    public static (DateTime From, DateTime To)? FindGap(int year, IEnumerable<SpecialOfferPeriodEntry> periods)
    {
        var next = new DateTime(year, 1, 1);
        foreach (var period in periods.OrderBy(p => p.FromDate))
        {
            if (period.FromDate.Date > next)
                return (next, period.FromDate.Date.AddDays(-1));
            next = period.ToDate.Date >= next ? period.ToDate.Date.AddDays(1) : next;
        }
        return next.Year == year ? (next, new DateTime(year, 12, 31)) : null;
    }
}
