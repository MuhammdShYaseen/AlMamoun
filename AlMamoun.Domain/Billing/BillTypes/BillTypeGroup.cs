namespace AlMamoun.Domain.Billing.BillTypes;

/// <summary>
/// عائلة النمط. المصدر: vwBt و repTrnMatMove (الذي يسمي 3 إدخالاً و4 إخراجاً).
/// ترد في vwBt أيضاً القيم 7 إلى 10 دون أي تسمية لها في القاعدة، ولا يوجد نمط يستخدمها في قاعدتك.
/// </summary>
public enum BillTypeGroup
{
    /// <summary>أنماط المستخدم: مبيعات ومشتريات ومرتجعاتها</summary>
    Standard = 1,
    /// <summary>أنماط النظام: أول المدة، آخر المدة، إدخال، إخراج</summary>
    System = 2,
    /// <summary>مناقلة إدخال. نمطا بطاقة تكليف المواد (الإدخال والإخراج) يحملان هذه القيمة أيضاً.</summary>
    TransferInput = 3,
    /// <summary>مناقلة إخراج</summary>
    TransferOutput = 4,
    SalesOrder = 5,
    PurchaseOrder = 6
}
