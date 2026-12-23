namespace AlMamoun.Domain.Exchange.BankTransfers;

/// <summary>رقم حساب مصرفي. الجدول: TrnBankAccountNumber000</summary>
public class ExchangeBankAccount : AggregateRoot
{
    public int Number { get; private set; }  // Number (float)
    public string AccountNumber { get; private set; } = string.Empty;
    public Guid AccountId { get; private set; }  // AccountGuid
    public Guid CurrencyId { get; private set; }  // CurrencyGuid
    public Guid BankId { get; private set; }  // BankGuid

    private ExchangeBankAccount() { }

    public ExchangeBankAccount(Guid accountId, Guid bankId)
    {
        AccountId = NotEmpty(accountId);
        BankId = NotEmpty(bankId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(int? number = null, string? accountNumber = null, Guid? currencyId = null)
    {
        Number = number ?? Number;
        AccountNumber = Limit(accountNumber, AccountNumber, 100);
        CurrencyId = currencyId ?? CurrencyId;
    }
}
