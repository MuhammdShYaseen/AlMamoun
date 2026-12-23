namespace AlMamoun.Domain.Distribution.Discounts;

/// <summary>ميزانية العرض لموزع. الجدول: DistPromotionsBudget000</summary>
public class PromotionBudget : Entity
{
    public int Number { get; private set; }
    public Guid ParentId { get; private set; }  // ParentGUID
    public Guid DistributorId { get; private set; }  // DistributorGUID
    public decimal Quantity { get; private set; }  // Qty
    public decimal RealPromQuantity { get; private set; }  // RealPromQty

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        Guid? distributorId = null, decimal? quantity = null, decimal? realPromQuantity = null)
    {
        DistributorId = distributorId ?? DistributorId;
        Quantity = quantity ?? Quantity;
        RealPromQuantity = realPromQuantity ?? RealPromQuantity;
    }

    internal void AttachTo(Guid parentId, int number)
    {
        ParentId = parentId;
        Number = number;
    }
}
