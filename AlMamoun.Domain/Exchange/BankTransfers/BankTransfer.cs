namespace AlMamoun.Domain.Exchange.BankTransfers;

/// <summary>حوالة مصرفية. الجدول: TrnBankTrans000</summary>
public class BankTransfer : AggregateRoot
{
    public int Number { get; private set; }  // Number (float)
    public Guid ParentId { get; private set; }  // ParentGuid
    public int Security { get; private set; }
    public string SenderName { get; private set; } = string.Empty;
    public Guid SenderAccountId { get; private set; }  // SenderAccountGuid
    public string PayeeName { get; private set; } = string.Empty;
    public string PayeeAccount { get; private set; } = string.Empty;
    public Guid PayeeBankId { get; private set; }  // PayeeBankGuid
    public decimal Amount { get; private set; }
    public Guid CurrencyId { get; private set; }  // CurrencyGuid
    public Guid MediatorBankId { get; private set; }  // MediatorBankGuid
    public DateTime Date { get; private set; } = NoDate;
    public Guid BranchId { get; private set; }  // BranchGuid
    public string Code { get; private set; } = string.Empty;
    public string SecurityNumber { get; private set; } = string.Empty;
    public string Notes { get; private set; } = string.Empty;
    public Guid ExchangeId { get; private set; }  // ExchangeGuid

    private BankTransfer() { }

    public BankTransfer(Guid parentId)
    {
        ParentId = NotEmpty(parentId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, int? security = null, string? senderName = null, Guid? senderAccountId = null,
        string? payeeName = null, string? payeeAccount = null, Guid? payeeBankId = null, decimal? amount = null,
        Guid? currencyId = null, Guid? mediatorBankId = null, DateTime? date = null, Guid? branchId = null,
        string? code = null, string? securityNumber = null, string? notes = null, Guid? exchangeId = null)
    {
        Number = number ?? Number;
        Security = security ?? Security;
        SenderName = Limit(senderName, SenderName, 250);
        SenderAccountId = senderAccountId ?? SenderAccountId;
        PayeeName = Limit(payeeName, PayeeName, 250);
        PayeeAccount = Limit(payeeAccount, PayeeAccount, 250);
        PayeeBankId = payeeBankId ?? PayeeBankId;
        Amount = amount ?? Amount;
        CurrencyId = currencyId ?? CurrencyId;
        MediatorBankId = mediatorBankId ?? MediatorBankId;
        Date = date ?? Date;
        BranchId = branchId ?? BranchId;
        Code = Limit(code, Code, 100);
        SecurityNumber = Limit(securityNumber, SecurityNumber, 100);
        Notes = Limit(notes, Notes, 250);
        ExchangeId = exchangeId ?? ExchangeId;
    }
}
