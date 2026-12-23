namespace AlMamoun.Domain.Cheques;

/// <summary>
/// رقم الحدث في سجل الورقة المالية (العمود EventNumber).
/// القيم الأصغر من 100 هي أرقام المأمون نفسها كما تظهر في كود القاعدة.
/// القيم من 100 فما فوق خاصة بالمأمون، لأن أرقام المأمون المقابلة لها غير مذكورة في القاعدة.
/// </summary>
public enum ChequeEvent
{
    /// <summary>قبض أو دفع</summary>
    Settle = 0,
    /// <summary>قبض أو دفع جزئي</summary>
    SettlePartially = 2,
    /// <summary>تظهير</summary>
    Endorse = 7,
    /// <summary>استرجاع من التظهير</summary>
    RetrieveFromEndorsement = 9,
    /// <summary>إرسال للتحصيل</summary>
    SendToCollection = 14,
    /// <summary>إرجاع من التحصيل إلى المحفظة</summary>
    ReturnFromCollection = 20,
    /// <summary>إرسال للخصم</summary>
    SendToDiscounting = 21,
    /// <summary>إرجاع من الخصم إلى المحفظة</summary>
    ReturnFromDiscounting = 23,
    /// <summary>إصدار الورقة</summary>
    Issue = 33,
    /// <summary>تعديل الورقة</summary>
    Edit = 34,

    /// <summary>استرداد الورقة إلى الأصل</summary>
    ReturnToOrigin = 103,
    /// <summary>استحقاق المظهّرة برصيد</summary>
    SettleEndorsed = 105,
    /// <summary>استحقاق المظهّرة دون رصيد</summary>
    ReturnEndorsed = 106,
    /// <summary>تحصيل</summary>
    Collect = 108,
    /// <summary>استرداد إلى الأصل من التحصيل</summary>
    ReturnToOriginFromCollection = 109,
    /// <summary>الموافقة على الخصم</summary>
    ApproveDiscounting = 111,
    /// <summary>استحقاق المخصومة برصيد</summary>
    SettleDiscounted = 112,
    /// <summary>استحقاق المخصومة دون رصيد</summary>
    ReturnDiscounted = 113,
    /// <summary>تسليم ورقة الدفع</summary>
    Deliver = 114
}
