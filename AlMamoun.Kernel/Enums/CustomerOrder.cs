namespace AlMamoun.Kernel.Enums;

/// <summary>ترتيب الزبائن في التقرير. المصدر: repCustBalRep.</summary>
public enum CustomerOrder
{
    Name = 0,
    AccountCode = 1,
    Number = 2,
    /// <summary>الأكبر مديونية أولاً</summary>
    Balance = 3,
    /// <summary>الأقدم سداداً أولاً، ومن لم يسدّد قبلهم. تلزمه آخر الحركات.</summary>
    LastPayment = 4
}
