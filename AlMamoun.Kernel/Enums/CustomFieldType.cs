namespace AlMamoun.Kernel.Enums;

/// <summary>
/// نوع الحقل الإضافي، ومنه نوع عموده في القاعدة. المصدر: trg_CFlds000_Insert و fnGetCustFldCondStr.
/// أي رقم آخر في قاعدة قديمة يُعامل كنص.
/// </summary>
public enum CustomFieldType
{
    Text = 0,
    Integer = 1,
    Decimal = 2,
    /// <summary>رقم كسري كالنوع السابق. الاسم مستنتج</summary>
    Amount = 3,
    Date = 4,
    /// <summary>نص يُختار من قائمة</summary>
    List = 5,
    YesNo = 6
}
