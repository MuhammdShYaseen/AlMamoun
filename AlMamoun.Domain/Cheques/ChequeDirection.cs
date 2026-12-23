namespace AlMamoun.Domain.Cheques;

/// <summary>اتجاه الورقة المالية.</summary>
public enum ChequeDirection
{
    /// <summary>مقبوضة</summary>
    Received = 1,
    /// <summary>مدفوعة</summary>
    Paid = 2
}
