namespace AlMamoun.Domain.Inventory.Costing;

/// <summary>حدود كمية مادة أو عدة مواد. الصفر يعني أن الحد غير محدد. المصدر: repMatOverflow و repInOutMatTerms.</summary>
public readonly record struct StockLimits(decimal Low, decimal High, decimal Order)
{
    public static StockLimits operator +(StockLimits a, StockLimits b) => new(a.Low + b.Low, a.High + b.High, a.Order + b.Order);

    /// <summary>بُعد الكمية عن الحد، أو null إذا لم تتجاوزه. عند None وBetween صفر.</summary>
    /// <param name="from">القيمة الدنيا في AboveValue وBetween.</param>
    /// <param name="to">القيمة العليا في BelowValue وBetween.</param>
    public decimal? Excess(StockLimitCheck check, decimal quantity, decimal from, decimal to) => check switch
    {
        StockLimitCheck.AboveHighLimit => High != 0 && quantity > High ? quantity - High : null,
        StockLimitCheck.BelowLowLimit => Low != 0 && quantity < Low ? quantity - Low : null,
        StockLimitCheck.BelowOrderLimit => Order != 0 && quantity < Order ? quantity - Order : null,
        StockLimitCheck.AboveValue => quantity > from ? quantity - from : null,
        StockLimitCheck.BelowValue => quantity < to ? quantity - to : null,
        StockLimitCheck.Between => quantity >= from && quantity <= to ? 0 : null,
        _ => 0
    };

    /// <summary>متوسط المبيع في اليوم أو الأسبوع أو غيرهما. المدة أيامها بين التاريخين، ويوم واحد على الأقل.</summary>
    public static decimal AveragePerPeriod(decimal sold, DateTime from, DateTime to, ReportPeriod period) =>
        sold * DaysOf(period) / Math.Max((to.Date - from.Date).Days, 1);

    private static int DaysOf(ReportPeriod period) => period switch
    {
        ReportPeriod.Weekly => 7,
        ReportPeriod.Monthly => 30,
        ReportPeriod.Quarterly => 91,
        ReportPeriod.Yearly => 365,
        _ => 1
    };
}
