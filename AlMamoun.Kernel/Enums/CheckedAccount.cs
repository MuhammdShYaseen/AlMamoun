namespace AlMamoun.Kernel.Enums;

/// <summary>الحساب الذي يُطابق قيد الفاتورة عليه. المصدر: repBillEntriesMoveByPrice.</summary>
public enum CheckedAccount
{
    /// <summary>حساب المواد: المبيعات أو المشتريات</summary>
    Material = 0,
    /// <summary>حساب كلفة المبيعات، في الجرد المستمر</summary>
    Cost = 1,
    /// <summary>حساب الهدايا</summary>
    Bonus = 2
}
