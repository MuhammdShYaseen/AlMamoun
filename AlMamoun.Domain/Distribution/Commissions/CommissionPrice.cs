namespace AlMamoun.Domain.Distribution.Commissions;

/// <summary>سعر نقطة العمولة. الجدول: DistCommissionPrice000</summary>
public class CommissionPrice : AggregateRoot
{
    public Guid HierarchyTypeId { get; private set; }  // HtGuid
    public decimal PointFrom { get; private set; }
    public decimal Price { get; private set; }
    public Guid CurrencyId { get; private set; }  // CurrencyGuid
    public decimal CurrencyRate { get; private set; }  // CurrencyVal
    public Guid PeriodId { get; private set; }  // PeriodGuid

    private CommissionPrice() { }

    public CommissionPrice(Guid periodId)
    {
        PeriodId = NotEmpty(periodId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        Guid? hierarchyTypeId = null, decimal? pointFrom = null, decimal? price = null, Guid? currencyId = null,
        decimal? currencyRate = null)
    {
        HierarchyTypeId = hierarchyTypeId ?? HierarchyTypeId;
        PointFrom = pointFrom ?? PointFrom;
        Price = price ?? Price;
        CurrencyId = currencyId ?? CurrencyId;
        CurrencyRate = currencyRate ?? CurrencyRate;
    }
}
