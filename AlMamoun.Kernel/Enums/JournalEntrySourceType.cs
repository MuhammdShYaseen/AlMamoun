namespace AlMamoun.Kernel.Enums;

/// <summary>نوع المستند الذي ولّد القيد. القيم من 1000 فما فوق خاصة بالمأمون: عمليات شيكات لا يذكر كود القاعدة رقمها.</summary>
public enum JournalEntrySourceType
{
    None = 0,
    Bill = 2,
    /// <summary>الدفعة الأولى من الفاتورة</summary>
    BillFirstPayment = 3,
    PaymentVoucher = 4,
    Cheque = 5,
    /// <summary>قبض الورقة أو دفعها</summary>
    ChequeSettlement = 6,
    ChequeEndorsement = 7,
    /// <summary>قبض أو دفع جزئي</summary>
    ChequePartialSettlement = 12,
    AssetTransaction = 100,
    Depreciation = 101,
    ChequeUnderCollection = 250,
    ChequeCollected = 252,
    ChequeUnderDiscounting = 257,
    ChequeDiscounted = 260,
    PatientService = 300,
    PatientStay = 303,
    TransferCash = 500,
    TransferPay = 501,
    TransferReturn = 502,
    TransferStatement = 510,
    CurrencyRevaluation = 518,
    /// <summary>استحقاق افتتاحي: باقي فاتورة من سنة سابقة</summary>
    OpeningDue = 600,

    ChequeReturnedToOrigin = 1103,
    ChequeRetrievedFromEndorsement = 1009,
    ChequeEndorsedSettled = 1105,
    ChequeEndorsedReturned = 1106,
    ChequeReturnedFromCollection = 1020,
    ChequeReturnedToOriginFromCollection = 1109,
    ChequeReturnedFromDiscounting = 1023,
    ChequeDiscountedSettled = 1112,
    ChequeDiscountedReturned = 1113
}
