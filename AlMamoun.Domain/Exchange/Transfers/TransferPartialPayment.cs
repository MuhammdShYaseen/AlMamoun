namespace AlMamoun.Domain.Exchange.Transfers;

/// <summary>دفعة جزئية من حوالة. الجدول: TrnVoucherPayeds000</summary>
public class TransferPartialPayment : Entity
{
    public Guid ParentId { get; private set; }  // ParentGuid
    public Guid ReceiverId { get; private set; }  // RecieverGuid
    public Guid DestinationBranch { get; private set; }  // DestBranch
    public decimal Amount { get; private set; }
    public Guid CurrencyId { get; private set; }  // CurrencyGuid
    public decimal CurrencyRate { get; private set; }  // CurrencyVal
    public string Notes { get; private set; } = string.Empty;
    public bool Paid { get; private set; }  // bPayed
    public Guid PayerUserId { get; private set; }  // PayerUserGuid

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        Guid? receiverId = null, Guid? destinationBranch = null, decimal? amount = null, Guid? currencyId = null,
        decimal? currencyRate = null, string? notes = null, bool? paid = null, Guid? payerUserId = null)
    {
        ReceiverId = receiverId ?? ReceiverId;
        DestinationBranch = destinationBranch ?? DestinationBranch;
        Amount = amount ?? Amount;
        CurrencyId = currencyId ?? CurrencyId;
        CurrencyRate = currencyRate ?? CurrencyRate;
        Notes = Limit(notes, Notes, 250);
        Paid = paid ?? Paid;
        PayerUserId = payerUserId ?? PayerUserId;
    }

    internal void AttachTo(Guid parentId)
    {
        ParentId = parentId;
    }
}
