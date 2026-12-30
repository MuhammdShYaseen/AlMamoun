namespace AlMamoun.Kernel.Enums;

/// <summary>الحساب الذي توضع فيه قيمة الورقة في كل مرحلة. الأرقام من AccountPortfolioCheque.</summary>
public enum ChequeAccountKind
{
    /// <summary>أوراق القبض</summary>
    Receivable = 1,
    /// <summary>أوراق الدفع</summary>
    Payable = 2,
    UnderDiscounting = 3,
    Discounting = 4,
    Collection = 5,
    Endorsement = 6
}
