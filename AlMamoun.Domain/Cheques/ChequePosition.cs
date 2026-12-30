namespace AlMamoun.Domain.Cheques;

/// <summary>ما يجب أن يكون للورقة على أحد حسابات المحافظ في يوم. المصدر: CheckPortfolioReport و GetCheques.</summary>
/// <param name="Amount">بالعملة الأساسية: موجب للمدين وسالب للدائن.</param>
public sealed record ChequePosition(ChequeAccountKind Kind, Guid AccountId, decimal Amount)
{
    /// <summary>
    /// مواضع قيمة الورقة في نهاية يوم. المظهّرة تبقى في أوراق القبض ويقابلها حساب التظهير، والمخصومة تبقى برسم الخصم ويقابلها حساب الخصم،
    /// حتى يُعرف مصيرها. الأصل يطرح من المقبوضة جزئياً كل دفعاتها، وهنا ما قُبض حتى ذلك اليوم.
    /// </summary>
    public static IReadOnlyList<ChequePosition> Of(Cheque cheque, ChequeType type, DateTime until)
    {
        var past = cheque.History.Where(h => h.Date.Date <= until.Date).OrderBy(h => h.Number).ToList();
        if (past.Count == 0)
            return [];
        var accounts = past.Where(h => h.EventNumber != ChequeEvent.Edit)
            .Aggregate(ChequeAccounts.Of(type), (known, h) => ChequeEntryGenerator.AccountsOf(h, known, cheque.Direction));
        var held = ChequeEntryGenerator.PortfolioOf(cheque, type);
        var value = cheque.Value;
        var remaining = value - cheque.Collections.Where(c => c.Date.Date <= until.Date).Sum(c => c.Value);
        if (cheque.Direction == ChequeDirection.Paid)
            return past[^1].State is ChequeState.Pending or ChequeState.PartiallySettled ? [new(ChequeAccountKind.Payable, held, -remaining)] : [];
        return past[^1].State switch
        {
            ChequeState.Pending or ChequeState.PartiallySettled => [new(ChequeAccountKind.Receivable, held, remaining)],
            ChequeState.Endorsed => [new(ChequeAccountKind.Receivable, held, value), new(ChequeAccountKind.Endorsement, accounts.Endorsement, -value)],
            ChequeState.UnderCollection => [new(ChequeAccountKind.Collection, accounts.Collection, value)],
            ChequeState.UnderDiscounting => [new(ChequeAccountKind.UnderDiscounting, accounts.UnderDiscount, value)],
            ChequeState.Discounted => [new(ChequeAccountKind.UnderDiscounting, accounts.UnderDiscount, value), new(ChequeAccountKind.Discounting, accounts.Discount, -value)],
            _ => []
        };
    }

    /// <summary>حسابات المحافظ في النمط، ولو لم تكن فيها ورقة.</summary>
    public static IEnumerable<(ChequeAccountKind Kind, Guid AccountId)> AccountsOf(ChequeType type) =>
        WithoutEmpty((ChequeAccountKind.Receivable, type.DefaultReceiveAccountId), (ChequeAccountKind.Payable, type.DefaultPayAccountId),
            (ChequeAccountKind.UnderDiscounting, type.DefaultUnderDiscountAccountId), (ChequeAccountKind.Discounting, type.DefaultDiscountAccountId),
            (ChequeAccountKind.Collection, type.DefaultCollectionAccountId), (ChequeAccountKind.Endorsement, type.DefaultEndorseAccountId));

    public static IEnumerable<(ChequeAccountKind Kind, Guid AccountId)> AccountsOf(ChequePortfolio portfolio) =>
        WithoutEmpty((ChequeAccountKind.Receivable, portfolio.ReceiveAccountId), (ChequeAccountKind.Payable, portfolio.PayAccountId),
            (ChequeAccountKind.UnderDiscounting, portfolio.UnderDiscountingAccountId), (ChequeAccountKind.Discounting, portfolio.DiscountingAccountId),
            (ChequeAccountKind.Collection, portfolio.CollectionAccountId), (ChequeAccountKind.Endorsement, portfolio.EndorsementAccountId));

    private static IEnumerable<(ChequeAccountKind, Guid)> WithoutEmpty(params (ChequeAccountKind Kind, Guid AccountId)[] all) => all.Where(a => a.AccountId != Guid.Empty);
}
