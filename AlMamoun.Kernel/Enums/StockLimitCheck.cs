namespace AlMamoun.Kernel.Enums;

/// <summary>ما تُقارن به كمية المادة. الحد الذي قيمته صفر في البطاقة غير محدد، فلا يُقارن به.</summary>
public enum StockLimitCheck
{
    /// <summary>كل المواد دون مقارنة.</summary>
    None = 0,
    AboveHighLimit = 1,
    BelowLowLimit = 2,
    BelowOrderLimit = 3,
    /// <summary>أكبر من القيمة الدنيا المرسلة.</summary>
    AboveValue = 4,
    /// <summary>أصغر من القيمة العليا المرسلة.</summary>
    BelowValue = 5,
    /// <summary>بين القيمتين، وهما منها.</summary>
    Between = 6
}
