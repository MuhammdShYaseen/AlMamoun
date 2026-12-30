using AlMamoun.Kernel.Rules;

namespace AlMamoun.Domain.Accounting.Accounts;

/// <summary>تقريب الأرصدة وتصفير الصغير منها. المصدر: repCustBalRound.</summary>
public static class BalanceRounding
{
    /// <summary>مبلغ التقريب، أو حد التصفير.</summary>
    public static void EnsureAmount(decimal amount)
    {
        if (amount <= 0)
            throw new DomainException("RoundingStep", Messages.RoundingStepNotPositive);
    }

    /// <summary>الرصيد بعد تقريبه إلى أحد مضاعفات step.</summary>
    /// <param name="balance">موجب للمدين وسالب للدائن.</param>
    public static decimal Round(decimal balance, decimal step, RoundingDirection direction)
    {
        EnsureAmount(step);
        var count = Math.Abs(balance) / step;
        // القاعدة تحفظ المبالغ float، ففرق ضئيل فوق المضاعف أو تحته هو المضاعف نفسه
        var nearest = Math.Round(count, MidpointRounding.AwayFromZero);
        if (Math.Abs(count - nearest) * step > Tolerance.Price)
            nearest = direction switch
            {
                RoundingDirection.Down => Math.Floor(count),
                RoundingDirection.Up => Math.Ceiling(count),
                _ => nearest
            };
        return Math.Sign(balance) * nearest * step;
    }

    /// <summary>هل يُصفَّر الرصيد؟</summary>
    public static bool IsSettled(decimal balance, decimal limit) => Math.Abs(balance) <= limit + Tolerance.Price;
}
