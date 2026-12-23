namespace AlMamoun.Domain.Restaurant.Sessions;

/// <summary>حركة نقدية في المطعم. الجدول: RestEntry000</summary>
public class RestaurantCashEntry : AggregateRoot
{
    public int Number { get; private set; }
    public int Type { get; private set; }
    public Guid AccountId { get; private set; }  // AccID
    public Guid CashId { get; private set; }  // CashID
    public Guid CurrencyId { get; private set; }  // CurrencyID
    public decimal Equal { get; private set; }
    public decimal Value { get; private set; }
    public int Security { get; private set; }
    public DateTime Date { get; private set; } = NoDate;
    public string Note { get; private set; } = string.Empty;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, int? type = null, Guid? accountId = null, Guid? cashId = null, Guid? currencyId = null,
        decimal? equal = null, decimal? value = null, int? security = null, DateTime? date = null, string? note = null)
    {
        Number = number ?? Number;
        Type = type ?? Type;
        AccountId = accountId ?? AccountId;
        CashId = cashId ?? CashId;
        CurrencyId = currencyId ?? CurrencyId;
        Equal = equal ?? Equal;
        Value = value ?? Value;
        Security = security ?? Security;
        Date = date ?? Date;
        Note = Limit(note, Note, 250);
    }
}
