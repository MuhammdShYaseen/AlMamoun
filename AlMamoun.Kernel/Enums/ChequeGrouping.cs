namespace AlMamoun.Kernel.Enums;

/// <summary>ما تُجمع حسبه الأوراق المالية. القيم حتى 12 من repChequeOperations.</summary>
public enum ChequeGrouping
{
    /// <summary>الرقم المكتوب على الورقة</summary>
    ChequeNumber = 1,
    InternalFile = 2,
    ExternalFile = 3,
    Date = 4,
    /// <summary>تاريخ وصولها إلى حالتها الحالية</summary>
    StateDate = 5,
    FileDate = 6,
    IssuerName = 7,
    Bank = 8,
    CostCenter = 9,
    Account = 10,
    Direction = 11,
    DueDate = 12,
    Type = 13,
    State = 14,
    Currency = 15
}
