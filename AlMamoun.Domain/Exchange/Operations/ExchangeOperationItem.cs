namespace AlMamoun.Domain.Exchange.Operations;

/// <summary>عملة في عملية الصرافة. الجدول: TrnExchangeDetail000</summary>
public class ExchangeOperationItem : Entity
{
    public int Number { get; private set; }
    public Guid CurrencyId { get; private set; }  // CurrencyGuid
    public Guid ExchangeId { get; private set; }  // ExchangeGuid
    public decimal CurrencyRate { get; private set; }  // CurrencyVal
    public decimal CurrencyAverage { get; private set; }  // CurrencyAvg
    public decimal Amount { get; private set; }
    public Guid AccountId { get; private set; }  // AccGuid
    public DateTime Date { get; private set; } = NoDate;
    public int Type { get; private set; }
    public int InternalNumber { get; private set; }

    private ExchangeOperationItem() { }

    public ExchangeOperationItem(Guid currencyId)
    {
        CurrencyId = NotEmpty(currencyId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        decimal? currencyRate = null, decimal? currencyAverage = null, decimal? amount = null, Guid? accountId = null,
        DateTime? date = null, int? type = null, int? internalNumber = null)
    {
        CurrencyRate = currencyRate ?? CurrencyRate;
        CurrencyAverage = currencyAverage ?? CurrencyAverage;
        Amount = amount ?? Amount;
        AccountId = accountId ?? AccountId;
        Date = date ?? Date;
        Type = type ?? Type;
        InternalNumber = internalNumber ?? InternalNumber;
    }

    internal void AttachTo(Guid parentId, int number)
    {
        ExchangeId = parentId;
        Number = number;
    }
}
