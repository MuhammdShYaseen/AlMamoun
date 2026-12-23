namespace AlMamoun.Domain.Billing.Bills;

/// <summary>طريقة دفع الفاتورة.</summary>
public enum PaymentMethod
{
    Cash = 0,
    /// <summary>آجل</summary>
    Credit = 1,
    Cheque = 2
}
