namespace AlMamoun.Kernel.Enums;

/// <summary>أحد مواعيد الطلبية. المصدر: fnGetOrderDate.</summary>
public enum OrderDateField
{
    SuggestedShipping = 0,
    SuggestedArrival = 1,
    SuggestedDelivery = 2,
    AgreedShipping = 3,
    AgreedArrival = 4,
    AgreedDelivery = 5,
    Approval = 6,
    ExpectedDelivery = 7
}
