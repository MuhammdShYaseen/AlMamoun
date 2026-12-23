namespace AlMamoun.Domain.Exchange.BankTransfers;

/// <summary>مصرف مراسل. الجدول: TrnBank000</summary>
public class ExchangeBank : CardEntity
{
    public string Swift { get; private set; } = string.Empty;
    public string Country { get; private set; } = string.Empty;
    public string Branch { get; private set; } = string.Empty;
    public Guid AccountId { get; private set; }  // AccountGuid
    public string DefaultBankAccount { get; private set; } = string.Empty;  // DefBankAccount
    public long BranchMask { get; private set; }
    public string PrintForm { get; private set; } = string.Empty;

    private ExchangeBank() { }

    public ExchangeBank(string code, string name)
    {
        SetCard(code, name);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? code = null, string? name = null, string? latinName = null, int? number = null, int? security = null,
        string? swift = null, string? country = null, string? branch = null, Guid? accountId = null,
        string? defaultBankAccount = null, long? branchMask = null, string? printForm = null)
    {
        SetCard(code, name, latinName, number, security);
        Swift = Limit(swift, Swift, 250);
        Country = Limit(country, Country, 250);
        Branch = Limit(branch, Branch, 250);
        AccountId = accountId ?? AccountId;
        DefaultBankAccount = Limit(defaultBankAccount, DefaultBankAccount, 250);
        BranchMask = branchMask ?? BranchMask;
        PrintForm = Limit(printForm, PrintForm, 250);
    }
}
