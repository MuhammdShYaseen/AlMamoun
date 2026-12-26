namespace AlMamoun.Kernel.Enums;

/// <summary>
/// عائلة النمط. المصدر: vwBt و repTrnMatMove (الذي يسمي 3 إدخالاً و4 إخراجاً).
/// ترد في vwBt أيضاً القيمتان 7 و8 دون أي تسمية لهما في القاعدة، ولا يوجد نمط يستخدمهما في قاعدتك.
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
    PurchaseOrder = 6,
    /// <summary>إخراج المكوّنات في فاتورة تجميع. المصدر: prc_GetAssembleMatDetails.</summary>
    AssemblyOutput = 9,
    /// <summary>إدخال المادة المجمّعة في فاتورة تجميع. المصدر: vwBt و fnGetUserBillSec.</summary>
    AssemblyInput = 10
}
