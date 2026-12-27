namespace AlMamoun.Kernel.Enums;

/// <summary>
/// الحقل في بند شرط الطلبيات. يُطبَّق على كل قلم مع طلبيته. المصدر: fnGetOrderConditionStr.
/// الحقول التي في شرط الفواتير أيضاً لها هنا الاسم نفسه برقم آخر.
/// </summary>
public enum OrderConditionField
{
    CurrencyCode = 0,
    CurrencyName = 1,
    Class = 2,
    ExpireDate = 3,
    ProductionDate = 4,
    Width = 5,
    Length = 6,
    Height = 7,
    BonusDiscount = 8,
    Discount = 9,
    Extra = 10,
    SalesmanNumber = 11,
    VendorNumber = 12,
    CostCenterCode = 13,
    CostCenterName = 14,
    /// <summary>سعر وحدة القلم، بالعملة الأساسية</summary>
    Price = 15,
    Notes = 17,
    TextField1 = 18,
    TextField2 = 19,
    TextField3 = 20,
    TextField4 = 21,
    ShippingCondition = 22,
    SuggestedShippingDate = 23,
    SuggestedArrivalDate = 24,
    SuggestedDeliveryDate = 25,
    ApprovalDate = 26,
    AgreedShippingDate = 27,
    AgreedArrivalDate = 28,
    AgreedDeliveryDate = 29,
    ExpectedDeliveryDate = 30,
    Number = 31,
    /// <summary>فتح قوس</summary>
    OpenBracket = 1000,
    /// <summary>إغلاق قوس</summary>
    CloseBracket = 1001
}
