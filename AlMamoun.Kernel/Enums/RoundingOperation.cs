namespace AlMamoun.Kernel.Enums;

/// <summary>ما يُفعل بالرصيد الصغير. القيم من repCustBalRound.</summary>
public enum RoundingOperation
{
    /// <summary>تقريبه إلى مضاعف مبلغ</summary>
    Round = 1,
    /// <summary>تصفيره إذا لم يتجاوز حداً</summary>
    Settle = 2
}
