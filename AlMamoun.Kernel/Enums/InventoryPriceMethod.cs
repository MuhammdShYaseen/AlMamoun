namespace AlMamoun.Kernel.Enums;

/// <summary>السعر الذي يُقيّم به المخزون. المصدر: prcCallPricesProcs2 و prcGetQntPrice.</summary>
public enum InventoryPriceMethod
{
    /// <summary>الوسطي المتحرك</summary>
    Average = 0,
    /// <summary>الوارد أولاً صادر أولاً: متوسط كلفة الباقي</summary>
    Fifo = 1,
    /// <summary>آخر سعر شراء</summary>
    LastPrice = 2,
    /// <summary>آخر سعر شراء بعد الحسم والإضافة</summary>
    LastPriceNet = 3,
    /// <summary>أعلى سعر شراء</summary>
    MaxPrice = 4,
    /// <summary>الوسطي المرجح الثابت للفترة</summary>
    PeriodAverage = 5,
    /// <summary>متوسط كل المشتريات في الفترة، دون أثر الإخراج</summary>
    PurchaseAverage = 6,
    /// <summary>آخر سعر شراء بعملة المادة، محوّلاً بسعر صرفها في يوم التقييم</summary>
    LastPriceAtCurrentRate = 7,
    Whole = 10,
    Half = 11,
    Export = 12,
    Vendor = 13,
    Retail = 14,
    EndUser = 15
}
