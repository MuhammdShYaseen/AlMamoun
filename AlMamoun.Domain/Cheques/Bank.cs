namespace AlMamoun.Domain.Cheques;

/// <summary>مصرف. الجدول: Bank000</summary>
public class Bank : AggregateRoot
{
    public int Number { get; private set; }
    public string Code { get; private set; } = string.Empty;
    public string BankName { get; private set; } = string.Empty;
    public string BankLatinName { get; private set; } = string.Empty;
    public int Security { get; private set; }

    public override string ToString() => Code.Length == 0 ? BankName : $"{Code} - {BankName}";

    private Bank() { }

    public Bank(string bankName)
    {
        BankName = NotBlank(bankName, BankName, 250);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, string? code = null, string? bankName = null, string? bankLatinName = null,
        int? security = null)
    {
        Number = number ?? Number;
        Code = Limit(code, Code, 100);
        BankName = NotBlank(bankName, BankName, 250);
        BankLatinName = Limit(bankLatinName, BankLatinName, 250);
        Security = security ?? Security;
    }

    public void EnsureCanDelete(bool isUsed) =>
        Ensure(!isUsed, "InUse", Messages.CardInUse, this);
}
