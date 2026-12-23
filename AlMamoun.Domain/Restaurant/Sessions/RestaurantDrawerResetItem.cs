namespace AlMamoun.Domain.Restaurant.Sessions;

/// <summary>مبلغ بعملة في التصفير. الجدول: RestResetDrawerItem000</summary>
public class RestaurantDrawerResetItem : Entity
{
    public int Number { get; private set; }  // Number (float)
    public Guid ParentId { get; private set; }  // ParentID
    public decimal Value { get; private set; }
    public decimal Paid { get; private set; }
    public decimal Recycled { get; private set; }
    public Guid CurrencyId { get; private set; }  // CurrencyID
    public decimal CurrencyRate { get; private set; }  // CurrencyValue

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        decimal? value = null, decimal? paid = null, decimal? recycled = null, Guid? currencyId = null,
        decimal? currencyRate = null)
    {
        Value = value ?? Value;
        Paid = paid ?? Paid;
        Recycled = recycled ?? Recycled;
        CurrencyId = currencyId ?? CurrencyId;
        CurrencyRate = currencyRate ?? CurrencyRate;
    }

    internal void AttachTo(Guid parentId, int number)
    {
        ParentId = parentId;
        Number = number;
    }
}
