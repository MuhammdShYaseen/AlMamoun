using AlMamoun.Domain.Billing.Bills;

namespace AlMamoun.Application.Settings;

/// <summary>قلم مع فاتورته، لأن شروط الفواتير تُطبَّق على الاثنين معاً. المصدر: vwbubi.</summary>
internal sealed class BillLine
{
    public required Bill Bill { get; init; }
    public required BillItem Item { get; init; }

    public static IQueryable<BillLine> Of(IQueryable<Bill> bills) =>
        from b in bills.IgnoreAutoIncludes()
        from i in b.Items
        select new BillLine { Bill = b, Item = i };
}
