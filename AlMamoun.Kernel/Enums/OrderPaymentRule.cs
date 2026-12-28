namespace AlMamoun.Kernel.Enums;

/// <summary>كيف يُحسب استحقاق الطلبية الآجلة. المصدر: vwOrderPayments.</summary>
public enum OrderPaymentRule
{
    /// <summary>دفعة واحدة في أحد مواعيد الطلبية</summary>
    OnOrderDate = 0,
    /// <summary>دفعة واحدة بعد عدد أيام من أحد مواعيد الطلبية</summary>
    DaysAfterOrderDate = 1,
    /// <summary>دفعة واحدة في تاريخ محدد</summary>
    OnFixedDate = 2,
    /// <summary>عدة دفعات، لكل منها تاريخها ومبلغها</summary>
    Installments = 3
}
