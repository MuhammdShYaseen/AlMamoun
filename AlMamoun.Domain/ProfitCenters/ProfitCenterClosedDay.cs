namespace AlMamoun.Domain.ProfitCenters;

/// <summary>يوم مغلق في مركز الربحية. الجدول: PFCClosedDays000</summary>
public class ProfitCenterClosedDay : AggregateRoot
{
    public int Number { get; private set; }
    public DateTime Date { get; private set; } = NoDate;
    public int IsPosted { get; private set; }
    public Guid EntryId { get; private set; }  // EntryGUID

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, DateTime? date = null, int? isPosted = null, Guid? entryId = null)
    {
        Number = number ?? Number;
        Date = date ?? Date;
        IsPosted = isPosted ?? IsPosted;
        EntryId = entryId ?? EntryId;
    }
}
