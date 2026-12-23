namespace AlMamoun.Domain.Manufacturing.JobOrders;

/// <summary>توزيع أجور مباشرة على أمر تشغيل. الجدول: DirectLaborAllocation000</summary>
public class DirectLaborAllocation : AggregateRoot
{
    public int Number { get; private set; }  // Number (float)
    public Guid JobOrder { get; private set; }
    public Guid Entry { get; private set; }
    public DateTime Date { get; private set; } = NoDate;

    private DirectLaborAllocation() { }

    public DirectLaborAllocation(Guid jobOrder)
    {
        JobOrder = NotEmpty(jobOrder);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(int? number = null, Guid? entry = null, DateTime? date = null)
    {
        Number = number ?? Number;
        Entry = entry ?? Entry;
        Date = date ?? Date;
    }
}
