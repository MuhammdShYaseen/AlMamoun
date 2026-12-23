namespace AlMamoun.Domain.PointOfSale.Payments;

/// <summary>فئة شيك أو قسيمة. الجدول: POSCheckItem000</summary>
public class PosChequeItem : AggregateRoot
{
    public int Number { get; private set; }  // Number (float)
    public Guid CheckId { get; private set; }  // CheckID
    public int Used { get; private set; }
    public Guid CurrencyId { get; private set; }  // CurID
    public decimal CurrencyRate { get; private set; }  // CurVal
    public Guid ParentId { get; private set; }  // ParentID

    private PosChequeItem() { }

    public PosChequeItem(Guid parentId)
    {
        ParentId = NotEmpty(parentId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, Guid? checkId = null, int? used = null, Guid? currencyId = null,
        decimal? currencyRate = null)
    {
        Number = number ?? Number;
        CheckId = checkId ?? CheckId;
        Used = used ?? Used;
        CurrencyId = currencyId ?? CurrencyId;
        CurrencyRate = currencyRate ?? CurrencyRate;
    }
}
