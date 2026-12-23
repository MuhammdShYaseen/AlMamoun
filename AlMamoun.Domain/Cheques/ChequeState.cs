namespace AlMamoun.Domain.Cheques;

/// <summary>حالة الورقة المالية. المعاني من fnGetChequesByState.</summary>
public enum ChequeState
{
    /// <summary>لم تقبض أو لم تدفع بعد</summary>
    Pending = 0,
    /// <summary>مقبوضة أو مدفوعة</summary>
    Settled = 1,
    /// <summary>مقبوضة أو مدفوعة جزئياً</summary>
    PartiallySettled = 2,
    /// <summary>مستردة إلى الأصل</summary>
    Returned = 3,
    /// <summary>مظهّرة</summary>
    Endorsed = 4,
    /// <summary>مقبوضة بتظهير</summary>
    SettledByEndorsement = 5,
    /// <summary>مرتجعة من التظهير</summary>
    ReturnedFromEndorsement = 6,
    /// <summary>برسم التحصيل</summary>
    UnderCollection = 7,
    /// <summary>مقبوضة بتحصيل</summary>
    Collected = 8,
    /// <summary>مرتجعة من التحصيل</summary>
    ReturnedFromCollection = 9,
    /// <summary>برسم الخصم</summary>
    UnderDiscounting = 10,
    /// <summary>مخصومة</summary>
    Discounted = 11,
    /// <summary>مقبوضة بخصم</summary>
    SettledByDiscounting = 12,
    /// <summary>مرتجعة من الخصم</summary>
    ReturnedFromDiscounting = 13,
    /// <summary>مدفوعة لم تسلّم</summary>
    Undelivered = 14
}
