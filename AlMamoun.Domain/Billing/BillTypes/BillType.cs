using AlMamoun.Domain.Accounting.Accounts;

namespace AlMamoun.Domain.Billing.BillTypes;

/// <summary>نمط فاتورة. الجدول: bt000</summary>
public class BillType : AggregateRoot
{
    public BillTypeGroup Group { get; private set; } = BillTypeGroup.Standard;  // Type
    public int SortNumber { get; private set; }  // SortNum
    public int MenuGroup { get; private set; }  // BillGroup
    public BillKind Kind { get; private set; }  // BillType
    public int SortFlag { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string LatinName { get; private set; } = string.Empty;
    public string Abbreviation { get; private set; } = string.Empty;  // Abbrev
    public string LatinAbbreviation { get; private set; } = string.Empty;  // LatinAbbrev
    public int Color1 { get; private set; }
    public int Color2 { get; private set; }
    public int DefaultPrice { get; private set; }  // DefPrice
    public int DefaultCostPrice { get; private set; }  // DefCostPrice
    public bool IsInput { get; private set; }  // bIsInput
    public bool IsOutput { get; private set; }  // bIsOutput
    public bool AffectsCostPrice { get; private set; }  // bAffectCostPrice
    public bool AffectsLastPrice { get; private set; }  // bAffectLastPrice
    public bool AffectsCustomerPrice { get; private set; }  // bAffectCustPrice
    public bool AffectsProfit { get; private set; }  // bAffectProfit
    public bool DiscountAffectsProfit { get; private set; }  // bDiscAffectProfit
    public bool ExtraAffectsProfit { get; private set; }  // bExtraAffectProfit
    public bool VatAffectsProfit { get; private set; }  // bVATAffectProfit
    public bool DiscountAffectsCost { get; private set; }  // bDiscAffectCost
    public bool ExtraAffectsCost { get; private set; }  // bExtraAffectCost
    public bool VatAffectsCost { get; private set; }  // bVATAffectCost
    public bool NoEntry { get; private set; }  // bNoEntry
    public bool AutoEntry { get; private set; }  // bAutoEntry
    public bool AutoEntryPost { get; private set; }  // bAutoEntryPost
    public bool NoPost { get; private set; }  // bNoPost
    public bool AutoPost { get; private set; }  // bAutoPost
    public bool ExtraToCash { get; private set; }  // bExtraToCash
    public bool NoCostField { get; private set; }  // bNoCostFld
    public bool NoStatField { get; private set; }  // bNoStatFld
    public bool NoVendorField { get; private set; }  // bNoVendorFld
    public bool NoSalesmanField { get; private set; }  // bNoSalesManFld
    public bool ContinuousInventory { get; private set; }  // bContInv
    public bool BarCodeBill { get; private set; }  // bBarCodeBill
    public bool IsPosBill { get; private set; }  // bPOSBill
    public bool PrintReceipt { get; private set; }  // bPrintReceipt
    public int FieldName { get; private set; }  // FldName
    public int FieldCode { get; private set; }  // FldCode
    public int FieldLatinName { get; private set; }  // FldLatinName
    public int FieldBarCode { get; private set; }  // FldBarCode
    public int FieldBarCode2 { get; private set; }  // FldBarCode2
    public int FieldBarCode3 { get; private set; }  // FldBarCode3
    public int FieldUnit { get; private set; }  // FldUnity
    public int FieldUnitPrice { get; private set; }  // FldUnitPrice
    public int FieldTotalPrice { get; private set; }  // FldTotalPrice
    public int FieldBonus { get; private set; }  // FldBonus
    public int FieldBonusDiscount { get; private set; }  // FldBonusDisc
    public int FieldStore { get; private set; }  // FldStore
    public int FieldCostNumber { get; private set; }  // FldCostPtr
    public int FieldStat { get; private set; }  // FldStat
    public int FieldLength { get; private set; }  // FldLength
    public int FieldWidth { get; private set; }  // FldWidth
    public int FieldHeight { get; private set; }  // FldHeight
    public int FieldDiscountValue { get; private set; }  // FldDiscValue
    public int FieldExtraValue { get; private set; }  // FldExtraValue
    public int FieldDiscountRatio { get; private set; }  // FldDiscRatio
    public int FieldExtraRatio { get; private set; }  // FldExtraRatio
    public int FieldQuantity { get; private set; }  // FldQty
    public int FieldQuantity2 { get; private set; }  // FldQty2
    public int FieldQuantity3 { get; private set; }  // FldQty3
    public int FieldProdDate { get; private set; }  // FldProdDate
    public int FieldExpireDate { get; private set; }  // FldExpireDate
    public int FieldNotes { get; private set; }  // FldNotes
    public int FieldVat { get; private set; }  // FldVAT
    public int FieldVatRatio { get; private set; }  // FldVATR
    public int FieldSpec { get; private set; }  // FldSpec
    public int FieldGroup { get; private set; }  // FldGroup
    public int FieldSize { get; private set; }  // FldSize
    public int FieldPos { get; private set; }  // FldPos
    public int FieldOrigin { get; private set; }  // FldOrigin
    public int FieldCompany { get; private set; }  // FldCompany
    public int FieldColor { get; private set; }  // FldColor
    public int FieldProvenance { get; private set; }  // FldProvenance
    public int FieldQuality { get; private set; }  // FldQuality
    public int FieldModel { get; private set; }  // FldModel
    public int FieldWholePrice { get; private set; }  // FldWholePrice
    public int FieldSpecialPrice { get; private set; }  // FldSpecialPrice
    public int FieldVendorPrice { get; private set; }  // FldVendorPrice
    public int FieldExportPrice { get; private set; }  // FldExportPrice
    public int FieldRetailPrice { get; private set; }  // FldRetailPrice
    public int FieldEndUserPrice { get; private set; }  // FldEndUserPrice
    public int FieldLastPrice { get; private set; }  // FldLastPrice
    public int FieldMaxPrice { get; private set; }  // FldMaxPrice
    public int FieldAveragePrice { get; private set; }  // FldAvgPrice
    public int FieldCustomerPrice { get; private set; }  // FldCustPrice
    public int FieldUnit1 { get; private set; }  // FldUnit1
    public int FieldUnit2 { get; private set; }  // FldUnit2
    public int FieldUnit2Factor { get; private set; }  // FldUnit2Factor
    public int FieldUnit3 { get; private set; }  // FldUnit3
    public int FieldUnit3Factor { get; private set; }  // FldUnit3Factor
    public int FieldDefaultUnit { get; private set; }  // FldDefUnit
    public int FieldDefaultUnitFactor { get; private set; }  // FldDefUnitFactor
    public int FieldCurrentQuantity { get; private set; }  // FldCurQty
    public int FieldCurrentStoreQuantity { get; private set; }  // FldCurStoreQty
    public int FieldMaxLimit { get; private set; }  // FldMaxLimit
    public int FieldMinLimit { get; private set; }  // FldMinLimit
    public int FieldType { get; private set; }  // FldType
    public bool CostToItems { get; private set; }  // bCostToItems
    public bool GenerateContraAccount { get; private set; }  // bGenContraAcc
    public Guid DefaultStoreId { get; private set; }  // DefStoreGUID
    public Guid DefaultBillAccountId { get; private set; }  // DefBillAccGUID
    public Guid DefaultCashAccountId { get; private set; }  // DefCashAccGUID
    public Guid DefaultDiscountAccountId { get; private set; }  // DefDiscAccGUID
    public Guid DefaultExtraAccountId { get; private set; }  // DefExtraAccGUID
    public Guid DefaultVatAccountId { get; private set; }  // DefVATAccGUID
    public Guid DefaultCostAccountId { get; private set; }  // DefCostAccGUID
    public Guid DefaultStockAccountId { get; private set; }  // DefStockAccGUID
    public bool ShortEntry { get; private set; }  // bShortEntry
    public bool PayTerms { get; private set; }  // bPayTerms
    public Guid DefaultCostCenterId { get; private set; }  // DefCostGUID
    public bool CostToCustomer { get; private set; }  // bCostToCust
    public VatSystem VatSystem { get; private set; }  // VATSystem
    public long BranchMask { get; private set; }  // branchMask
    public Guid DefaultBonusAccountId { get; private set; }  // DefBonusAccGUID
    public Guid DefaultBonusContraAccountId { get; private set; }  // DefBonusContraAccGUID
    public int DefaultBonusPrice { get; private set; }  // DefBonusPrice
    public string MenuName { get; private set; } = string.Empty;
    public string MenuLatinName { get; private set; } = string.Empty;
    public bool CashBill { get; private set; }  // bCashBill
    public int FieldCount { get; private set; }  // FldCount
    public bool NoExpiredDate { get; private set; }  // bNoExpiredDate
    public bool ForceCost { get; private set; }  // bForceCost
    public bool ForcePayType { get; private set; }  // bForcePayType
    public bool ForceDate { get; private set; }  // bForceDate
    public Guid DefaultBranchId { get; private set; }  // DefBranchGUID
    public bool FixedDefaultValues { get; private set; }
    public bool IsStopDate { get; private set; }
    public DateTime StopDate { get; private set; } = NoDate;
    public Guid DefaultCurrencyId { get; private set; }  // DefCurrencyGUID
    public int PurchaseMaxLimit { get; private set; }
    public int DefaultDeliveryDays { get; private set; }
    public bool NoPrepareCmd { get; private set; }  // bNoPrepareCmd
    public bool NoGenerateCmd { get; private set; }  // bNoGenerateCmd
    public bool NoPostCmd { get; private set; }  // bNoPostCmd
    public bool NoDivideOrder { get; private set; }  // bNoDivideOrder
    public bool RepeatedPhrase { get; private set; }  // bRepeatedPhrase
    public bool TaxBeforeDiscount { get; private set; }  // taxBeforeDiscount
    public bool UseSalesTax { get; private set; }  // useSalesTax
    public bool IsApplyTaxOnGifts { get; private set; }  // isApplyTaxOnGifts
    public bool IsTimeScheduleEnabled { get; private set; }
    public int StopDaysCount { get; private set; }
    public bool IncludeTaxDifferenceOnSales { get; private set; }  // IncludeTTCDiffOnSales
    public bool ConsideredGiftsOfSales { get; private set; }
    public bool IsDetermineCustomer { get; private set; }
    public bool ShowItemsCount { get; private set; }
    public bool TotalDiscountRegardlessItemDiscount { get; private set; }  // TotalDiscRegardlessItemDisc
    public bool TotalExtraRegardlessItemExtra { get; private set; }
    public bool TaxBeforeExtra { get; private set; }  // taxBeforeExtra

    private BillType() { }

    public BillType(string name)
    {
        Name = NotBlank(name, Name, 250);
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        BillTypeGroup? group = null, int? sortNumber = null, int? menuGroup = null, BillKind? kind = null,
        int? sortFlag = null, string? name = null, string? latinName = null, string? abbreviation = null,
        string? latinAbbreviation = null, int? color1 = null, int? color2 = null, bool? barCodeBill = null,
        bool? isPosBill = null, bool? printReceipt = null, bool? payTerms = null, long? branchMask = null,
        string? menuName = null, string? menuLatinName = null, bool? cashBill = null, bool? noExpiredDate = null,
        bool? forceCost = null, bool? forcePayType = null, bool? forceDate = null, bool? fixedDefaultValues = null,
        bool? isStopDate = null, DateTime? stopDate = null, int? purchaseMaxLimit = null, bool? noDivideOrder = null,
        bool? repeatedPhrase = null, bool? isTimeScheduleEnabled = null, int? stopDaysCount = null,
        bool? isDetermineCustomer = null, bool? showItemsCount = null)
    {
        Group = group ?? Group;
        SortNumber = sortNumber ?? SortNumber;
        MenuGroup = menuGroup ?? MenuGroup;
        Kind = kind ?? Kind;
        SortFlag = sortFlag ?? SortFlag;
        Name = NotBlank(name, Name, 250);
        LatinName = Limit(latinName, LatinName, 250);
        Abbreviation = Limit(abbreviation, Abbreviation, 100);
        LatinAbbreviation = Limit(latinAbbreviation, LatinAbbreviation, 100);
        Color1 = color1 ?? Color1;
        Color2 = color2 ?? Color2;
        BarCodeBill = barCodeBill ?? BarCodeBill;
        IsPosBill = isPosBill ?? IsPosBill;
        PrintReceipt = printReceipt ?? PrintReceipt;
        PayTerms = payTerms ?? PayTerms;
        BranchMask = branchMask ?? BranchMask;
        MenuName = Limit(menuName, MenuName, 250);
        MenuLatinName = Limit(menuLatinName, MenuLatinName, 250);
        CashBill = cashBill ?? CashBill;
        NoExpiredDate = noExpiredDate ?? NoExpiredDate;
        ForceCost = forceCost ?? ForceCost;
        ForcePayType = forcePayType ?? ForcePayType;
        ForceDate = forceDate ?? ForceDate;
        FixedDefaultValues = fixedDefaultValues ?? FixedDefaultValues;
        IsStopDate = isStopDate ?? IsStopDate;
        StopDate = stopDate ?? StopDate;
        PurchaseMaxLimit = purchaseMaxLimit ?? PurchaseMaxLimit;
        NoDivideOrder = noDivideOrder ?? NoDivideOrder;
        RepeatedPhrase = repeatedPhrase ?? RepeatedPhrase;
        IsTimeScheduleEnabled = isTimeScheduleEnabled ?? IsTimeScheduleEnabled;
        StopDaysCount = stopDaysCount ?? StopDaysCount;
        IsDetermineCustomer = isDetermineCustomer ?? IsDetermineCustomer;
        ShowItemsCount = showItemsCount ?? ShowItemsCount;
    }

    /// <summary>القيم والحسابات الافتراضية. يعدّل القيم الممررة فقط.</summary>
    public void SetDefaults(
        int? defaultPrice = null, int? defaultCostPrice = null, Guid? defaultStoreId = null,
        Guid? defaultBillAccountId = null, Guid? defaultCashAccountId = null, Guid? defaultDiscountAccountId = null,
        Guid? defaultExtraAccountId = null, Guid? defaultVatAccountId = null, Guid? defaultCostAccountId = null,
        Guid? defaultStockAccountId = null, Guid? defaultCostCenterId = null, Guid? defaultBonusAccountId = null,
        Guid? defaultBonusContraAccountId = null, int? defaultBonusPrice = null, Guid? defaultBranchId = null,
        Guid? defaultCurrencyId = null, int? defaultDeliveryDays = null)
    {
        DefaultPrice = defaultPrice ?? DefaultPrice;
        DefaultCostPrice = defaultCostPrice ?? DefaultCostPrice;
        DefaultStoreId = defaultStoreId ?? DefaultStoreId;
        DefaultBillAccountId = defaultBillAccountId ?? DefaultBillAccountId;
        DefaultCashAccountId = defaultCashAccountId ?? DefaultCashAccountId;
        DefaultDiscountAccountId = defaultDiscountAccountId ?? DefaultDiscountAccountId;
        DefaultExtraAccountId = defaultExtraAccountId ?? DefaultExtraAccountId;
        DefaultVatAccountId = defaultVatAccountId ?? DefaultVatAccountId;
        DefaultCostAccountId = defaultCostAccountId ?? DefaultCostAccountId;
        DefaultStockAccountId = defaultStockAccountId ?? DefaultStockAccountId;
        DefaultCostCenterId = defaultCostCenterId ?? DefaultCostCenterId;
        DefaultBonusAccountId = defaultBonusAccountId ?? DefaultBonusAccountId;
        DefaultBonusContraAccountId = defaultBonusContraAccountId ?? DefaultBonusContraAccountId;
        DefaultBonusPrice = defaultBonusPrice ?? DefaultBonusPrice;
        DefaultBranchId = defaultBranchId ?? DefaultBranchId;
        DefaultCurrencyId = defaultCurrencyId ?? DefaultCurrencyId;
        DefaultDeliveryDays = defaultDeliveryDays ?? DefaultDeliveryDays;
    }

    /// <summary>الحقول الظاهرة في شاشة الفاتورة. يعدّل القيم الممررة فقط.</summary>
    public void SetFields(
        bool? noCostField = null, bool? noStatField = null, bool? noVendorField = null, bool? noSalesmanField = null,
        int? fieldName = null, int? fieldCode = null, int? fieldLatinName = null, int? fieldBarCode = null,
        int? fieldBarCode2 = null, int? fieldBarCode3 = null, int? fieldUnit = null, int? fieldUnitPrice = null,
        int? fieldTotalPrice = null, int? fieldBonus = null, int? fieldBonusDiscount = null, int? fieldStore = null,
        int? fieldCostNumber = null, int? fieldStat = null, int? fieldLength = null, int? fieldWidth = null,
        int? fieldHeight = null, int? fieldDiscountValue = null, int? fieldExtraValue = null,
        int? fieldDiscountRatio = null, int? fieldExtraRatio = null, int? fieldQuantity = null,
        int? fieldQuantity2 = null, int? fieldQuantity3 = null, int? fieldProdDate = null,
        int? fieldExpireDate = null, int? fieldNotes = null, int? fieldVat = null, int? fieldVatRatio = null,
        int? fieldSpec = null, int? fieldGroup = null, int? fieldSize = null, int? fieldPos = null,
        int? fieldOrigin = null, int? fieldCompany = null, int? fieldColor = null, int? fieldProvenance = null,
        int? fieldQuality = null, int? fieldModel = null, int? fieldWholePrice = null, int? fieldSpecialPrice = null,
        int? fieldVendorPrice = null, int? fieldExportPrice = null, int? fieldRetailPrice = null,
        int? fieldEndUserPrice = null, int? fieldLastPrice = null, int? fieldMaxPrice = null,
        int? fieldAveragePrice = null, int? fieldCustomerPrice = null, int? fieldUnit1 = null, int? fieldUnit2 = null,
        int? fieldUnit2Factor = null, int? fieldUnit3 = null, int? fieldUnit3Factor = null,
        int? fieldDefaultUnit = null, int? fieldDefaultUnitFactor = null, int? fieldCurrentQuantity = null,
        int? fieldCurrentStoreQuantity = null, int? fieldMaxLimit = null, int? fieldMinLimit = null,
        int? fieldType = null, int? fieldCount = null)
    {
        NoCostField = noCostField ?? NoCostField;
        NoStatField = noStatField ?? NoStatField;
        NoVendorField = noVendorField ?? NoVendorField;
        NoSalesmanField = noSalesmanField ?? NoSalesmanField;
        FieldName = fieldName ?? FieldName;
        FieldCode = fieldCode ?? FieldCode;
        FieldLatinName = fieldLatinName ?? FieldLatinName;
        FieldBarCode = fieldBarCode ?? FieldBarCode;
        FieldBarCode2 = fieldBarCode2 ?? FieldBarCode2;
        FieldBarCode3 = fieldBarCode3 ?? FieldBarCode3;
        FieldUnit = fieldUnit ?? FieldUnit;
        FieldUnitPrice = fieldUnitPrice ?? FieldUnitPrice;
        FieldTotalPrice = fieldTotalPrice ?? FieldTotalPrice;
        FieldBonus = fieldBonus ?? FieldBonus;
        FieldBonusDiscount = fieldBonusDiscount ?? FieldBonusDiscount;
        FieldStore = fieldStore ?? FieldStore;
        FieldCostNumber = fieldCostNumber ?? FieldCostNumber;
        FieldStat = fieldStat ?? FieldStat;
        FieldLength = fieldLength ?? FieldLength;
        FieldWidth = fieldWidth ?? FieldWidth;
        FieldHeight = fieldHeight ?? FieldHeight;
        FieldDiscountValue = fieldDiscountValue ?? FieldDiscountValue;
        FieldExtraValue = fieldExtraValue ?? FieldExtraValue;
        FieldDiscountRatio = fieldDiscountRatio ?? FieldDiscountRatio;
        FieldExtraRatio = fieldExtraRatio ?? FieldExtraRatio;
        FieldQuantity = fieldQuantity ?? FieldQuantity;
        FieldQuantity2 = fieldQuantity2 ?? FieldQuantity2;
        FieldQuantity3 = fieldQuantity3 ?? FieldQuantity3;
        FieldProdDate = fieldProdDate ?? FieldProdDate;
        FieldExpireDate = fieldExpireDate ?? FieldExpireDate;
        FieldNotes = fieldNotes ?? FieldNotes;
        FieldVat = fieldVat ?? FieldVat;
        FieldVatRatio = fieldVatRatio ?? FieldVatRatio;
        FieldSpec = fieldSpec ?? FieldSpec;
        FieldGroup = fieldGroup ?? FieldGroup;
        FieldSize = fieldSize ?? FieldSize;
        FieldPos = fieldPos ?? FieldPos;
        FieldOrigin = fieldOrigin ?? FieldOrigin;
        FieldCompany = fieldCompany ?? FieldCompany;
        FieldColor = fieldColor ?? FieldColor;
        FieldProvenance = fieldProvenance ?? FieldProvenance;
        FieldQuality = fieldQuality ?? FieldQuality;
        FieldModel = fieldModel ?? FieldModel;
        FieldWholePrice = fieldWholePrice ?? FieldWholePrice;
        FieldSpecialPrice = fieldSpecialPrice ?? FieldSpecialPrice;
        FieldVendorPrice = fieldVendorPrice ?? FieldVendorPrice;
        FieldExportPrice = fieldExportPrice ?? FieldExportPrice;
        FieldRetailPrice = fieldRetailPrice ?? FieldRetailPrice;
        FieldEndUserPrice = fieldEndUserPrice ?? FieldEndUserPrice;
        FieldLastPrice = fieldLastPrice ?? FieldLastPrice;
        FieldMaxPrice = fieldMaxPrice ?? FieldMaxPrice;
        FieldAveragePrice = fieldAveragePrice ?? FieldAveragePrice;
        FieldCustomerPrice = fieldCustomerPrice ?? FieldCustomerPrice;
        FieldUnit1 = fieldUnit1 ?? FieldUnit1;
        FieldUnit2 = fieldUnit2 ?? FieldUnit2;
        FieldUnit2Factor = fieldUnit2Factor ?? FieldUnit2Factor;
        FieldUnit3 = fieldUnit3 ?? FieldUnit3;
        FieldUnit3Factor = fieldUnit3Factor ?? FieldUnit3Factor;
        FieldDefaultUnit = fieldDefaultUnit ?? FieldDefaultUnit;
        FieldDefaultUnitFactor = fieldDefaultUnitFactor ?? FieldDefaultUnitFactor;
        FieldCurrentQuantity = fieldCurrentQuantity ?? FieldCurrentQuantity;
        FieldCurrentStoreQuantity = fieldCurrentStoreQuantity ?? FieldCurrentStoreQuantity;
        FieldMaxLimit = fieldMaxLimit ?? FieldMaxLimit;
        FieldMinLimit = fieldMinLimit ?? FieldMinLimit;
        FieldType = fieldType ?? FieldType;
        FieldCount = fieldCount ?? FieldCount;
    }

    /// <summary>أثر الفاتورة على الكلفة والأسعار والأرباح والضريبة. يعدّل القيم الممررة فقط.</summary>
    public void SetEffects(
        bool? isInput = null, bool? isOutput = null, bool? affectsCostPrice = null, bool? affectsLastPrice = null,
        bool? affectsCustomerPrice = null, bool? affectsProfit = null, bool? discountAffectsProfit = null,
        bool? extraAffectsProfit = null, bool? vatAffectsProfit = null, bool? discountAffectsCost = null,
        bool? extraAffectsCost = null, bool? vatAffectsCost = null, bool? continuousInventory = null,
        bool? costToItems = null, bool? costToCustomer = null, VatSystem? vatSystem = null,
        bool? taxBeforeDiscount = null, bool? useSalesTax = null, bool? isApplyTaxOnGifts = null,
        bool? includeTaxDifferenceOnSales = null, bool? consideredGiftsOfSales = null,
        bool? totalDiscountRegardlessItemDiscount = null, bool? totalExtraRegardlessItemExtra = null,
        bool? taxBeforeExtra = null)
    {
        IsInput = isInput ?? IsInput;
        IsOutput = isOutput ?? IsOutput;
        AffectsCostPrice = affectsCostPrice ?? AffectsCostPrice;
        AffectsLastPrice = affectsLastPrice ?? AffectsLastPrice;
        AffectsCustomerPrice = affectsCustomerPrice ?? AffectsCustomerPrice;
        AffectsProfit = affectsProfit ?? AffectsProfit;
        DiscountAffectsProfit = discountAffectsProfit ?? DiscountAffectsProfit;
        ExtraAffectsProfit = extraAffectsProfit ?? ExtraAffectsProfit;
        VatAffectsProfit = vatAffectsProfit ?? VatAffectsProfit;
        DiscountAffectsCost = discountAffectsCost ?? DiscountAffectsCost;
        ExtraAffectsCost = extraAffectsCost ?? ExtraAffectsCost;
        VatAffectsCost = vatAffectsCost ?? VatAffectsCost;
        ContinuousInventory = continuousInventory ?? ContinuousInventory;
        CostToItems = costToItems ?? CostToItems;
        CostToCustomer = costToCustomer ?? CostToCustomer;
        VatSystem = vatSystem ?? VatSystem;
        TaxBeforeDiscount = taxBeforeDiscount ?? TaxBeforeDiscount;
        UseSalesTax = useSalesTax ?? UseSalesTax;
        IsApplyTaxOnGifts = isApplyTaxOnGifts ?? IsApplyTaxOnGifts;
        IncludeTaxDifferenceOnSales = includeTaxDifferenceOnSales ?? IncludeTaxDifferenceOnSales;
        ConsideredGiftsOfSales = consideredGiftsOfSales ?? ConsideredGiftsOfSales;
        TotalDiscountRegardlessItemDiscount = totalDiscountRegardlessItemDiscount ?? TotalDiscountRegardlessItemDiscount;
        TotalExtraRegardlessItemExtra = totalExtraRegardlessItemExtra ?? TotalExtraRegardlessItemExtra;
        TaxBeforeExtra = taxBeforeExtra ?? TaxBeforeExtra;
    }

    /// <summary>توليد القيد والترحيل. يعدّل القيم الممررة فقط.</summary>
    public void SetPosting(
        bool? noEntry = null, bool? autoEntry = null, bool? autoEntryPost = null, bool? noPost = null,
        bool? autoPost = null, bool? extraToCash = null, bool? generateContraAccount = null, bool? shortEntry = null,
        bool? noPrepareCmd = null, bool? noGenerateCmd = null, bool? noPostCmd = null)
    {
        NoEntry = noEntry ?? NoEntry;
        AutoEntry = autoEntry ?? AutoEntry;
        AutoEntryPost = autoEntryPost ?? AutoEntryPost;
        NoPost = noPost ?? NoPost;
        AutoPost = autoPost ?? AutoPost;
        ExtraToCash = extraToCash ?? ExtraToCash;
        GenerateContraAccount = generateContraAccount ?? GenerateContraAccount;
        ShortEntry = shortEntry ?? ShortEntry;
        NoPrepareCmd = noPrepareCmd ?? NoPrepareCmd;
        NoGenerateCmd = noGenerateCmd ?? NoGenerateCmd;
        NoPostCmd = noPostCmd ?? NoPostCmd;
    }

    /// <summary>+1 إذا كانت الفاتورة تدخل المواد إلى المستودع، و-1 إذا كانت تخرجها.</summary>
    public int Direction => IsInput ? 1 : -1;

    /// <summary>
    /// يضبط الاتجاه والأثر حسب نوع الفاتورة. القيم هي إعدادات الأنماط الجاهزة في المأمون (bt000)،
    /// ويمكن تعديل أي منها بعد ذلك عبر SetEffects.
    /// </summary>
    public void UseDefaultsOf(BillKind kind)
    {
        Kind = kind;
        Group = BillTypeGroup.Standard;
        IsInput = kind is BillKind.Purchase or BillKind.SaleReturn or BillKind.Input;
        IsOutput = !IsInput;
        AffectsCostPrice = DiscountAffectsCost = ExtraAffectsCost = kind is BillKind.Purchase or BillKind.PurchaseReturn;
        AffectsLastPrice = kind == BillKind.Purchase;
        AffectsProfit = DiscountAffectsProfit = ExtraAffectsProfit = AffectsCustomerPrice = kind == BillKind.Sale;
        AutoPost = AutoEntry = AutoEntryPost = true;
    }

    public bool IsOrder => Group is BillTypeGroup.SalesOrder or BillTypeGroup.PurchaseOrder;

    /// <summary>الحسابات الافتراضية للنمط يجب أن تكون حسابات فرعية.</summary>
    public static void EnsureDefaultAccountsAreLeaves(IEnumerable<Account> defaultAccounts)
    {
        foreach (var account in defaultAccounts)
            account.EnsureLeaf();
    }

    public void EnsureCanDelete(bool isUsed) =>
        Ensure(!isUsed, "MamE0150", Messages.BillTypeInUse, Name);
}
