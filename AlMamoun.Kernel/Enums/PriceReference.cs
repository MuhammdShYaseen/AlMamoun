namespace AlMamoun.Kernel.Enums;

/// <summary>السعر الذي يُقارن به سعر القلم في الفاتورة. المصدر: repMatMoveByPrice.</summary>
public enum PriceReference
{
    /// <summary>كلفة المادة عند ترحيل الفاتورة.</summary>
    CostAtBill = 0,
    /// <summary>سعر المادة اليوم بطريقة من طرق التقييم، ومنها أسعار البطاقة.</summary>
    MaterialPrice = 1,
    /// <summary>سعر يُرسل مع الطلب.</summary>
    Value = 2
}
