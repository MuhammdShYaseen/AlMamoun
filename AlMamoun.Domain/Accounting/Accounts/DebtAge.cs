namespace AlMamoun.Domain.Accounting.Accounts;

/// <summary>عمر دين مرحّل من ملف سابق. الجدول: Ages000</summary>
public class DebtAge : AggregateRoot
{
    public Guid ReferenceId { get; private set; }  // RefGUID
    public DateTime Date { get; private set; } = NoDate;
    public decimal Value { get; private set; }  // Val
    public Guid CurrencyId { get; private set; }  // CurrencyGUID
    public decimal CurrencyRate { get; private set; }  // CurrencyVal
    public int Type { get; private set; }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        Guid? referenceId = null, DateTime? date = null, decimal? value = null, Guid? currencyId = null,
        decimal? currencyRate = null, int? type = null)
    {
        ReferenceId = referenceId ?? ReferenceId;
        Date = date ?? Date;
        Value = value ?? Value;
        CurrencyId = currencyId ?? CurrencyId;
        CurrencyRate = currencyRate ?? CurrencyRate;
        Type = type ?? Type;
    }
}
