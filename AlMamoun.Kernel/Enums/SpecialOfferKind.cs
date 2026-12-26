namespace AlMamoun.Kernel.Enums;

/// <summary>نوع العرض الخاص. المصدر: PrcTotalSpecialOfferReport.</summary>
public enum SpecialOfferKind
{
    /// <summary>من يشتري كمية من مادة يأخذ معها مواد أخرى</summary>
    Gift = 0,
    /// <summary>حسم على المادة عند شراء كمية منها</summary>
    SalesDiscount = 1,
    /// <summary>شراء عدة مواد معاً يعطي حسماً أو سعراً خاصاً على مواد في الفاتورة نفسها</summary>
    MultiItem = 2,
    /// <summary>عقد مع زبائن: أسعار وهدايا وحسم على كل قلم، وحسم مشروط بمجموع المشتريات</summary>
    Contract = 3,
    /// <summary>ميزانية حسم لكل فترة</summary>
    PeriodBudget = 4
}
