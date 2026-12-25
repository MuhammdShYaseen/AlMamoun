namespace AlMamoun.Kernel.Enums;

/// <summary>
/// الحقل في بند شرط السندات، وكلها على قيد السند. المصدر: fnGetEntryConditionStr.
/// فيه حقل رابع (3: القيمة المضافة) لا يعمل في الأصل أيضاً، لأن عموده غير موجود في vwPyCe.
/// </summary>
public enum VoucherConditionField
{
    CurrencyCode = 0,
    CurrencyName = 1,
    Notes = 2,
    /// <summary>فتح قوس</summary>
    OpenBracket = 1000,
    /// <summary>إغلاق قوس</summary>
    CloseBracket = 1001
}
