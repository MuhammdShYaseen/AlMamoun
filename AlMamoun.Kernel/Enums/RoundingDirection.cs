namespace AlMamoun.Kernel.Enums;

/// <summary>جهة التقريب. الأصغر والأكبر لمقدار الرصيد، مديناً كان أو دائناً.</summary>
public enum RoundingDirection
{
    /// <summary>الأقرب، والمنتصف إلى الأكبر</summary>
    Nearest = 0,
    Down = 1,
    Up = 2
}
