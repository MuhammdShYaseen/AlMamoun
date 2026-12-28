namespace AlMamoun.Domain.Orders;

/// <summary>
/// ما ينقص من مادة لتغطية طلبيات البيع المفتوحة كلها. المصدر: prcCalculateUnavailableQuantity.
/// </summary>
/// <param name="demand">ما بقي من طلبيات البيع.</param>
/// <param name="supply">الموجود في المستودعات، وما بقي من طلبيات الشراء، وما في خطط شراء لم تُولَّد طلبيتها.</param>
public sealed class MaterialNeed(decimal demand, decimal supply)
{
    private decimal _covered = supply;

    public decimal Shortage => Math.Max(0, demand - _covered);

    /// <summary>ما يُشترى لقلم لا يزيد على ما بقي منه، ويُحسب متوفراً للأقلام بعده.</summary>
    public decimal TakeFor(decimal remaining)
    {
        var quantity = Math.Clamp(demand - _covered, 0, Math.Max(0, remaining));
        _covered += quantity;
        return quantity;
    }
}
