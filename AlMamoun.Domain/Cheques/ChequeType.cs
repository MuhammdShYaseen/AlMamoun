namespace AlMamoun.Domain.Cheques;

/// <summary>نمط أوراق مالية. الجدول: nt000</summary>
public class ChequeType : AggregateRoot, IBranchCard
{
    public int SortNumber { get; private set; }  // SortNum
    public int NoteGroup { get; private set; }
    public int NoteType { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string LatinName { get; private set; } = string.Empty;
    public string Abbreviation { get; private set; } = string.Empty;  // Abbrev
    public string LatinAbbreviation { get; private set; } = string.Empty;  // LatinAbbrev
    public decimal DefaultCollectionRatio { get; private set; }  // DefColRatio
    public bool NoEntry { get; private set; }  // bNoEntry
    public bool AutoEntry { get; private set; }  // bAutoEntry
    public bool AutoPost { get; private set; }  // bAutoPost
    public bool IsActiveState { get; private set; }  // State
    public Guid DefaultPayAccountId { get; private set; }  // DefPayAccGUID
    public Guid DefaultReceiveAccountId { get; private set; }  // DefRecAccGUID
    public Guid DefaultCollectionAccountId { get; private set; }  // DefColAccGUID
    public Guid CostCenterId { get; private set; }  // CostGUID
    public bool CanCollect { get; private set; }  // bCanCollect
    public bool CanEndorse { get; private set; }  // bCanEndorse
    public bool CanReturn { get; private set; }  // bCanReturn
    public bool IsTransfer { get; private set; }  // bTransfer
    public bool IsPayable { get; private set; }  // bPayable
    public bool IsReceivable { get; private set; }  // bReceivable
    public long BranchMask { get; private set; }  // branchMask
    public bool CanGenerateCollectionEntry { get; private set; }  // bCanGenColEnt
    public bool CanGenerateEndorsementEntry { get; private set; }  // bCanGenEndEnt
    public bool CanGenerateDiscountEntry { get; private set; }  // bCanGenDisEnt
    public bool ManualCollect { get; private set; }  // bManualCollect
    public bool ManualEndorse { get; private set; }  // bManualEndorse
    public bool ManualDiscount { get; private set; }  // bManualDiscount
    public bool ManualGenerateEntry { get; private set; }  // bManualGenEntry
    public string MenuName { get; private set; } = string.Empty;
    public string MenuLatinName { get; private set; } = string.Empty;
    public bool AutoGenerateNote { get; private set; }  // bAutoGenerateNote
    public bool AutoGenerateContraNote { get; private set; }  // bAutoGenerateContraNote
    public bool AutoPrintAfterAdd { get; private set; }  // bAutoPrintAfterAdd
    public bool AutoPrintAfterCollect { get; private set; }  // bAutoPrintAfterCollect
    public bool RepeatedPhrase { get; private set; }  // bRepeatedPhrase
    public Guid DefaultCostCenterId { get; private set; }  // DefaultCostcenter
    public bool ForceCostCenter { get; private set; }  // bFoceInCostcenter
    public bool ManualReceiveOrPay { get; private set; }  // bManualRecOrPay
    public bool CanReceiveOrPay { get; private set; }  // bCanRecOrPay
    public bool CanGenerateReceiveOrPayEntry { get; private set; }  // bCanGenRecOrPayEnt
    public Guid DefaultReceiveOrPayAccountId { get; private set; }  // DefRecOrPayAccGUID
    public Guid DefaultUnderDiscountAccountId { get; private set; }  // DefUnderDisAccGUID
    public Guid DefaultCommissionAccountId { get; private set; }  // DefComAccGUID
    public Guid DefaultChargeAccountId { get; private set; }  // DefChargAccGUID
    public Guid DefaultEndorseAccountId { get; private set; }  // DefEndorseAccGUID
    public bool CanDiscount { get; private set; }  // bCanDiscount
    public bool CanGenerateReturnEntry { get; private set; }  // bCanGenReturnEnt
    public bool GenerateEntryOnDelivery { get; private set; }  // bPayDeliveryGenEnt
    public bool CanFinish { get; private set; }  // bCanFinishing
    public bool ForceDestinationBank { get; private set; }  // ForceDistenationBank
    public bool ForceDefaultAccounts { get; private set; }
    public Guid DefaultDiscountAccountId { get; private set; }  // DefDisAccGUID
    public Guid BankId { get; private set; }  // BankGUID
    public Guid ExchangeRatesAccountId { get; private set; }  // ExchangeRatesAccGUID

    private ChequeType() { }

    public ChequeType(string name)
    {
        Name = NotBlank(name, Name, 250);
    }

    public override string ToString() => Name;

    public void SetBranches(long mask) => BranchMask = mask;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? sortNumber = null, int? noteGroup = null, int? noteType = null, string? name = null,
        string? latinName = null, string? abbreviation = null, string? latinAbbreviation = null,
        bool? autoPost = null, bool? isActiveState = null, Guid? costCenterId = null, long? branchMask = null,
        string? menuName = null, string? menuLatinName = null, bool? autoGenerateNote = null,
        bool? autoGenerateContraNote = null, bool? autoPrintAfterAdd = null, bool? autoPrintAfterCollect = null,
        bool? repeatedPhrase = null, bool? forceCostCenter = null, bool? forceDestinationBank = null,
        bool? forceDefaultAccounts = null, Guid? bankId = null, Guid? exchangeRatesAccountId = null)
    {
        SortNumber = sortNumber ?? SortNumber;
        NoteGroup = noteGroup ?? NoteGroup;
        NoteType = noteType ?? NoteType;
        Name = NotBlank(name, Name, 250);
        LatinName = Limit(latinName, LatinName, 250);
        Abbreviation = Limit(abbreviation, Abbreviation, 100);
        LatinAbbreviation = Limit(latinAbbreviation, LatinAbbreviation, 100);
        AutoPost = autoPost ?? AutoPost;
        IsActiveState = isActiveState ?? IsActiveState;
        CostCenterId = costCenterId ?? CostCenterId;
        BranchMask = branchMask ?? BranchMask;
        MenuName = Limit(menuName, MenuName, 250);
        MenuLatinName = Limit(menuLatinName, MenuLatinName, 250);
        AutoGenerateNote = autoGenerateNote ?? AutoGenerateNote;
        AutoGenerateContraNote = autoGenerateContraNote ?? AutoGenerateContraNote;
        AutoPrintAfterAdd = autoPrintAfterAdd ?? AutoPrintAfterAdd;
        AutoPrintAfterCollect = autoPrintAfterCollect ?? AutoPrintAfterCollect;
        RepeatedPhrase = repeatedPhrase ?? RepeatedPhrase;
        ForceCostCenter = forceCostCenter ?? ForceCostCenter;
        ForceDestinationBank = forceDestinationBank ?? ForceDestinationBank;
        ForceDefaultAccounts = forceDefaultAccounts ?? ForceDefaultAccounts;
        BankId = bankId ?? BankId;
        ExchangeRatesAccountId = exchangeRatesAccountId ?? ExchangeRatesAccountId;
    }

    /// <summary>الحسابات والقيم الافتراضية. يعدّل القيم الممررة فقط.</summary>
    public void SetDefaults(
        decimal? defaultCollectionRatio = null, Guid? defaultPayAccountId = null,
        Guid? defaultReceiveAccountId = null, Guid? defaultCollectionAccountId = null,
        Guid? defaultCostCenterId = null, Guid? defaultReceiveOrPayAccountId = null,
        Guid? defaultUnderDiscountAccountId = null, Guid? defaultCommissionAccountId = null,
        Guid? defaultChargeAccountId = null, Guid? defaultEndorseAccountId = null,
        Guid? defaultDiscountAccountId = null)
    {
        DefaultCollectionRatio = defaultCollectionRatio ?? DefaultCollectionRatio;
        DefaultPayAccountId = defaultPayAccountId ?? DefaultPayAccountId;
        DefaultReceiveAccountId = defaultReceiveAccountId ?? DefaultReceiveAccountId;
        DefaultCollectionAccountId = defaultCollectionAccountId ?? DefaultCollectionAccountId;
        DefaultCostCenterId = defaultCostCenterId ?? DefaultCostCenterId;
        DefaultReceiveOrPayAccountId = defaultReceiveOrPayAccountId ?? DefaultReceiveOrPayAccountId;
        DefaultUnderDiscountAccountId = defaultUnderDiscountAccountId ?? DefaultUnderDiscountAccountId;
        DefaultCommissionAccountId = defaultCommissionAccountId ?? DefaultCommissionAccountId;
        DefaultChargeAccountId = defaultChargeAccountId ?? DefaultChargeAccountId;
        DefaultEndorseAccountId = defaultEndorseAccountId ?? DefaultEndorseAccountId;
        DefaultDiscountAccountId = defaultDiscountAccountId ?? DefaultDiscountAccountId;
    }

    /// <summary>العمليات المسموحة وتوليد قيودها. يعدّل القيم الممررة فقط.</summary>
    public void SetOperations(
        bool? noEntry = null, bool? autoEntry = null, bool? canCollect = null, bool? canEndorse = null,
        bool? canReturn = null, bool? isTransfer = null, bool? isPayable = null, bool? isReceivable = null,
        bool? canGenerateCollectionEntry = null, bool? canGenerateEndorsementEntry = null,
        bool? canGenerateDiscountEntry = null, bool? manualCollect = null, bool? manualEndorse = null,
        bool? manualDiscount = null, bool? manualGenerateEntry = null, bool? manualReceiveOrPay = null,
        bool? canReceiveOrPay = null, bool? canGenerateReceiveOrPayEntry = null, bool? canDiscount = null,
        bool? canGenerateReturnEntry = null, bool? generateEntryOnDelivery = null, bool? canFinish = null)
    {
        NoEntry = noEntry ?? NoEntry;
        AutoEntry = autoEntry ?? AutoEntry;
        CanCollect = canCollect ?? CanCollect;
        CanEndorse = canEndorse ?? CanEndorse;
        CanReturn = canReturn ?? CanReturn;
        IsTransfer = isTransfer ?? IsTransfer;
        IsPayable = isPayable ?? IsPayable;
        IsReceivable = isReceivable ?? IsReceivable;
        CanGenerateCollectionEntry = canGenerateCollectionEntry ?? CanGenerateCollectionEntry;
        CanGenerateEndorsementEntry = canGenerateEndorsementEntry ?? CanGenerateEndorsementEntry;
        CanGenerateDiscountEntry = canGenerateDiscountEntry ?? CanGenerateDiscountEntry;
        ManualCollect = manualCollect ?? ManualCollect;
        ManualEndorse = manualEndorse ?? ManualEndorse;
        ManualDiscount = manualDiscount ?? ManualDiscount;
        ManualGenerateEntry = manualGenerateEntry ?? ManualGenerateEntry;
        ManualReceiveOrPay = manualReceiveOrPay ?? ManualReceiveOrPay;
        CanReceiveOrPay = canReceiveOrPay ?? CanReceiveOrPay;
        CanGenerateReceiveOrPayEntry = canGenerateReceiveOrPayEntry ?? CanGenerateReceiveOrPayEntry;
        CanDiscount = canDiscount ?? CanDiscount;
        CanGenerateReturnEntry = canGenerateReturnEntry ?? CanGenerateReturnEntry;
        GenerateEntryOnDelivery = generateEntryOnDelivery ?? GenerateEntryOnDelivery;
        CanFinish = canFinish ?? CanFinish;
    }

    /// <summary>
    /// هل يُولَّد قيد الورقة عند إدخالها؟ وإلا يولّده المستخدم لاحقاً. المصدر: prcPOSGenerateChecks و repChequeOperations.
    /// </summary>
    public bool GeneratesEntryOnIssue => !NoEntry && AutoEntry && !ManualGenerateEntry;

    /// <summary>هل ينتظر قيد العملية طلب المستخدم بدل أن يولّد معها؟</summary>
    public bool IsManual(ChequeEvent operation) => operation switch
    {
        ChequeEvent.Settle or ChequeEvent.SettlePartially => ManualReceiveOrPay,
        ChequeEvent.SendToCollection or ChequeEvent.Collect or ChequeEvent.ReturnFromCollection or ChequeEvent.ReturnToOriginFromCollection => ManualCollect,
        ChequeEvent.Endorse or ChequeEvent.RetrieveFromEndorsement or ChequeEvent.SettleEndorsed or ChequeEvent.ReturnEndorsed => ManualEndorse,
        ChequeEvent.SendToDiscounting or ChequeEvent.ReturnFromDiscounting or ChequeEvent.ApproveDiscounting or ChequeEvent.SettleDiscounted
            or ChequeEvent.ReturnDiscounted => ManualDiscount,
        _ => false
    };

    /// <summary>النمط الذي يلزم بحساباته لا يقبل محفظة ولا حساباً آخر.</summary>
    public void EnsureAccountsCanChange(bool isChanged) =>
        Ensure(!isChanged || !ForceDefaultAccounts, "ChequeAccounts", Messages.ChequeAccountsForced, Name);

    public void EnsureCanDelete(bool isUsed) =>
        Ensure(!isUsed, "MamE0251", Messages.ChequeTypeInUse, Name);

    /// <summary>لا يمكن إلغاء اتجاه له أوراق مالية مسجّلة.</summary>
    public void EnsureDirections(bool hasPaidCheques, bool hasReceivedCheques)
    {
        Ensure(IsPayable || !hasPaidCheques, "MamE0252", Messages.ChequeTypeHasPaidCheques, Name);
        Ensure(IsReceivable || !hasReceivedCheques, "MamE0253", Messages.ChequeTypeHasReceivedCheques, Name);
    }
}
