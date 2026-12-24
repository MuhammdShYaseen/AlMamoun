namespace AlMamoun.Kernel.Enums;

/// <summary>الحقل الذي تُحدد له نسب توزيع خاصة بالمستند، بدل نسب بطاقة الحساب أو مركز الكلفة.</summary>
public enum DistributionField
{
    /// <summary>حساب المواد في الفاتورة</summary>
    BillMaterialAccount = 1,
    /// <summary>مركز كلفة الفاتورة</summary>
    BillCostCenter = 2,
    /// <summary>حساب سطر من حسميات الفاتورة وإضافاتها. يلزم معه رقم السطر</summary>
    BillAdjustmentAccount = 3,
    /// <summary>حساب المواد في نمط الفاتورة</summary>
    BillTypeMaterialAccount = 4,
    /// <summary>حساب صاحب الورقة المالية</summary>
    ChequeAccount = 5,
    /// <summary>حساب محفظة الورقة المالية</summary>
    ChequePortfolioAccount = 6,
    /// <summary>مركز كلفة صاحب الورقة المالية</summary>
    ChequeCostCenter = 7,
    /// <summary>مركز كلفة محفظة الورقة المالية</summary>
    ChequePortfolioCostCenter = 8
}
