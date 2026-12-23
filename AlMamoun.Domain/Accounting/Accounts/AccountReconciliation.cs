namespace AlMamoun.Domain.Accounting.Accounts;

/// <summary>مطابقة حساب حتى تاريخ. الجدول: CheckAcc000</summary>
public class AccountReconciliation : AggregateRoot
{
    public Guid AccountId { get; private set; }  // AccGUID
    public Guid UserId { get; private set; }  // UserGUID
    public decimal Debit { get; private set; }
    public decimal Credit { get; private set; }
    public Guid CurrencyId { get; private set; }  // CurrencyGUID
    public decimal CurrencyRate { get; private set; }  // CurrencyVal
    public DateTime CheckedToDate { get; private set; } = NoDate;
    public DateTime Date { get; private set; } = NoDate;
    public string Notes { get; private set; } = string.Empty;
    public Guid CostCenterId { get; private set; }  // CostGUID

    private AccountReconciliation() { }

    public AccountReconciliation(Guid accountId)
    {
        AccountId = NotEmpty(accountId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        Guid? userId = null, decimal? debit = null, decimal? credit = null, Guid? currencyId = null,
        decimal? currencyRate = null, DateTime? checkedToDate = null, DateTime? date = null, string? notes = null,
        Guid? costCenterId = null)
    {
        UserId = userId ?? UserId;
        Debit = debit ?? Debit;
        Credit = credit ?? Credit;
        CurrencyId = currencyId ?? CurrencyId;
        CurrencyRate = currencyRate ?? CurrencyRate;
        CheckedToDate = checkedToDate ?? CheckedToDate;
        Date = date ?? Date;
        Notes = Limit(notes, Notes, 250);
        CostCenterId = costCenterId ?? CostCenterId;
    }
}
