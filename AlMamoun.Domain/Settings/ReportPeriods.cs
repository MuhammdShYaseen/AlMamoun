namespace AlMamoun.Domain.Settings;

/// <summary>فترة في تقرير، ويومها الأخير داخل فيها.</summary>
public readonly record struct DatePeriod(DateTime Start, DateTime End)
{
    public bool Includes(DateTime date) => date.Date >= Start && date.Date <= End;
}

/// <summary>تقسيم مدة إلى فترات. المصدر: fnGetPeriod.</summary>
public static class ReportPeriods
{
    /// <summary>حتى لا يطلب تقرير يومي عن مئة سنة آلاف الأعمدة.</summary>
    private const int MaxCount = 1000;

    /// <summary>
    /// الشهر يبدأ من يوم بداية المدة لا من أول الشهر، وكذلك الربع والسنة، كالأصل. والفترة الأخيرة تنتهي مع المدة.
    /// </summary>
    /// <param name="firstDayOfWeek">الأسبوع الأول ينتهي قبله. الأصل يُدخل هذا اليوم في الأسبوع الأول، فيصير طول بعض الأسابيع ثمانية أيام.</param>
    public static List<DatePeriod> Split(ReportPeriod period, DateTime from, DateTime to, DayOfWeek? firstDayOfWeek = null)
    {
        (from, to) = (from.Date, to.Date);
        if (from > to)
            throw new DomainException("Period", Messages.PeriodEndBeforeStart);
        var result = new List<DatePeriod>();
        for (var start = from; start <= to;)
        {
            var next = period switch
            {
                ReportPeriod.Daily => start.AddDays(1),
                ReportPeriod.Weekly => start.AddDays(DaysLeftInWeek(start, firstDayOfWeek)),
                ReportPeriod.Monthly => from.AddMonths(result.Count + 1),
                ReportPeriod.Quarterly => from.AddMonths(3 * (result.Count + 1)),
                _ => from.AddYears(result.Count + 1)
            };
            Add(result, start, next.AddDays(-1) < to ? next.AddDays(-1) : to);
            start = next;
        }
        return result;
    }

    /// <summary>فترات يحددها المستخدم ببداية كل منها، وتنتهي قبل بداية التالية.</summary>
    public static List<DatePeriod> Split(IEnumerable<DateTime> starts, DateTime to)
    {
        var sorted = starts.Select(d => d.Date).Distinct().Order().ToList();
        if (sorted.Count == 0 || sorted[^1] > to.Date)
            throw new DomainException("Period", Messages.PeriodEndBeforeStart);
        var result = new List<DatePeriod>();
        for (var i = 0; i < sorted.Count; i++)
            Add(result, sorted[i], i + 1 < sorted.Count ? sorted[i + 1].AddDays(-1) : to.Date);
        return result;
    }

    private static void Add(List<DatePeriod> periods, DateTime start, DateTime end)
    {
        if (periods.Count == MaxCount)
            throw new DomainException("PeriodCount", Messages.TooManyPeriods, MaxCount);
        periods.Add(new DatePeriod(start, end));
    }

    private static int DaysLeftInWeek(DateTime date, DayOfWeek? first)
    {
        var left = first is { } day ? ((int)day - (int)date.DayOfWeek + 7) % 7 : 0;
        return left == 0 ? 7 : left;
    }
}
