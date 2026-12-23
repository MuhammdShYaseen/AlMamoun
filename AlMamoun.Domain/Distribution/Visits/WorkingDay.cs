namespace AlMamoun.Domain.Distribution.Visits;

/// <summary>يوم في تقويم العمل. الجدول: DISTCalendar000</summary>
public class WorkingDay : AggregateRoot
{
    public int Number { get; private set; }
    public DateTime Date { get; private set; } = NoDate;
    public int State { get; private set; }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(int? number = null, DateTime? date = null, int? state = null)
    {
        Number = number ?? Number;
        Date = date ?? Date;
        State = state ?? State;
    }
}
