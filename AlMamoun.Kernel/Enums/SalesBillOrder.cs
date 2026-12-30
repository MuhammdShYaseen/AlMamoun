namespace AlMamoun.Kernel.Enums;

/// <summary>ترتيب الفواتير في التقرير. المصدر: repBuProfits.</summary>
public enum SalesBillOrder
{
    Date = 0,
    Number = 1,
    Customer = 2,
    /// <summary>الأعلى ربحاً أولاً</summary>
    Profit = 3,
    /// <summary>الأكبر صافياً أولاً</summary>
    Net = 4
}
