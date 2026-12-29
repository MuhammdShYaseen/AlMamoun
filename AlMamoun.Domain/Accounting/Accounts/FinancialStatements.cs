namespace AlMamoun.Domain.Accounting.Accounts;

/// <summary>صف محسوب في قائمة مالية.</summary>
/// <param name="AccountId">للحساب التصحيحي وحده.</param>
public readonly record struct StatementFigure(StatementRowKind Kind, decimal Amount, Guid AccountId = default);

/// <summary>أثر حساب تصحيحي في التدفقات النقدية: مبلغه في الأنشطة التشغيلية، وعكسه في وجهته.</summary>
public readonly record struct CashCorrection(Guid AccountId, decimal OperatingAmount, CorrectiveDestination Destination);

/// <summary>
/// صفوف القوائم المالية بترتيبها، من أرصدة أسطرها. الأرصدة تأتي كلها مدين ناقص دائن.
/// المصدر: repGetIncomeMenue و repOwnersEquityMenue و repBalanceSheetMenue و repCashFlow. الصفوف المجموعة كانت تُحسب في شاشات الأصل.
/// </summary>
public static class FinancialStatements
{
    private static readonly int[] IncomeLines = [.. Lines(FinancialStatement.Income)];

    private static IEnumerable<int> Lines(FinancialStatement statement) => StatementLine.All.Where(l => l.Statement == statement).Select(l => l.Number);

    /// <summary>موجب للربح وسالب للخسارة.</summary>
    public static decimal NetProfit(Func<int, decimal> balanceOf) => -IncomeLines.Sum(balanceOf);

    /// <summary>قائمة الدخل: الإيراد موجب والمصروف سالب.</summary>
    public static List<StatementFigure> Income(Func<int, decimal> balanceOf)
    {
        var rows = new Builder(n => -balanceOf(n));
        var netSales = rows.Line(StatementRowKind.SalesRevenue) + rows.Line(StatementRowKind.SalesReturns) + rows.Line(StatementRowKind.DiscountsAndGifts);
        rows.Add(StatementRowKind.NetSales, netSales);
        var gross = netSales + rows.Line(StatementRowKind.CostOfGoodsSold);
        rows.Add(StatementRowKind.GrossProfit, gross);
        var expenses = rows.Line(StatementRowKind.AdministrativeExpenses) + rows.Line(StatementRowKind.SellingExpenses);
        rows.Add(StatementRowKind.TotalExpenses, expenses);
        rows.Add(StatementRowKind.OperatingProfit, gross + expenses);
        rows.Add(StatementRowKind.NetProfit, gross + expenses + rows.Line(StatementRowKind.NonOperating));
        return rows.Rows;
    }

    /// <summary>حقوق الملكية: الدائن موجب، والمسحوبات سالبة.</summary>
    public static List<StatementFigure> Equity(Func<int, decimal> balanceOf)
    {
        var rows = new Builder(n => -balanceOf(n));
        var invested = rows.Line(StatementRowKind.Capital) + rows.Line(StatementRowKind.RetainedEarnings) + rows.Line(StatementRowKind.AdditionalCapital);
        var profit = NetProfit(balanceOf);
        rows.Add(StatementRowKind.NetProfit, profit);
        rows.Add(StatementRowKind.EquityInvestments, invested + profit);
        rows.Add(StatementRowKind.NetEquity, invested + profit + rows.Line(StatementRowKind.Withdrawals));
        return rows.Rows;
    }

    /// <summary>المركز المالي: الموجودات المدينة موجبة، والمطاليب وحقوق الملكية الدائنة موجبة أيضاً، فيتساوى المجموعان.</summary>
    /// <param name="withEquity">يفصّل صفوف حقوق الملكية قبل مجموعها.</param>
    public static List<StatementFigure> Position(Func<int, decimal> balanceOf, bool withEquity)
    {
        var assets = new Builder(balanceOf);
        var netFixed = assets.Line(StatementRowKind.FixedAssets) + assets.Line(StatementRowKind.AccumulatedDepreciation);
        assets.Add(StatementRowKind.NetFixedAssets, netFixed);
        var current = assets.Line(StatementRowKind.NonCashCurrentAssets) + assets.Line(StatementRowKind.Cash);
        assets.Add(StatementRowKind.CurrentAssets, current);
        assets.Add(StatementRowKind.TotalAssets, netFixed + current);

        var credits = new Builder(n => -balanceOf(n));
        var liabilities = credits.Line(StatementRowKind.LongTermLiabilities) + credits.Line(StatementRowKind.CurrentLiabilities);
        credits.Add(StatementRowKind.TotalLiabilities, liabilities);
        var equity = Equity(balanceOf);
        credits.Rows.AddRange(withEquity ? equity : equity[^1..]);
        credits.Add(StatementRowKind.LiabilitiesAndEquity, liabilities + equity[^1].Amount);
        return [.. assets.Rows, .. credits.Rows];
    }

    /// <summary>التدفقات النقدية بالطريقة غير المباشرة. كل مبلغ موجب يزيد النقد.</summary>
    /// <param name="profit">صافي ربح المدة.</param>
    /// <param name="startOf">رصيد السطر في أول المدة.</param>
    /// <param name="endOf">رصيده في آخرها.</param>
    public static List<StatementFigure> CashFlow(
        decimal profit, Func<int, decimal> startOf, Func<int, decimal> endOf, IReadOnlyCollection<CashCorrection> corrections)
    {
        var rows = new Builder(n => startOf(n) - endOf(n));
        rows.Add(StatementRowKind.NetProfit, profit);
        var operating = profit + Activity(CashFlowActivity.Operating, corrections.Select(c => (c.AccountId, c.OperatingAmount)));
        rows.Add(StatementRowKind.OperatingCash, operating);
        var investing = Activity(CashFlowActivity.Investing, MovedTo(CorrectiveDestination.Investing));
        rows.Add(StatementRowKind.InvestingCash, investing);
        var financing = Activity(CashFlowActivity.Financing, MovedTo(CorrectiveDestination.Financing));
        rows.Add(StatementRowKind.FinancingCash, financing);
        rows.Add(StatementRowKind.NetCashChange, operating + investing + financing);
        rows.Add(StatementRowKind.CashAtStart, startOf((int)StatementRowKind.Cash));
        rows.Add(StatementRowKind.CashAtEnd, endOf((int)StatementRowKind.Cash));
        return rows.Rows;

        IEnumerable<(Guid, decimal)> MovedTo(CorrectiveDestination destination) =>
            corrections.Where(c => c.Destination == destination).Select(c => (c.AccountId, -c.OperatingAmount));

        decimal Activity(CashFlowActivity activity, IEnumerable<(Guid AccountId, decimal Amount)> moved)
        {
            var total = StatementLine.All.Where(l => l.Activity == activity).Sum(l => rows.Line((StatementRowKind)l.Number));
            foreach (var (accountId, amount) in moved)
            {
                rows.Rows.Add(new StatementFigure(StatementRowKind.Corrective, amount, accountId));
                total += amount;
            }
            return total;
        }
    }

    private sealed class Builder(Func<int, decimal> amountOf)
    {
        public List<StatementFigure> Rows { get; } = [];

        public decimal Line(StatementRowKind kind)
        {
            var amount = amountOf((int)kind);
            Add(kind, amount);
            return amount;
        }

        public void Add(StatementRowKind kind, decimal amount) => Rows.Add(new StatementFigure(kind, amount));
    }
}
