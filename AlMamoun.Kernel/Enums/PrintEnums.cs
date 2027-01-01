namespace AlMamoun.Kernel.Enums;

/// <summary>ما تُطبع له اللصاقات.</summary>
public enum LabelSource
{
    Material = 0,
    MaterialGroup = 1,
    /// <summary>زبائن حساب وما تحته.</summary>
    Customer = 2,
    /// <summary>مواد فاتورة.</summary>
    Bill = 3
}

/// <summary>الوحدة التي تُعد بها لصاقات أقلام الفاتورة، ويؤخذ باركودها. المصدر: repLabelSN.</summary>
public enum LabelUnit
{
    Billed = 0,
    First = 1,
    Second = 2,
    Third = 3,
    Default = 4
}

public enum PrintDocumentKind
{
    Bill = 1,
    JournalEntry = 2,
    Voucher = 3,
    Cheque = 4
}
