namespace AlMamoun.Kernel.Enums;

/// <summary>ترتيب أسطر الحركة، وما تُحسب منه نسبة كل سطر.</summary>
public enum StockOrder
{
    /// <summary>حسب الرمز، دون نسبة.</summary>
    Code = 0,
    /// <summary>الأكثر كمية، إدخالاً وإخراجاً.</summary>
    Quantity = 1,
    /// <summary>الأكثر أقلاماً في الفواتير.</summary>
    Moves = 2,
    /// <summary>الأكبر قيمة بعد الحسم والإضافة.</summary>
    Value = 3,
    /// <summary>الأكثر فواتير.</summary>
    Bills = 4
}
