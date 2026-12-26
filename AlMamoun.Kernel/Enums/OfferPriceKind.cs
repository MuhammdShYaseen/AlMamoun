namespace AlMamoun.Kernel.Enums;

/// <summary>السعر الذي يعطيه العرض. المصدر: prcSO_CheckBillContracts.</summary>
public enum OfferPriceKind
{
    /// <summary>يبقى سعر القلم كما هو</summary>
    Unchanged = 0,
    /// <summary>مجاناً</summary>
    Zero = 1,
    /// <summary>سعر مكتوب في العرض</summary>
    Specified = 2,
    /// <summary>أحد أسعار بطاقة المادة</summary>
    PriceType = 3
}
