namespace AlMamoun.Kernel.Enums;

/// <summary>أي سعر يُعتمد إذا استُعمل للعملة أكثر من سعر في اليوم نفسه. المصدر: prcCurrency_GenHistory.</summary>
public enum DailyRatePolicy
{
    /// <summary>الأدنى</summary>
    Lowest = 0,
    /// <summary>الأعلى</summary>
    Highest = 1,
    /// <summary>الوسطي</summary>
    Average = 2
}
