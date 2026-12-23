namespace AlMamoun.Domain.Orders;

/// <summary>نتيجة الموافقات على الطلب.</summary>
public enum OrderApprovalState
{
    NotApproved = 0,
    PartiallyApproved = 1,
    FullyApproved = 2,
    NotRequired = 3
}
