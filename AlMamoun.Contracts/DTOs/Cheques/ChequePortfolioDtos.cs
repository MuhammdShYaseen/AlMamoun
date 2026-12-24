namespace AlMamoun.Contracts.DTOs.Cheques;

/// <summary>
/// محفظة أوراق مالية: مجموعة حسابات تُستعمل معاً، مثل حسابات بنك واحد. ليس للمحفظة اسم، وتُعرف برقمها.
/// في التعديل: الحقل الذي لا يُرسل يبقى كما هو.
/// </summary>
public sealed record ChequePortfolioRequest
{
    /// <summary>أوراق القبض</summary>
    public Guid? ReceivableAccountId { get; init; }
    /// <summary>أوراق الدفع</summary>
    public Guid? PayableAccountId { get; init; }
    /// <summary>البنك أو الصندوق الذي يقبض أو يدفع</summary>
    public Guid? CashAccountId { get; init; }
    /// <summary>أوراق مظهّرة</summary>
    public Guid? EndorsementAccountId { get; init; }
    /// <summary>أوراق برسم التحصيل</summary>
    public Guid? CollectionAccountId { get; init; }
    /// <summary>أوراق مرسلة للخصم</summary>
    public Guid? UnderDiscountAccountId { get; init; }
    /// <summary>أوراق مخصومة</summary>
    public Guid? DiscountAccountId { get; init; }
}

public sealed record ChequePortfolioResponse(
    Guid Id, int Number, Guid ReceivableAccountId, Guid PayableAccountId, Guid CashAccountId,
    Guid EndorsementAccountId, Guid CollectionAccountId, Guid UnderDiscountAccountId, Guid DiscountAccountId);
