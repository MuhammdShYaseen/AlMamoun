namespace AlMamoun.Kernel.Enums;

/// <summary>صف في قائمة مالية. من 1 إلى 17 أسطر تُصنّف فيها الحسابات (StatementLine)، وما بعدها صفوف محسوبة.</summary>
public enum StatementRowKind
{
    /// <summary>إيرادات المبيعات</summary>
    SalesRevenue = 1,
    /// <summary>مرتجع المبيعات</summary>
    SalesReturns = 2,
    /// <summary>الحسميات والهدايا الممنوحة</summary>
    DiscountsAndGifts = 3,
    /// <summary>كلفة البضاعة المباعة</summary>
    CostOfGoodsSold = 4,
    /// <summary>المصاريف العامة والإدارية</summary>
    AdministrativeExpenses = 5,
    /// <summary>مصاريف البيع والتوزيع</summary>
    SellingExpenses = 6,
    /// <summary>الإيرادات والنفقات غير التشغيلية</summary>
    NonOperating = 7,
    /// <summary>رأس المال</summary>
    Capital = 8,
    /// <summary>الأرباح والخسائر المدورة</summary>
    RetainedEarnings = 9,
    /// <summary>الإضافات على رأس المال</summary>
    AdditionalCapital = 10,
    /// <summary>مسحوبات الشركاء</summary>
    Withdrawals = 11,
    /// <summary>الموجودات الثابتة</summary>
    FixedAssets = 12,
    /// <summary>مجمعات الاستهلاكات</summary>
    AccumulatedDepreciation = 13,
    /// <summary>الموجودات المتداولة غير النقدية</summary>
    NonCashCurrentAssets = 14,
    /// <summary>النقد وأشباهه</summary>
    Cash = 15,
    /// <summary>المطاليب طويلة الأجل</summary>
    LongTermLiabilities = 16,
    /// <summary>المطاليب المتداولة (قصيرة الأجل)</summary>
    CurrentLiabilities = 17,
    /// <summary>صافي المبيعات</summary>
    NetSales = 101,
    /// <summary>مجمل الربح</summary>
    GrossProfit = 102,
    /// <summary>إجمالي المصروفات</summary>
    TotalExpenses = 103,
    /// <summary>صافي الربح التشغيلي</summary>
    OperatingProfit = 104,
    /// <summary>صافي الربح أو الخسارة</summary>
    NetProfit = 105,
    /// <summary>الموجودات الثابتة بالقيمة الدفترية</summary>
    NetFixedAssets = 111,
    /// <summary>إجمالي الموجودات المتداولة</summary>
    CurrentAssets = 112,
    /// <summary>إجمالي الموجودات</summary>
    TotalAssets = 113,
    /// <summary>مجموع المطاليب</summary>
    TotalLiabilities = 114,
    /// <summary>إجمالي استثمارات حقوق الملكية</summary>
    EquityInvestments = 121,
    /// <summary>صافي حقوق الملكية</summary>
    NetEquity = 122,
    /// <summary>مجموع المطاليب وحقوق الملكية</summary>
    LiabilitiesAndEquity = 123,
    /// <summary>حساب تصحيحي</summary>
    Corrective = 131,
    /// <summary>صافي النقد من الأنشطة التشغيلية</summary>
    OperatingCash = 132,
    /// <summary>صافي النقد من الأنشطة الاستثمارية</summary>
    InvestingCash = 133,
    /// <summary>صافي النقد من الأنشطة التمويلية</summary>
    FinancingCash = 134,
    /// <summary>الصافي في النقد</summary>
    NetCashChange = 135,
    /// <summary>النقد في بداية الفترة</summary>
    CashAtStart = 136,
    /// <summary>النقد في نهاية الفترة</summary>
    CashAtEnd = 137
}
