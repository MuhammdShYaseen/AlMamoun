namespace AlMamoun.Kernel.Enums;

/// <summary>على ماذا كانت العملية. الأرقام من القاعدة الأصلية (lg000.Operation). المصدر: prcGetLogView.</summary>
public enum UserLogOperation
{
    Bill = 1,
    JournalEntry = 2,
    Voucher = 3,
    Cheque = 4,
    Account = 1024,
    Material = 1025,
    Customer = 1026,
    /// <summary>الرقم مستنتج من ترتيب البطاقات: لا يذكره أي إجراء.</summary>
    CostCenter = 1027,
    Store = 1028,
    MaterialGroup = 1029,
    /// <summary>شاشة، ورقمها في RepId. ومنها الدخول والخروج وملف التسجيل نفسه.</summary>
    Screen = 4096
}
