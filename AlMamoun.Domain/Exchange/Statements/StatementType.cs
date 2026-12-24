namespace AlMamoun.Domain.Exchange.Statements;

/// <summary>نمط كشف. الجدول: TrnStatementTypes000</summary>
public class StatementType : AggregateRoot, IBranchCard
{
    public int SortNumber { get; private set; }  // SortNum
    public string Name { get; private set; } = string.Empty;
    public string LatinName { get; private set; } = string.Empty;
    public string Abbreviation { get; private set; } = string.Empty;  // Abbrev
    public string LatinAbbreviation { get; private set; } = string.Empty;  // LatinAbbrev
    public int Type { get; private set; }
    public Guid SourceAccount { get; private set; }  // SourceAcc
    public Guid DestinationAccount { get; private set; }  // DestAcc
    public long BranchMask { get; private set; }
    public Guid ExchangeCurrency { get; private set; }
    public Guid PayCurrency { get; private set; }
    public int GenerateVoucher { get; private set; }  // bGenerateVoucher
    public Guid CreditAccount { get; private set; }  // CreditAcc
    public string MenuName { get; private set; } = string.Empty;
    public string MenuLatinName { get; private set; } = string.Empty;
    public string CodedKey { get; private set; } = string.Empty;
    public int IsOut { get; private set; }
    public int BriefEntry { get; private set; }  // bBriefEntry
    public int Office { get; private set; }  // bOffice
    public Guid OfficeId { get; private set; }  // OfficeGuid
    public Guid ExchangeRatesAccountId { get; private set; }  // ExcahngeRatesAccGuid
    public int ChangeDestinationOffice { get; private set; }  // bChangeDestOffice
    public int ForBankTransfer { get; private set; }  // bForBankTransfer
    public Guid WagesAccountId { get; private set; }  // WagesAccGuid
    public decimal WagesRatio { get; private set; }
    public bool ValueBaseField { get; private set; }  // bValBaseField
    public decimal ExchangeCurrencyRate { get; private set; }  // ExchangeCurrencyVal
    public decimal PayCurrencyRate { get; private set; }  // PayCurrencyVal
    public bool AutoGenerateVoucher { get; private set; }  // bAutoGenerateVoucher
    public bool AutoPaid { get; private set; }  // bAutoPaied
    public bool DiscountAllWages { get; private set; }  // bDiscountAllWages
    public bool LocalCurrencyWages { get; private set; }  // bLocalCurrencyWages
    public bool AutoGenerateOutStatement { get; private set; }  // bAutoGenOutStatement
    public Guid ReceiverOfficeId { get; private set; }  // RecieverOfficeGuid
    public decimal ReceiverOfficeWagesRatio { get; private set; }  // RecieverOfficeWagesRatio
    public Guid OutStatementType { get; private set; }
    public Guid TransferCurrencyId { get; private set; }  // TransferCurrencyGuid

    private StatementType() { }

    public StatementType(string name)
    {
        Name = NotBlank(name, Name, 100);
    }

    public void SetBranches(long mask) => BranchMask = mask;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? sortNumber = null, string? name = null, string? latinName = null, string? abbreviation = null,
        string? latinAbbreviation = null, int? type = null, Guid? sourceAccount = null,
        Guid? destinationAccount = null, long? branchMask = null, Guid? exchangeCurrency = null,
        Guid? payCurrency = null, int? generateVoucher = null, Guid? creditAccount = null, string? menuName = null,
        string? menuLatinName = null, string? codedKey = null, int? isOut = null, int? briefEntry = null,
        int? office = null, Guid? officeId = null, Guid? exchangeRatesAccountId = null,
        int? changeDestinationOffice = null, int? forBankTransfer = null, Guid? wagesAccountId = null,
        decimal? wagesRatio = null, bool? valueBaseField = null, decimal? exchangeCurrencyRate = null,
        decimal? payCurrencyRate = null, bool? autoGenerateVoucher = null, bool? autoPaid = null,
        bool? discountAllWages = null, bool? localCurrencyWages = null, bool? autoGenerateOutStatement = null,
        Guid? receiverOfficeId = null, decimal? receiverOfficeWagesRatio = null, Guid? outStatementType = null,
        Guid? transferCurrencyId = null)
    {
        SortNumber = sortNumber ?? SortNumber;
        Name = NotBlank(name, Name, 100);
        LatinName = Limit(latinName, LatinName, 100);
        Abbreviation = Limit(abbreviation, Abbreviation, 100);
        LatinAbbreviation = Limit(latinAbbreviation, LatinAbbreviation, 100);
        Type = type ?? Type;
        SourceAccount = sourceAccount ?? SourceAccount;
        DestinationAccount = destinationAccount ?? DestinationAccount;
        BranchMask = branchMask ?? BranchMask;
        ExchangeCurrency = exchangeCurrency ?? ExchangeCurrency;
        PayCurrency = payCurrency ?? PayCurrency;
        GenerateVoucher = generateVoucher ?? GenerateVoucher;
        CreditAccount = creditAccount ?? CreditAccount;
        MenuName = Limit(menuName, MenuName, 100);
        MenuLatinName = Limit(menuLatinName, MenuLatinName, 100);
        CodedKey = Limit(codedKey, CodedKey, 250);
        IsOut = isOut ?? IsOut;
        BriefEntry = briefEntry ?? BriefEntry;
        Office = office ?? Office;
        OfficeId = officeId ?? OfficeId;
        ExchangeRatesAccountId = exchangeRatesAccountId ?? ExchangeRatesAccountId;
        ChangeDestinationOffice = changeDestinationOffice ?? ChangeDestinationOffice;
        ForBankTransfer = forBankTransfer ?? ForBankTransfer;
        WagesAccountId = wagesAccountId ?? WagesAccountId;
        WagesRatio = wagesRatio ?? WagesRatio;
        ValueBaseField = valueBaseField ?? ValueBaseField;
        ExchangeCurrencyRate = exchangeCurrencyRate ?? ExchangeCurrencyRate;
        PayCurrencyRate = payCurrencyRate ?? PayCurrencyRate;
        AutoGenerateVoucher = autoGenerateVoucher ?? AutoGenerateVoucher;
        AutoPaid = autoPaid ?? AutoPaid;
        DiscountAllWages = discountAllWages ?? DiscountAllWages;
        LocalCurrencyWages = localCurrencyWages ?? LocalCurrencyWages;
        AutoGenerateOutStatement = autoGenerateOutStatement ?? AutoGenerateOutStatement;
        ReceiverOfficeId = receiverOfficeId ?? ReceiverOfficeId;
        ReceiverOfficeWagesRatio = receiverOfficeWagesRatio ?? ReceiverOfficeWagesRatio;
        OutStatementType = outStatementType ?? OutStatementType;
        TransferCurrencyId = transferCurrencyId ?? TransferCurrencyId;
    }

    public void EnsureCanDelete(bool isUsed) =>
        Ensure(!isUsed, "MamE0450", Messages.StatementTypeInUse);
}
