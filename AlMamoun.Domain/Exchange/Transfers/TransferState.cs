namespace AlMamoun.Domain.Exchange.Transfers;

/// <summary>حالة الحوالة. المصدر: FnTrnState.</summary>
public enum TransferState
{
    Undefined = -1,
    /// <summary>جديدة نقدية</summary>
    NewCash = 0,
    /// <summary>موقوفة قبل القبض</summary>
    SuspendedBeforeReceipt = 1,
    /// <summary>مقبوضة من المرسل</summary>
    ReceivedFromSender = 2,
    /// <summary>مولدة عن مرتجع</summary>
    GeneratedFromReturn = 3,
    /// <summary>مرتجعة آنياً</summary>
    ReturnedInstantly = 4,
    /// <summary>موافق عليها من المرسل</summary>
    ApprovedBySender = 5,
    /// <summary>موافق عليها من المستلم</summary>
    ApprovedByReceiver = 6,
    /// <summary>تم إرجاعها</summary>
    Returned = 7,
    /// <summary>مدفوعة للمستلم</summary>
    PaidToReceiver = 8,
    /// <summary>جديدة آجلة</summary>
    NewCredit = 9,
    /// <summary>مبلغ عنها للمرسل</summary>
    SenderNotified = 10,
    /// <summary>مولدة عن كشف</summary>
    GeneratedFromStatement = 11,
    /// <summary>مطبوعة</summary>
    Printed = 12,
    /// <summary>مقفلة</summary>
    Closed = 13,
    /// <summary>موقوفة من المرسل مؤقتاً</summary>
    SuspendedBySender = 14,
    /// <summary>ملغية</summary>
    Cancelled = 15,
    /// <summary>مرفوضة</summary>
    Rejected = 16,
    /// <summary>مبلغ عنها للمستلم</summary>
    ReceiverNotified = 17,
    /// <summary>معادة للمرسل</summary>
    ReturnedToSender = 18,
    /// <summary>مدفوعة جزئياً</summary>
    PartiallyPaid = 19
}
