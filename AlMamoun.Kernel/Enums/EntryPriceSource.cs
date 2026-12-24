namespace AlMamoun.Kernel.Enums;

/// <summary>
/// السعر الذي يُقترح في الفاتورة (BillType.DefaultPrice)، أو تُقيّم به كلفة المادة أو الهدايا في قيدها (DefaultCostPrice و DefaultBonusPrice).
/// المصدر: prcBill_genEntry.
/// </summary>
public enum EntryPriceSource
{
    /// <summary>بلا سعر</summary>
    None = 1,
    /// <summary>الكلفة: السعر الوسطي عند ترحيل الفاتورة</summary>
    Cost = 2,
    Whole = 4,
    Half = 8,
    Export = 16,
    Vendor = 32,
    Retail = 64,
    EndUser = 128,
    /// <summary>سعر المادة في الفاتورة</summary>
    BillPrice = 256,
    /// <summary>آخر سعر</summary>
    LastPrice = 512,
    /// <summary>السعر الافتراضي في بطاقة الزبون</summary>
    CustomerPrice = 2048,
    /// <summary>سعر الوحدة في الفاتورة (للهدايا فقط)</summary>
    BillUnitPrice = 16384
}
