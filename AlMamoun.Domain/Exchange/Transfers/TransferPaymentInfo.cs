namespace AlMamoun.Domain.Exchange.Transfers;

/// <summary>بيانات تسليم حوالة. الجدول: TrnVoucherPayInfo000</summary>
public class TransferPaymentInfo : AggregateRoot
{
    public Guid VoucherId { get; private set; }  // VoucherGuid
    public Guid Receiver1Id { get; private set; }  // Receiver1Guid
    public Guid Receiver2Id { get; private set; }  // Receiver2Guid
    public Guid Receiver3Id { get; private set; }  // Receiver3Guid
    public string ActualReceiver { get; private set; } = string.Empty;
    public string IdentityCard { get; private set; } = string.Empty;
    public string IdentityCardType { get; private set; } = string.Empty;
    public DateTime IdentityDate { get; private set; } = NoDate;
    public string IdentityPlace { get; private set; } = string.Empty;
    public string IdentityIssuedBy { get; private set; } = string.Empty;
    public string Notes { get; private set; } = string.Empty;
    public Guid Branch { get; private set; }
    public DateTime Date { get; private set; } = NoDate;
    public Guid ActualReceiverId { get; private set; }  // ActualReceiverGUID
    public Guid CurrencyId { get; private set; }  // CurrencyGuid
    public decimal CurrencyRate { get; private set; }  // CurrencyVal
    public string ActualReceiverNationality { get; private set; } = string.Empty;  // ActualReceiverNation
    public string ActualReceiverAddress { get; private set; } = string.Empty;
    public string MotherName { get; private set; } = string.Empty;
    public string BirthPlace { get; private set; } = string.Empty;
    public DateTime BirthDate { get; private set; } = NoDate;
    public string PayNotes { get; private set; } = string.Empty;
    public Guid PayAccount { get; private set; }
    public string PayReceiptCode { get; private set; } = string.Empty;  // PayRecieptCode
    public Guid PaymentId { get; private set; }  // PaymentGuid
    public decimal PaidAmount { get; private set; }
    public Guid PaidCurrencyId { get; private set; }  // PaidCurrencyGuid
    public decimal ExchangeDiff { get; private set; }
    public decimal PaidCurrencyRate { get; private set; }  // PaidCurrencyVal
    public decimal PaidRoundAmount { get; private set; }
    public DateTime DocumentExpiryDate { get; private set; } = NoDate;
    public string ActualReceiverFatherName { get; private set; } = string.Empty;  // ActualRecieverFatherName
    public string ActualReceiverLastName { get; private set; } = string.Empty;  // ActualRecieverLastName

    private TransferPaymentInfo() { }

    public TransferPaymentInfo(Guid voucherId)
    {
        VoucherId = NotEmpty(voucherId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        Guid? receiver1Id = null, Guid? receiver2Id = null, Guid? receiver3Id = null, string? actualReceiver = null,
        string? identityCard = null, string? identityCardType = null, DateTime? identityDate = null,
        string? identityPlace = null, string? identityIssuedBy = null, string? notes = null, Guid? branch = null,
        DateTime? date = null, Guid? actualReceiverId = null, Guid? currencyId = null, decimal? currencyRate = null,
        string? actualReceiverNationality = null, string? actualReceiverAddress = null, string? motherName = null,
        string? birthPlace = null, DateTime? birthDate = null, string? payNotes = null, Guid? payAccount = null,
        string? payReceiptCode = null, Guid? paymentId = null, decimal? paidAmount = null,
        Guid? paidCurrencyId = null, decimal? exchangeDiff = null, decimal? paidCurrencyRate = null,
        decimal? paidRoundAmount = null, DateTime? documentExpiryDate = null, string? actualReceiverFatherName = null,
        string? actualReceiverLastName = null)
    {
        Receiver1Id = receiver1Id ?? Receiver1Id;
        Receiver2Id = receiver2Id ?? Receiver2Id;
        Receiver3Id = receiver3Id ?? Receiver3Id;
        ActualReceiver = Limit(actualReceiver, ActualReceiver, 100);
        IdentityCard = Limit(identityCard, IdentityCard, 100);
        IdentityCardType = Limit(identityCardType, IdentityCardType, 100);
        IdentityDate = identityDate ?? IdentityDate;
        IdentityPlace = Limit(identityPlace, IdentityPlace, 100);
        IdentityIssuedBy = Limit(identityIssuedBy, IdentityIssuedBy, 100);
        Notes = Limit(notes, Notes, 100);
        Branch = branch ?? Branch;
        Date = date ?? Date;
        ActualReceiverId = actualReceiverId ?? ActualReceiverId;
        CurrencyId = currencyId ?? CurrencyId;
        CurrencyRate = currencyRate ?? CurrencyRate;
        ActualReceiverNationality = Limit(actualReceiverNationality, ActualReceiverNationality, 250);
        ActualReceiverAddress = Limit(actualReceiverAddress, ActualReceiverAddress, 250);
        MotherName = Limit(motherName, MotherName, 250);
        BirthPlace = Limit(birthPlace, BirthPlace, 250);
        BirthDate = birthDate ?? BirthDate;
        PayNotes = Limit(payNotes, PayNotes, 250);
        PayAccount = payAccount ?? PayAccount;
        PayReceiptCode = Limit(payReceiptCode, PayReceiptCode, 100);
        PaymentId = paymentId ?? PaymentId;
        PaidAmount = paidAmount ?? PaidAmount;
        PaidCurrencyId = paidCurrencyId ?? PaidCurrencyId;
        ExchangeDiff = exchangeDiff ?? ExchangeDiff;
        PaidCurrencyRate = paidCurrencyRate ?? PaidCurrencyRate;
        PaidRoundAmount = paidRoundAmount ?? PaidRoundAmount;
        DocumentExpiryDate = documentExpiryDate ?? DocumentExpiryDate;
        ActualReceiverFatherName = Limit(actualReceiverFatherName, ActualReceiverFatherName, 250);
        ActualReceiverLastName = Limit(actualReceiverLastName, ActualReceiverLastName, 250);
    }
}
