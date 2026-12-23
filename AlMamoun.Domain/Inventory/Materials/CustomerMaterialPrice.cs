namespace AlMamoun.Domain.Inventory.Materials;

/// <summary>آخر سعر للمادة عند الزبون. الجدول: cp000</summary>
public class CustomerMaterialPrice : AggregateRoot
{
    public decimal Price { get; private set; }
    public int Unit { get; private set; }  // Unity
    public Guid CustomerId { get; private set; }  // CustGUID
    public Guid MaterialId { get; private set; }  // MatGUID
    public decimal DiscountValue { get; private set; }  // DiscValue
    public decimal ExtraValue { get; private set; }
    public decimal CurrencyRate { get; private set; }  // CurrencyVal
    public Guid CurrencyId { get; private set; }  // CurrencyGUID
    public DateTime Date { get; private set; } = NoDate;

    private CustomerMaterialPrice() { }

    public CustomerMaterialPrice(Guid customerId, Guid materialId)
    {
        CustomerId = NotEmpty(customerId);
        MaterialId = NotEmpty(materialId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        decimal? price = null, int? unit = null, decimal? discountValue = null, decimal? extraValue = null,
        decimal? currencyRate = null, Guid? currencyId = null, DateTime? date = null)
    {
        Price = price ?? Price;
        Unit = unit ?? Unit;
        DiscountValue = discountValue ?? DiscountValue;
        ExtraValue = extraValue ?? ExtraValue;
        CurrencyRate = currencyRate ?? CurrencyRate;
        CurrencyId = currencyId ?? CurrencyId;
        Date = date ?? Date;
    }
}
