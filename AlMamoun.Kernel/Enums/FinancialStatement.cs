namespace AlMamoun.Kernel.Enums;

/// <summary>القائمة التي يمثلها الحساب الختامي. مخزّنة في ac000.IncomeType للحساب الختامي وحده.</summary>
public enum FinancialStatement
{
    None = 0,
    /// <summary>قائمة الدخل</summary>
    Income = 1,
    /// <summary>حقوق الملكية</summary>
    Equity = 2,
    /// <summary>المركز المالي</summary>
    FinancialPosition = 3
}
