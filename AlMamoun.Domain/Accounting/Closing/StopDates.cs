using AlMamoun.Domain.Accounting.JournalEntries;
using AlMamoun.Domain.Billing.BillTypes;

namespace AlMamoun.Domain.Accounting.Closing;

/// <summary>
/// ما أُغلق من الأيام: لا يُضاف فيها مستند ولا يُعدّل ولا يُحذف ولا يُرحّل. التواريخ هي أول يوم مفتوح.
/// المصدر: خيارات AmnCfg_StopDate وأخواتها، ومقارنتها بالتاريخ في prcDist_GenBillOFDestributor.
/// </summary>
/// <param name="Documents">لكل المستندات.</param>
/// <param name="Bills">للفواتير وحدها، زيادة على الأول.</param>
/// <param name="Days">إذا كان أكبر من صفر أُغلق كل يوم مضى عليه أكثر منه.</param>
public sealed record StopDates(DateTime? Documents, DateTime? Bills, int Days)
{
    public void EnsureOpen(DateTime date, DateTime today) =>
        EnsureOpen(date, Later(Documents, DaysBefore(today, Days)));

    /// <summary>الطلبية ليس لها أثر محاسبي، فيقيّدها نمطها وحده.</summary>
    public void EnsureOpen(DateTime date, BillType type, DateTime today)
    {
        if (!type.IsOrder)
        {
            EnsureOpen(date, today);
            EnsureOpen(date, Bills);
        }
        if (type.IsStopDate)
            EnsureOpen(date, Later(type.StopDate, DaysBefore(today, type.StopDaysCount)), type.Name);
    }

    public static void EnsureOpen(DateTime date, JournalEntryType type)
    {
        if (type.IsStopDate)
            EnsureOpen(date, type.StopDate, type.Name);
    }

    private static DateTime? DaysBefore(DateTime today, int days) => days > 0 ? today.Date.AddDays(-days) : null;

    private static DateTime? Later(DateTime? first, DateTime? second) =>
        first is null || second > first ? second ?? first : first;

    private static void EnsureOpen(DateTime date, DateTime? firstOpen, string? typeName = null)
    {
        if (firstOpen is not { } first || date.Date >= first.Date)
            return;
        throw typeName is null
            ? new DomainException("DateClosed", Messages.DateClosed, Text(date), Text(first))
            : new DomainException("DateClosed", Messages.DateClosedForType, Text(date), typeName, Text(first));
    }

    private static string Text(DateTime date) => date.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture);
}
