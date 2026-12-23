namespace AlMamoun.Domain.Distribution.Commissions;

/// <summary>نقاط حسب نسبة التحقيق. الجدول: DistPrPoint000</summary>
public class CommissionPointRange : AggregateRoot
{
    public int RatioFrom { get; private set; }  // PrFrom
    public int RatioTo { get; private set; }  // PrTo
    public decimal Points { get; private set; }  // POINT

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(int? ratioFrom = null, int? ratioTo = null, decimal? points = null)
    {
        RatioFrom = ratioFrom ?? RatioFrom;
        RatioTo = ratioTo ?? RatioTo;
        Points = points ?? Points;
    }
}
