namespace AlMamoun.Kernel.Enums;

/// <summary>السعر الذي تُقيّم به كمية قلم في الفاتورة. المصدر: repBonusMove و repBillEntriesMoveByPrice.</summary>
public enum LinePricing
{
    /// <summary>كلفة المادة عند ترحيل الفاتورة.</summary>
    CostAtBill = 0,
    /// <summary>السعر المكتوب في القلم.</summary>
    BillPrice = 1,
    /// <summary>سعر المادة في آخر المدة بطريقة من طرق التقييم، ومنها أسعار البطاقة.</summary>
    MaterialPrice = 2
}
