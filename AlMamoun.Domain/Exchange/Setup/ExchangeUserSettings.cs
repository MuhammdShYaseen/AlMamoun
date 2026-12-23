namespace AlMamoun.Domain.Exchange.Setup;

/// <summary>إعداد مستخدم الصرافة. الجدول: TrnUserConfig000</summary>
public class ExchangeUserSettings : AggregateRoot
{
    public int Number { get; private set; }
    public Guid UserId { get; private set; }  // UserGuid
    public Guid TransferBranchId { get; private set; }  // TrnBranchGuid
    public Guid ExchangeTypeId { get; private set; }  // ExchangeTypeGuid
    public Guid GroupCurrencyAccountId { get; private set; }  // GroupCurrencyAccGUID
    public Guid CostCenterId { get; private set; }  // CostGuid
    public string TransferPassword { get; private set; } = string.Empty;
    public DateTime FirstDate { get; private set; } = NoDate;
    public DateTime LastDate { get; private set; } = NoDate;
    public string Notes { get; private set; } = string.Empty;
    public bool SecretCodeOpenVIn { get; private set; }  // bSecretCodeOpenVIn
    public bool SecretCodeOpenVOut { get; private set; }  // bSecretCodeOpenVOut
    public bool SecretCodeSenderApp { get; private set; }  // bSecretCodeSenderApp
    public bool SecretCodeSaveStoreIn { get; private set; }  // bSecretCodeSaveStIn
    public bool SecretCodePrintStoreIn { get; private set; }  // bSecretCodePrintStIn
    public bool SecretCodeGenerateStoreIn { get; private set; }  // bSecretCodeGenStIn
    public bool SecretCodeModStoreIn { get; private set; }  // bSecretCodeModStIn
    public bool SecretCodeSaveStoreOut { get; private set; }  // bSecretCodeSaveStOut
    public bool SecretCodeModStoreOut { get; private set; }  // bSecretCodeModStOut
    public bool SecretCodePrintStoreOut { get; private set; }  // bSecretCodePrintStOut
    public bool SecretCodeGenerateStoreOut { get; private set; }  // bSecretCodeGenStOut
    public Guid CenterId { get; private set; }  // CenterGuid
    public int FieldTransferNumber { get; private set; }  // FldTRANSNUMBER
    public int FieldTransferCode { get; private set; }  // FldTRANSCODE
    public int FieldReceiver { get; private set; }  // FldRECEIVER
    public int FieldTransferDate { get; private set; }  // FldTRANSDATE
    public int FieldSourceBranch { get; private set; }  // FldBRANCHSEND
    public int FieldDestinationBranch { get; private set; }  // FldBRANCHSENDTO
    public int FieldTransferState { get; private set; }  // FldTRANSFERSTATE
    public int FieldMustCashedAmount { get; private set; }  // FldMUSTCASHEDAMOUNT
    public int FieldCashCurrency { get; private set; }  // FldCASHCURRENCY
    public int FieldMustPaidAmount { get; private set; }  // FldMUSTPAIDAMOUNT
    public int FieldPayCurrencyName { get; private set; }  // FldPAYCURRENCYNAME
    public int FieldAmount { get; private set; }  // FldAMOUNT
    public int FieldCashCurrencyRate { get; private set; }  // FldCASHCURRENCYVAL
    public int FieldTransferredAmount { get; private set; }  // FldTRANSFEREDMamT
    public int FieldTransferCurrency { get; private set; }  // FldTRANSFERCURRENCY
    public int FieldTransferCurrencyRate { get; private set; }  // FldTRANSFERVAL
    public int FieldPayCurrencyRate { get; private set; }  // FldPAYCURRENCYVAL
    public int FieldReceiver2 { get; private set; }  // FldRECEIVER2
    public int Security { get; private set; }
    public Guid CurrentAccountId { get; private set; }  // CurrentAccountGuid
    public Guid RoundAccountId { get; private set; }  // RoundAccountGuid
    public bool HideFromSearch { get; private set; }

    private ExchangeUserSettings() { }

    public ExchangeUserSettings(Guid userId)
    {
        UserId = NotEmpty(userId);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, Guid? transferBranchId = null, Guid? exchangeTypeId = null,
        Guid? groupCurrencyAccountId = null, Guid? costCenterId = null, string? transferPassword = null,
        DateTime? firstDate = null, DateTime? lastDate = null, string? notes = null, bool? secretCodeOpenVIn = null,
        bool? secretCodeOpenVOut = null, bool? secretCodeSenderApp = null, bool? secretCodeSaveStoreIn = null,
        bool? secretCodePrintStoreIn = null, bool? secretCodeGenerateStoreIn = null,
        bool? secretCodeModStoreIn = null, bool? secretCodeSaveStoreOut = null, bool? secretCodeModStoreOut = null,
        bool? secretCodePrintStoreOut = null, bool? secretCodeGenerateStoreOut = null, Guid? centerId = null,
        int? fieldTransferNumber = null, int? fieldTransferCode = null, int? fieldReceiver = null,
        int? fieldTransferDate = null, int? fieldSourceBranch = null, int? fieldDestinationBranch = null,
        int? fieldTransferState = null, int? fieldMustCashedAmount = null, int? fieldCashCurrency = null,
        int? fieldMustPaidAmount = null, int? fieldPayCurrencyName = null, int? fieldAmount = null,
        int? fieldCashCurrencyRate = null, int? fieldTransferredAmount = null, int? fieldTransferCurrency = null,
        int? fieldTransferCurrencyRate = null, int? fieldPayCurrencyRate = null, int? fieldReceiver2 = null,
        int? security = null, Guid? currentAccountId = null, Guid? roundAccountId = null, bool? hideFromSearch = null)
    {
        Number = number ?? Number;
        TransferBranchId = transferBranchId ?? TransferBranchId;
        ExchangeTypeId = exchangeTypeId ?? ExchangeTypeId;
        GroupCurrencyAccountId = groupCurrencyAccountId ?? GroupCurrencyAccountId;
        CostCenterId = costCenterId ?? CostCenterId;
        TransferPassword = Limit(transferPassword, TransferPassword, 250);
        FirstDate = firstDate ?? FirstDate;
        LastDate = lastDate ?? LastDate;
        Notes = Limit(notes, Notes, 250);
        SecretCodeOpenVIn = secretCodeOpenVIn ?? SecretCodeOpenVIn;
        SecretCodeOpenVOut = secretCodeOpenVOut ?? SecretCodeOpenVOut;
        SecretCodeSenderApp = secretCodeSenderApp ?? SecretCodeSenderApp;
        SecretCodeSaveStoreIn = secretCodeSaveStoreIn ?? SecretCodeSaveStoreIn;
        SecretCodePrintStoreIn = secretCodePrintStoreIn ?? SecretCodePrintStoreIn;
        SecretCodeGenerateStoreIn = secretCodeGenerateStoreIn ?? SecretCodeGenerateStoreIn;
        SecretCodeModStoreIn = secretCodeModStoreIn ?? SecretCodeModStoreIn;
        SecretCodeSaveStoreOut = secretCodeSaveStoreOut ?? SecretCodeSaveStoreOut;
        SecretCodeModStoreOut = secretCodeModStoreOut ?? SecretCodeModStoreOut;
        SecretCodePrintStoreOut = secretCodePrintStoreOut ?? SecretCodePrintStoreOut;
        SecretCodeGenerateStoreOut = secretCodeGenerateStoreOut ?? SecretCodeGenerateStoreOut;
        CenterId = centerId ?? CenterId;
        FieldTransferNumber = fieldTransferNumber ?? FieldTransferNumber;
        FieldTransferCode = fieldTransferCode ?? FieldTransferCode;
        FieldReceiver = fieldReceiver ?? FieldReceiver;
        FieldTransferDate = fieldTransferDate ?? FieldTransferDate;
        FieldSourceBranch = fieldSourceBranch ?? FieldSourceBranch;
        FieldDestinationBranch = fieldDestinationBranch ?? FieldDestinationBranch;
        FieldTransferState = fieldTransferState ?? FieldTransferState;
        FieldMustCashedAmount = fieldMustCashedAmount ?? FieldMustCashedAmount;
        FieldCashCurrency = fieldCashCurrency ?? FieldCashCurrency;
        FieldMustPaidAmount = fieldMustPaidAmount ?? FieldMustPaidAmount;
        FieldPayCurrencyName = fieldPayCurrencyName ?? FieldPayCurrencyName;
        FieldAmount = fieldAmount ?? FieldAmount;
        FieldCashCurrencyRate = fieldCashCurrencyRate ?? FieldCashCurrencyRate;
        FieldTransferredAmount = fieldTransferredAmount ?? FieldTransferredAmount;
        FieldTransferCurrency = fieldTransferCurrency ?? FieldTransferCurrency;
        FieldTransferCurrencyRate = fieldTransferCurrencyRate ?? FieldTransferCurrencyRate;
        FieldPayCurrencyRate = fieldPayCurrencyRate ?? FieldPayCurrencyRate;
        FieldReceiver2 = fieldReceiver2 ?? FieldReceiver2;
        Security = security ?? Security;
        CurrentAccountId = currentAccountId ?? CurrentAccountId;
        RoundAccountId = roundAccountId ?? RoundAccountId;
        HideFromSearch = hideFromSearch ?? HideFromSearch;
    }
}
