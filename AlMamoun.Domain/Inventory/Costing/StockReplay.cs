using AlMamoun.Kernel.Rules;

namespace AlMamoun.Domain.Inventory.Costing;

/// <summary>حال مادة بعد إعادة كل حركاتها من البداية. المصدر: prcBill_rePost.</summary>
/// <param name="MaxPrice">أعلى سعر في الأنماط التي تغيّر آخر سعر.</param>
/// <param name="LastPriced">الحركة التي تعطي آخر سعر، أو null.</param>
/// <param name="Costs">الوسطي بعد كل قلم.</param>
/// <param name="Profits">ربح كل قلم.</param>
/// <param name="Shortages">إخراج جعل الكمية سالبة، والكمية بعده.</param>
public sealed record StockReplay(
    decimal Quantity, decimal AveragePrice, decimal MaxPrice, StockMovement? LastPriced, IReadOnlyDictionary<Guid, decimal> Costs,
    IReadOnlyDictionary<Guid, decimal> Profits, IReadOnlyList<(StockMovement Movement, decimal Quantity)> Shortages)
{
    /// <param name="movements">حركات مادة واحدة مرتبة.</param>
    /// <param name="average">الوسطي قبل أول حركة تؤثر على الكلفة.</param>
    public static StockReplay Of(IReadOnlyCollection<StockMovement> movements, decimal average = 0)
    {
        var stock = 0m;
        var costs = new Dictionary<Guid, decimal>();
        var profits = new Dictionary<Guid, decimal>();
        var shortages = new List<(StockMovement, decimal)>();
        foreach (var m in movements)
        {
            if (m.AffectsCost)
                average = AverageCost.After(stock, average, m.Direction, m.Quantity, m.Bonus, m.UnitCost);
            stock += m.Direction * m.Moved;
            costs[m.ItemId] = average;
            profits[m.ItemId] = m.ProfitAt(average);
            // المناقلة تنقص المجموع لحظة بين فاتورتيها
            if (!m.IsInput && !m.IsTransfer && stock < -Tolerance.Quantity)
                shortages.Add((m, stock));
        }
        var priced = movements.Where(m => m.AffectsLastPrice && m.UnitPrice != 0).ToList();
        return new StockReplay(stock, average, priced.Select(m => m.UnitPrice).DefaultIfEmpty().Max(),
            priced.OrderBy(m => m.Date).ThenBy(m => m.SortFlag).ThenBy(m => m.BillNumber).ThenBy(m => m.ItemNumber).LastOrDefault(), costs, profits, shortages);
    }
}
