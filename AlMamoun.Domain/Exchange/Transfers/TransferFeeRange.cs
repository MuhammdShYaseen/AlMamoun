namespace AlMamoun.Domain.Exchange.Transfers;

/// <summary>شريحة أجور. الجدول: TrnWagesItem000</summary>
public class TransferFeeRange : Entity
{
    public int Number { get; private set; }
    public Guid ParentId { get; private set; }  // ParentGUID
    public decimal MinAmount { get; private set; }
    public decimal MaxAmount { get; private set; }
    public Guid CurrencyId { get; private set; }  // CurrencyGUID
    public decimal CurrencyRate { get; private set; }  // CurrencyVal
    public decimal Wage { get; private set; }
    public Guid WageCurrencyId { get; private set; }  // WageCurrencyGUID
    public decimal WageCurrencyRate { get; private set; }  // WageCurrencyVal
    public decimal Ratio { get; private set; }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        decimal? minAmount = null, decimal? maxAmount = null, Guid? currencyId = null, decimal? currencyRate = null,
        decimal? wage = null, Guid? wageCurrencyId = null, decimal? wageCurrencyRate = null, decimal? ratio = null)
    {
        MinAmount = minAmount ?? MinAmount;
        MaxAmount = maxAmount ?? MaxAmount;
        CurrencyId = currencyId ?? CurrencyId;
        CurrencyRate = currencyRate ?? CurrencyRate;
        Wage = wage ?? Wage;
        WageCurrencyId = wageCurrencyId ?? WageCurrencyId;
        WageCurrencyRate = wageCurrencyRate ?? WageCurrencyRate;
        Ratio = ratio ?? Ratio;
    }

    internal void AttachTo(Guid parentId, int number)
    {
        ParentId = parentId;
        Number = number;
    }
}
