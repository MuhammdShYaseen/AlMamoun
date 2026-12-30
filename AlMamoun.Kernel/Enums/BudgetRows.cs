namespace AlMamoun.Kernel.Enums;

/// <summary>أي الأسطر في تقرير الموازنات؟</summary>
public enum BudgetRows
{
    /// <summary>ما له موازنة</summary>
    Budgeted = 0,
    /// <summary>الحركات التي لا موازنة تشملها</summary>
    Unbudgeted = 1,
    All = 2
}
