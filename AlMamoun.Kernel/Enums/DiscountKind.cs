namespace AlMamoun.Kernel.Enums;

/// <summary>كيف يُحسب الحسم. المصدر: prcPOSGetDiscountInfo.</summary>
public enum DiscountKind
{
    /// <summary>نسبة مئوية</summary>
    Percent = 0,
    /// <summary>مبلغ ثابت بالعملة الأساسية</summary>
    Amount = 1
}
