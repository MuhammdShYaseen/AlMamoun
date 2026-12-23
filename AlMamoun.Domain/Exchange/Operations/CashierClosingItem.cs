namespace AlMamoun.Domain.Exchange.Operations;

/// <summary>عملة في إغلاق الصندوق. الجدول: TrnCloseCashierDetail000</summary>
public class CashierClosingItem : Entity
{
    public Guid ParentId { get; private set; }  // ParentGUID
    public long Number { get; private set; }
    public Guid CurrencyId { get; private set; }  // CurrencyGUID
    public Guid CurrencyClassId { get; private set; }  // CurrencyClassGUID
    public decimal Balance { get; private set; }
    public decimal Amount { get; private set; }
    public decimal CurrencyAverage { get; private set; }  // CurrencyAvg

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        Guid? currencyId = null, Guid? currencyClassId = null, decimal? balance = null, decimal? amount = null,
        decimal? currencyAverage = null)
    {
        CurrencyId = currencyId ?? CurrencyId;
        CurrencyClassId = currencyClassId ?? CurrencyClassId;
        Balance = balance ?? Balance;
        Amount = amount ?? Amount;
        CurrencyAverage = currencyAverage ?? CurrencyAverage;
    }

    internal void AttachTo(Guid parentId, long number)
    {
        ParentId = parentId;
        Number = number;
    }
}
