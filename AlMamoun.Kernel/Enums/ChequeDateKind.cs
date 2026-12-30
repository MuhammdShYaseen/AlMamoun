namespace AlMamoun.Kernel.Enums;

/// <summary>التاريخ الذي تُختار الأوراق المالية حسبه.</summary>
public enum ChequeDateKind
{
    Date = 0,
    DueDate = 1,
    /// <summary>تاريخ وصولها إلى حالتها الحالية</summary>
    StateDate = 2
}
