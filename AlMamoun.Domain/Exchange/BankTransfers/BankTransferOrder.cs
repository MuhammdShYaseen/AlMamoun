namespace AlMamoun.Domain.Exchange.BankTransfers;

/// <summary>أمر تحويل مصرفي. الجدول: TrnTransferBankOrder000</summary>
public class BankTransferOrder : AggregateRoot
{
    public int Number { get; private set; }  // Number (float)
    public string PayeeBankName { get; private set; } = string.Empty;
    public string PayeeBankSwift { get; private set; } = string.Empty;
    public string PayeeBankBranch { get; private set; } = string.Empty;
    public string PayeeBankAddress { get; private set; } = string.Empty;
    public string PayeeAccountNumber { get; private set; } = string.Empty;
    public string PayeeIban { get; private set; } = string.Empty;  // PayeeIBAN
    public Guid PayeeId { get; private set; }  // PayeeGUID
    public Guid SenderId { get; private set; }  // SenderGUID
    public Guid MediatorAccountNumberId { get; private set; }  // MediatorAccountNumberGUID

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, string? payeeBankName = null, string? payeeBankSwift = null,
        string? payeeBankBranch = null, string? payeeBankAddress = null, string? payeeAccountNumber = null,
        string? payeeIban = null, Guid? payeeId = null, Guid? senderId = null, Guid? mediatorAccountNumberId = null)
    {
        Number = number ?? Number;
        PayeeBankName = Limit(payeeBankName, PayeeBankName, 100);
        PayeeBankSwift = Limit(payeeBankSwift, PayeeBankSwift, 250);
        PayeeBankBranch = Limit(payeeBankBranch, PayeeBankBranch, 250);
        PayeeBankAddress = Limit(payeeBankAddress, PayeeBankAddress, 250);
        PayeeAccountNumber = Limit(payeeAccountNumber, PayeeAccountNumber, 250);
        PayeeIban = Limit(payeeIban, PayeeIban, 250);
        PayeeId = payeeId ?? PayeeId;
        SenderId = senderId ?? SenderId;
        MediatorAccountNumberId = mediatorAccountNumberId ?? MediatorAccountNumberId;
    }
}
