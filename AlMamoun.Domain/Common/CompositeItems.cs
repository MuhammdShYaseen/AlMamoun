namespace AlMamoun.Domain.Common;

/// <summary>قواعد فروع البطاقات التجميعية والتوزيعية: الحسابات، ومراكز الكلفة، والمستودعات.</summary>
public static class CompositeItems
{
    /// <param name="isDistributive">البطاقة التوزيعية توزع كامل المبلغ، فمجموع نسبها 100.</param>
    /// <param name="itemsOf">فروع أي بطاقة أخرى، لمنع أن تحتوي البطاقة على نفسها.</param>
    public static void EnsureValid(
        CardEntity card, IReadOnlyCollection<(Guid Id, decimal Ratio)> items, bool isDistributive, Func<Guid, IEnumerable<Guid>> itemsOf)
    {
        if (items.Select(i => i.Id).Distinct().Count() != items.Count)
            throw new DomainException("CompositeItems", Messages.CompositeItemDuplicated, card);

        if (Hierarchy.Expand(items.Select(i => i.Id), itemsOf).Any(i => i.Id == card.Id))
            throw new DomainException("CompositeItems", Messages.CompositeItemCycle, card);

        if (isDistributive)
            EnsureRatios(card, [.. items.Select(i => i.Ratio)]);
    }

    public static void EnsureRatios(CardEntity card, IReadOnlyCollection<decimal> ratios)
    {
        var total = ratios.Sum();
        if (ratios.Any(r => r <= 0) || Math.Abs(total - 100) > Tolerance.Price)
            throw new DomainException("DistributionRatio", Messages.DistributionRatioTotal, card, total);
    }
}
