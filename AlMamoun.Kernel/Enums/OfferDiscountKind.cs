namespace AlMamoun.Kernel.Enums;

/// <summary>كيف يُحسب حسم بند العرض. المصدر: prcSO_GetBillMultiItems.</summary>
public enum OfferDiscountKind
{
    /// <summary>نسبة من قيمة البند</summary>
    Percent = 0,
    /// <summary>مبلغ بالعملة الأساسية لكل مرة يتحقق فيها العرض</summary>
    Amount = 1,
    /// <summary>نسبة من قيمة هدية بعينها. للعرض متعدد المواد فقط</summary>
    PercentOfGift = 2,
    /// <summary>نسبة من قيمة كل الهدايا. للعرض متعدد المواد فقط</summary>
    PercentOfAllGifts = 3
}
