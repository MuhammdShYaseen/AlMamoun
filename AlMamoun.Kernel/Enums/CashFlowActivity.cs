namespace AlMamoun.Kernel.Enums;

/// <summary>النشاط الذي يظهر فيه الحساب في قائمة التدفقات النقدية.</summary>
public enum CashFlowActivity
{
    None = 0,
    /// <summary>الأنشطة التشغيلية</summary>
    Operating = 1,
    /// <summary>الأنشطة الاستثمارية</summary>
    Investing = 2,
    /// <summary>الأنشطة التمويلية</summary>
    Financing = 3,
    /// <summary>النقد نفسه</summary>
    Cash = 4
}
