namespace AlMamoun.Domain.Cheques;

/// <summary>حسابات العملية على الورقة. الفارغ منها يعني "غير محدد"، فيُؤخذ مما قبله.</summary>
/// <param name="Cash">البنك أو الصندوق الذي يقبض أو يدفع.</param>
public sealed record ChequeAccounts(Guid Cash = default, Guid Collection = default, Guid Endorsement = default, Guid UnderDiscount = default, Guid Discount = default)
{
    public static ChequeAccounts Of(ChequeType type) => new(type.DefaultReceiveOrPayAccountId, type.DefaultCollectionAccountId, type.DefaultEndorseAccountId,
        type.DefaultUnderDiscountAccountId, type.DefaultDiscountAccountId);

    public static ChequeAccounts Of(ChequePortfolio portfolio) => new(portfolio.ReceivePayAccountId, portfolio.CollectionAccountId, portfolio.EndorsementAccountId,
        portfolio.UnderDiscountingAccountId, portfolio.DiscountingAccountId);

    /// <summary>المحدد في الأخرى يحل محل ما هنا.</summary>
    public ChequeAccounts Override(ChequeAccounts other) => new(First(other.Cash, Cash), First(other.Collection, Collection), First(other.Endorsement, Endorsement),
        First(other.UnderDiscount, UnderDiscount), First(other.Discount, Discount));

    private static Guid First(Guid first, Guid second) => first == Guid.Empty ? second : first;
}

/// <summary>ما يُسجّل مع الحدث في سجل الورقة. المصدر: prcCheque_History_Add.</summary>
/// <param name="ExchangeDifference">فرق سعر الصرف بالعملة الأساسية: موجب للربح.</param>
public sealed record ChequeMovement(
    Guid DebitAccountId, Guid CreditAccountId, Guid DebitCostCenterId = default, Guid CreditCostCenterId = default, decimal CurrencyRate = 0,
    decimal ExchangeDifference = 0, Guid EntryId = default, int EntryNumber = 0, JournalEntrySourceType? EntryType = null);
