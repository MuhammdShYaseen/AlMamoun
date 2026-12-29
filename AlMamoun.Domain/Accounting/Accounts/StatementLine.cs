namespace AlMamoun.Domain.Accounting.Accounts;

/// <summary>
/// أسطر القوائم المالية التي تُصنّف فيها الحسابات، ورقم كل منها هو Account.IncomeType، واسمه في StatementRowKind.
/// المصدر: repGetIncomeMenue و repOwnersEquityMenue و repBalanceSheetMenue، والنشاط النقدي من repCashFlow.
/// </summary>
public sealed record StatementLine(int Number, FinancialStatement Statement, CashFlowActivity Activity)
{
    public static readonly IReadOnlyList<StatementLine> All =
    [
        .. Enumerable.Range(1, 7).Select(n => new StatementLine(n, FinancialStatement.Income, CashFlowActivity.None)),
        .. Enumerable.Range(8, 4).Select(n => new StatementLine(n, FinancialStatement.Equity, CashFlowActivity.Financing)),
        new(12, FinancialStatement.FinancialPosition, CashFlowActivity.Investing),
        new(13, FinancialStatement.FinancialPosition, CashFlowActivity.Operating),
        new(14, FinancialStatement.FinancialPosition, CashFlowActivity.Operating),
        new(15, FinancialStatement.FinancialPosition, CashFlowActivity.Cash),
        new(16, FinancialStatement.FinancialPosition, CashFlowActivity.Financing),
        new(17, FinancialStatement.FinancialPosition, CashFlowActivity.Operating)
    ];

    public static StatementLine? Find(int number) => All.FirstOrDefault(l => l.Number == number);

    /// <summary>لماذا لا يظهر حساب في القوائم، أو null إذا كان يظهر.</summary>
    /// <param name="statement">القائمة التي يمثلها حسابه الختامي، أو null إذا لم يكن له حساب ختامي.</param>
    /// <param name="number">سطره في القوائم.</param>
    public static UnclassifiedReason? FindUnclassifiedReason(FinancialStatement? statement, int number) =>
        statement is null ? UnclassifiedReason.NoFinalAccount
        : statement == FinancialStatement.None ? UnclassifiedReason.FinalAccountHasNoStatement
        : Find(number) is not { } line ? UnclassifiedReason.NoLine
        : line.Statement != statement ? UnclassifiedReason.LineOfAnotherStatement
        : null;
}
