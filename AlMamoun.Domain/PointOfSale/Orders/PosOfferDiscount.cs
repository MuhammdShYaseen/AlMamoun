namespace AlMamoun.Domain.PointOfSale.Orders;

/// <summary>حسم عرض حسب قيمة الطلب. الجدول: POSOfferDiscount000</summary>
public class PosOfferDiscount : AggregateRoot
{
    public int Number { get; private set; }
    public DateTime StartDate { get; private set; } = NoDate;
    public string OfferDiscountName { get; private set; } = string.Empty;  // OfferDiscName
    public string OfferLatinName { get; private set; } = string.Empty;
    public DateTime EndDate { get; private set; } = NoDate;
    public string Notes { get; private set; } = string.Empty;
    public decimal BeginValue { get; private set; }
    public decimal EndValue { get; private set; }
    public int DiscountType { get; private set; }  // DiscType
    public decimal DiscountValue { get; private set; }  // DiscValue
    public int Security { get; private set; }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, DateTime? startDate = null, string? offerDiscountName = null,
        string? offerLatinName = null, DateTime? endDate = null, string? notes = null, decimal? beginValue = null,
        decimal? endValue = null, int? discountType = null, decimal? discountValue = null, int? security = null)
    {
        Number = number ?? Number;
        StartDate = startDate ?? StartDate;
        OfferDiscountName = Limit(offerDiscountName, OfferDiscountName, 250);
        OfferLatinName = Limit(offerLatinName, OfferLatinName, 250);
        EndDate = endDate ?? EndDate;
        Notes = Limit(notes, Notes, 250);
        BeginValue = beginValue ?? BeginValue;
        EndValue = endValue ?? EndValue;
        DiscountType = discountType ?? DiscountType;
        DiscountValue = discountValue ?? DiscountValue;
        Security = security ?? Security;
    }
}
