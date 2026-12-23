namespace AlMamoun.Domain.Exchange.Transfers;

/// <summary>بطاقة حوالة شركة. الجدول: TrnTransferCompanyCard000</summary>
public class CompanyTransferCard : AggregateRoot
{
    public int Number { get; private set; }
    public int Security { get; private set; }
    public bool IsOut { get; private set; }
    public Guid BranchId { get; private set; }  // BranchID
    public DateTime Date { get; private set; } = NoDate;
    public DateTime Time { get; private set; } = NoDate;
    public int InternalNumber { get; private set; }
    public string Note { get; private set; } = string.Empty;
    public string TransferNumber { get; private set; } = string.Empty;  // TrnNumber
    public string Source { get; private set; } = string.Empty;
    public string CountryCode { get; private set; } = string.Empty;
    public DateTime ReceiveDate { get; private set; } = NoDate;  // ReciveDate
    public string FirstPersonName { get; private set; } = string.Empty;
    public string FirstPersonFather { get; private set; } = string.Empty;
    public string FirstPersonLastName { get; private set; } = string.Empty;
    public Guid InCardCurrencyId { get; private set; }  // InCardCurrencyID
    public decimal ValueInCardCurrency { get; private set; }
    public decimal CardCurrencyRate { get; private set; }  // CardCurrencyValue
    public decimal Wages { get; private set; }  // Wags
    public decimal ValueInDefaultCurrency { get; private set; }
    public decimal ActualCurrencyRate { get; private set; }  // ActualCurrencyValue
    public Guid DocumentTypeId { get; private set; }
    public string Address { get; private set; } = string.Empty;
    public string SecondPersonName { get; private set; } = string.Empty;
    public string SecondPersonFather { get; private set; } = string.Empty;
    public string SecondPersonLastName { get; private set; } = string.Empty;
    public string TransferCause { get; private set; } = string.Empty;  // TrnCause
    public string DocumentNumber { get; private set; } = string.Empty;
    public Guid UserId { get; private set; }
    public Guid UserCenterId { get; private set; }  // UserCenterGuid

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, int? security = null, bool? isOut = null, Guid? branchId = null, DateTime? date = null,
        DateTime? time = null, int? internalNumber = null, string? note = null, string? transferNumber = null,
        string? source = null, string? countryCode = null, DateTime? receiveDate = null,
        string? firstPersonName = null, string? firstPersonFather = null, string? firstPersonLastName = null,
        Guid? inCardCurrencyId = null, decimal? valueInCardCurrency = null, decimal? cardCurrencyRate = null,
        decimal? wages = null, decimal? valueInDefaultCurrency = null, decimal? actualCurrencyRate = null,
        Guid? documentTypeId = null, string? address = null, string? secondPersonName = null,
        string? secondPersonFather = null, string? secondPersonLastName = null, string? transferCause = null,
        string? documentNumber = null, Guid? userId = null, Guid? userCenterId = null)
    {
        Number = number ?? Number;
        Security = security ?? Security;
        IsOut = isOut ?? IsOut;
        BranchId = branchId ?? BranchId;
        Date = date ?? Date;
        Time = time ?? Time;
        InternalNumber = internalNumber ?? InternalNumber;
        Note = Limit(note, Note, 250);
        TransferNumber = Limit(transferNumber, TransferNumber, 100);
        Source = Limit(source, Source, 250);
        CountryCode = Limit(countryCode, CountryCode, 250);
        ReceiveDate = receiveDate ?? ReceiveDate;
        FirstPersonName = Limit(firstPersonName, FirstPersonName, 250);
        FirstPersonFather = Limit(firstPersonFather, FirstPersonFather, 250);
        FirstPersonLastName = Limit(firstPersonLastName, FirstPersonLastName, 250);
        InCardCurrencyId = inCardCurrencyId ?? InCardCurrencyId;
        ValueInCardCurrency = valueInCardCurrency ?? ValueInCardCurrency;
        CardCurrencyRate = cardCurrencyRate ?? CardCurrencyRate;
        Wages = wages ?? Wages;
        ValueInDefaultCurrency = valueInDefaultCurrency ?? ValueInDefaultCurrency;
        ActualCurrencyRate = actualCurrencyRate ?? ActualCurrencyRate;
        DocumentTypeId = documentTypeId ?? DocumentTypeId;
        Address = Limit(address, Address, 250);
        SecondPersonName = Limit(secondPersonName, SecondPersonName, 250);
        SecondPersonFather = Limit(secondPersonFather, SecondPersonFather, 250);
        SecondPersonLastName = Limit(secondPersonLastName, SecondPersonLastName, 250);
        TransferCause = Limit(transferCause, TransferCause, 250);
        DocumentNumber = Limit(documentNumber, DocumentNumber, 250);
        UserId = userId ?? UserId;
        UserCenterId = userCenterId ?? UserCenterId;
    }
}
