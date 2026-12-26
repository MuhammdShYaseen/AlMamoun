namespace AlMamoun.Kernel.Enums;

/// <summary>الحقل في بند شرط الفواتير. يُطبَّق على كل قلم مع فاتورته. المصدر: fnGetBillConditionStr.</summary>
public enum BillConditionField
{
    CurrencyCode = 0,
    CurrencyName = 1,
    Class = 2,
    ExpireDate = 3,
    ProductionDate = 4,
    Width = 5,
    Length = 6,
    Height = 7,
    TextField1 = 8,
    TextField2 = 9,
    TextField3 = 10,
    TextField4 = 11,
    /// <summary>حسم الهدايا في القلم، بالعملة الأساسية</summary>
    BonusDiscount = 12,
    /// <summary>حسم القلم، بالعملة الأساسية</summary>
    Discount = 13,
    /// <summary>إضافة القلم، بالعملة الأساسية</summary>
    Extra = 14,
    SalesmanNumber = 15,
    VendorNumber = 16,
    CostCenterCode = 17,
    CostCenterName = 18,
    /// <summary>سعر الوحدة الأولى، بالعملة الأساسية</summary>
    UnitPrice = 19,
    /// <summary>حسم القلم نسبة مئوية من قيمته</summary>
    DiscountRatio = 20,
    Number = 21,
    /// <summary>ضريبة الفاتورة كلها</summary>
    Vat = 22,
    /// <summary>اسم طريقة الدفع بأي لغة من لغات البرنامج، أو اسم نمط الورقة المالية</summary>
    PaymentMethod = 23,
    /// <summary>فتح قوس</summary>
    OpenBracket = 1000,
    /// <summary>إغلاق قوس</summary>
    CloseBracket = 1001
}
