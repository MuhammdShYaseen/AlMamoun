namespace AlMamoun.Kernel.Enums;

/// <summary>التقرير الذي وُضعت فيه علامة المراجعة، ولكل منه علاماته. الأرقام خاصة بالمأمون: القاعدة لا تذكر أرقام تقارير الأصل.</summary>
public enum CheckedReport
{
    /// <summary>دفتر الأستاذ: سطر القيد</summary>
    AccountLedger = 1,
    /// <summary>اليومية: القيد كله</summary>
    Journal = 2,
    /// <summary>حركة المواد: قلم الفاتورة</summary>
    MaterialMoves = 3,
    /// <summary>حركة الفواتير: الفاتورة كلها</summary>
    Bills = 4,
    /// <summary>الطلبيات: الطلبية كلها</summary>
    Orders = 5
}
