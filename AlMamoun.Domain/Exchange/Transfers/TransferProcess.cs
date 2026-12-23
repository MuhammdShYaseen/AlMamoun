namespace AlMamoun.Domain.Exchange.Transfers;

/// <summary>الإجراء المسجّل في سجل الحوالة. المصدر: prcTrnSetVoucherState و prcTransfer_genEntry.</summary>
public enum TransferProcess
{
    None = -1,
    /// <summary>حوالة جديدة</summary>
    Create = 0,
    /// <summary>إيقاف</summary>
    Suspend = 2,
    /// <summary>إعادة تفعيل</summary>
    Reactivate = 3,
    /// <summary>قبض</summary>
    Receive = 4,
    /// <summary>إرجاع آني</summary>
    ReturnInstantly = 5,
    /// <summary>موافقة المرسل</summary>
    ApproveBySender = 6,
    /// <summary>إرجاع</summary>
    Return = 7,
    /// <summary>دفع</summary>
    Pay = 8,
    /// <summary>موافقة المستلم</summary>
    ApproveByReceiver = 9,
    /// <summary>تبليغ</summary>
    Notify = 11,
    /// <summary>إقفال</summary>
    Close = 12,
    /// <summary>إلغاء</summary>
    Cancel = 13,
    /// <summary>رفض</summary>
    Reject = 14,
    /// <summary>دفع دفعة</summary>
    PayPart = 15
}
