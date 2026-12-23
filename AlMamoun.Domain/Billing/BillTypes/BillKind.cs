namespace AlMamoun.Domain.Billing.BillTypes;

/// <summary>طبيعة الفاتورة.</summary>
public enum BillKind
{
    Purchase = 0,
    Sale = 1,
    PurchaseReturn = 2,
    SaleReturn = 3,
    /// <summary>إدخال</summary>
    Input = 4,
    /// <summary>إخراج</summary>
    Output = 5
}
