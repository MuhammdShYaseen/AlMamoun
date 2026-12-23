namespace AlMamoun.Domain.Offers;

/// <summary>مادة في العرض القديم. الجدول: sd000</summary>
public class LegacySpecialOfferItem : Entity
{
    public int Item { get; private set; }  // Item (float)
    public decimal Quantity { get; private set; }  // Qty
    public int Unit { get; private set; }  // Unity (float)
    public decimal Price { get; private set; }
    public string Notes { get; private set; } = string.Empty;
    public int PriceFlag { get; private set; }
    public decimal CurrencyRate { get; private set; }  // CurrencyVal
    public int PolicyType { get; private set; }
    public Guid ParentId { get; private set; }  // ParentGUID
    public Guid MaterialId { get; private set; }  // MatGUID
    public Guid CurrencyId { get; private set; }  // CurrencyGUID
    public bool Bonus { get; private set; }  // bBonus

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? item = null, decimal? quantity = null, int? unit = null, decimal? price = null, string? notes = null,
        int? priceFlag = null, decimal? currencyRate = null, int? policyType = null, Guid? materialId = null,
        Guid? currencyId = null, bool? bonus = null)
    {
        Item = item ?? Item;
        Quantity = quantity ?? Quantity;
        Unit = unit ?? Unit;
        Price = price ?? Price;
        Notes = Limit(notes, Notes, 250);
        PriceFlag = priceFlag ?? PriceFlag;
        CurrencyRate = currencyRate ?? CurrencyRate;
        PolicyType = policyType ?? PolicyType;
        MaterialId = materialId ?? MaterialId;
        CurrencyId = currencyId ?? CurrencyId;
        Bonus = bonus ?? Bonus;
    }

    internal void AttachTo(Guid parentId)
    {
        ParentId = parentId;
    }
}
