namespace AlMamoun.Domain.Inventory.Costing;

/// <summary>الوسطي المرجح الثابت لفترة: سعر واحد لكل حركات الفترة. المصدر: fnCalcOutbalanceAveragePrice.</summary>
public static class PeriodAverage
{
    /// <param name="movements">حركات مادة واحدة في الفترة.</param>
    /// <param name="openingQuantity">الكمية قبل الفترة.</param>
    /// <param name="previousPrice">سعر الفترة السابقة، أو null إذا لم يُحسب.</param>
    /// <param name="recostTypeIds">نمطا بطاقة التكليف: يُهملان إذا كان في الفترة شراء.</param>
    /// <param name="hasPurchases">هل في الفترة أي فاتورة أخرى تؤثر على الكلفة، لأي مادة؟</param>
    /// <remarks>الهدايا تُحسب بسعر القلم، وحسم الفاتورة كلها لا يدخل: هكذا تُحسب الأسعار المخزّنة في القاعدة الأصلية.</remarks>
    public static decimal Of(
        IEnumerable<StockMovement> movements, decimal openingQuantity, decimal? previousPrice, IReadOnlyCollection<Guid> recostTypeIds,
        bool hasPurchases)
    {
        var used = movements.Where(m => m.AffectsCost && !(hasPurchases && recostTypeIds.Contains(m.BillTypeId))).ToList();
        var value = openingQuantity * (previousPrice ?? 0) + used.Sum(m => m.Direction * (m.UnitPrice * m.Moved
            - (m.DiscountAffectsCost ? m.ItemDiscount : 0) + (m.ExtraAffectsCost ? m.ItemExtra : 0)));
        var quantity = openingQuantity + used.Sum(m => m.Direction * m.Moved);
        var price = quantity == 0 ? value : value / quantity;
        return price == 0 ? previousPrice ?? 0 : price;
    }
}
