namespace AlMamoun.Kernel.Enums;

/// <summary>ما يعود إليه العمر المرحّل من ملف سابق.</summary>
public enum DebtAgeType
{
    /// <summary>سطر في القيد الافتتاحي: عمر دين.</summary>
    EntryLine = 0,
    /// <summary>قلم في فاتورة أول المدة: عمر بضاعة.</summary>
    BillItem = 1
}
