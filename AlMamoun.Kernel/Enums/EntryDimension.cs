namespace AlMamoun.Kernel.Enums;

/// <summary>ما تُجمع حسبه أسطر القيود.</summary>
public enum EntryDimension
{
    Account = 0,
    CostCenter = 1,
    /// <summary>فرع القيد</summary>
    Branch = 2,
    /// <summary>عملة السطر. تأتي معها المبالغ بها أيضاً.</summary>
    Currency = 3,
    /// <summary>نمط الفاتورة أو السند أو الورقة المالية، وفارغ للقيد اليدوي</summary>
    EntryType = 4,
    Class = 5
}
