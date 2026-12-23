namespace AlMamoun.Domain.Exchange.Setup;

/// <summary>حسابات قبض ودفع. الجدول: TrnReceiptPayAccounts000</summary>
public class TransferCashAccounts : AggregateRoot
{
    public int Number { get; private set; }
    public Guid ReceiptAccounts { get; private set; }
    public Guid PayAccounts { get; private set; }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(int? number = null, Guid? receiptAccounts = null, Guid? payAccounts = null)
    {
        Number = number ?? Number;
        ReceiptAccounts = receiptAccounts ?? ReceiptAccounts;
        PayAccounts = payAccounts ?? PayAccounts;
    }
}
