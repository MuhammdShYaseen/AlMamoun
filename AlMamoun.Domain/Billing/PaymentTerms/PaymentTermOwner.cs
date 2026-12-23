namespace AlMamoun.Domain.Billing.PaymentTerms;

/// <summary>صاحب شرط الدفع.</summary>
public enum PaymentTermOwner
{
    None = 0,
    BillType = 1,
    Customer = 2,
    Bill = 3
}
