namespace AlMamoun.Kernel.Enums;

/// <summary>ما تُجمع حسبه حركة المواد وجردها.</summary>
public enum StockDimension
{
    Material = 0,
    MaterialGroup = 1,
    Store = 2,
    CostCenter = 3,
    Branch = 4,
    Customer = 5,
    BillType = 6,
    /// <summary>طبيعة الفاتورة: مبيعات، مشتريات، ومعها مناقلات الإدخال والإخراج.</summary>
    BillKind = 7,
    PaymentMethod = 8,
    /// <summary>مرحّلة أم لا.</summary>
    Posting = 9,
    Salesman = 10,
    Vendor = 11,
    Class = 12,
    ExpireDate = 13,
    /// <summary>الوحدة المكتوبة في القلم.</summary>
    BilledUnit = 14,
    /// <summary>حساب الزبون. مع تجميع الآباء تظهر شجرة الحسابات.</summary>
    CustomerAccount = 15,
    /// <summary>يوم الفاتورة</summary>
    Day = 16,
    /// <summary>شهرها</summary>
    Month = 17,
    MaterialName = 20,
    MaterialLatinName = 21,
    Specification = 22,
    Dimensions = 23,
    Position = 24,
    Origin = 25,
    Company = 26,
    Color = 27,
    Model = 28,
    Quality = 29,
    Provenance = 30
}
