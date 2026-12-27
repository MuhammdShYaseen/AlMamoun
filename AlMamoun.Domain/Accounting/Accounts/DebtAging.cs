using AlMamoun.Kernel.Rules;

namespace AlMamoun.Domain.Accounting.Accounts;

/// <summary>أعمار الديون: كل دفعة تسدّد أقدم دين، فما بقي هو الأحدث. المصدر: repGetAges_ce.</summary>
public static class DebtAging
{
    private const int MaxPeriods = 60;

    /// <summary>الديون التي لم تغطّها الدفعات، وما بقي من كل منها.</summary>
    /// <param name="debts">الأقدم أولاً.</param>
    /// <param name="paid">مجموع الجهة المقابلة.</param>
    public static List<(T Debt, decimal Remaining)> Open<T>(IEnumerable<T> debts, Func<T, decimal> amountOf, decimal paid)
    {
        var open = new List<(T, decimal)>();
        foreach (var debt in debts)
        {
            var remaining = amountOf(debt) - paid;
            paid = Math.Max(-remaining, 0);
            if (remaining > Tolerance.Price)
                open.Add((debt, remaining));
        }
        return open;
    }

    public static int AgeOf(DateTime date, DateTime until) => (until.Date - date.Date).Days;

    /// <summary>يوزع الباقي على فترات متساوية. الفترة الأخيرة تشمل كل ما هو أقدم.</summary>
    /// <param name="days">طول الفترة. مع 30 يوماً: من 0 إلى 30، ثم من 31 إلى 60، وهكذا.</param>
    public static decimal[] ByPeriod(IEnumerable<(int Age, decimal Remaining)> debts, int count, int days)
    {
        if (count is < 1 or > MaxPeriods || days < 1)
            throw new DomainException("DebtAgePeriods", Messages.DebtAgePeriodsInvalid, MaxPeriods);
        var periods = new decimal[count];
        foreach (var (age, remaining) in debts)
            periods[age <= 0 ? 0 : Math.Min((age - 1) / days, count - 1)] += remaining;
        return periods;
    }
}
