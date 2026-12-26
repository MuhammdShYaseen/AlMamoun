namespace AlMamoun.Domain.Inventory.Costing;

/// <summary>الوسطي المتحرك. المصدر: prcBill_post و prcGetAvgPrice.</summary>
public static class AverageCost
{
    /// <summary>
    /// الوسطي بعد حركة تؤثر على الكلفة. الهدايا تزيد الكمية ولا تزيد القيمة. إذا كانت الكمية صفراً أو سالبة يبدأ الوسطي من جديد.
    /// </summary>
    /// <param name="direction">+1 للدخول و-1 للخروج.</param>
    public static decimal After(decimal stock, decimal average, int direction, decimal quantity, decimal bonus, decimal unitCost)
    {
        var moved = quantity + bonus;
        if (stock <= 0)
            return moved > 0 && quantity * unitCost > 0 ? quantity * unitCost / moved : average;
        var value = average * stock + direction * quantity * unitCost;
        var newStock = stock + direction * moved;
        return value > 0 && newStock > 0 ? value / newStock : average;
    }

    /// <param name="movements">حركات مادة واحدة مرتبة.</param>
    public static decimal Of(IEnumerable<StockMovement> movements)
    {
        var (stock, average) = (0m, 0m);
        foreach (var m in movements)
        {
            if (m.AffectsCost)
                average = After(stock, average, m.Direction, m.Quantity, m.Bonus, m.UnitCost);
            stock += m.Direction * m.Moved;
        }
        return average;
    }

    /// <summary>صافي قيمة المشتريات على كميتها مع الهدايا. المصدر: prcCallPricesProcs2، الطريقة 130.</summary>
    public static decimal OfPurchases(IReadOnlyCollection<StockMovement> movements)
    {
        var purchases = movements.Where(m => m.IsPurchase).ToList();
        var quantity = purchases.Sum(m => m.Moved);
        return quantity == 0 ? 0 : purchases.Sum(m => m.Quantity * (m.UnitPrice - m.UnitDiscount + m.UnitExtra)) / quantity;
    }

    /// <summary>وسطي الشراء في مدة، أو قبلها إذا لم يكن فيها شراء. المصدر: prcMatHistoricalCost.</summary>
    /// <param name="movements">حركات مادة واحدة.</param>
    public static (decimal Price, bool IsOutOfRange) Historical(IReadOnlyCollection<StockMovement> movements, DateTime from)
    {
        var costing = movements.Where(m => m.AffectsCost).ToList();
        var inRange = costing.FindAll(m => m.Date >= from);
        var used = inRange.Count > 0 ? inRange : costing;
        var quantity = used.Sum(m => m.Direction * m.Moved);
        var value = used.Sum(m => m.Direction * m.Quantity * (m.UnitPrice
            - (m.DiscountAffectsCost || m.DiscountAffectsProfit ? m.UnitDiscount : 0) + (m.ExtraAffectsCost || m.ExtraAffectsProfit ? m.UnitExtra : 0)));
        return (quantity == 0 ? 0 : value / quantity, inRange.Count == 0);
    }
}
