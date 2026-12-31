using System.Reflection;
using AlMamoun.Domain.Billing.Bills;
using AlMamoun.Domain.Customers;

namespace AlMamoun.Domain.Billing.BillTypes;

/// <summary>نمط فاتورة. الجدول: bt000</summary>
public class BillType : AggregateRoot, IBranchCard
{
    /// <summary>الصلاحية التي تحكم فواتير هذا النمط. المصدر: fnGetUserBillSec.</summary>
    public PermissionSubject PermissionSubject => this switch
    {
        { Group: BillTypeGroup.System, SortNumber: 5 or 6 } => PermissionSubject.Manufacturing,
        { Group: BillTypeGroup.AssemblyOutput or BillTypeGroup.AssemblyInput } => PermissionSubject.AssemblyBill,
        { Kind: BillKind.Input or BillKind.Output, SortNumber: 0 } => PermissionSubject.MaterialCostCard,
        _ => PermissionSubject.Bill
    };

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
    public EntryPriceSource DefaultPrice { get; private set; }  // DefPrice
    public EntryPriceSource DefaultCostPrice { get; private set; }  // DefCostPrice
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
    public int FieldBarcode { get; private set; }  // FldBarCode
    public int FieldBarcode2 { get; private set; }  // FldBarCode2
    public int FieldBarcode3 { get; private set; }  // FldBarCode3
    public int FieldUnit { get; private set; }  // FldUnity
    public int FieldUnitPrice { get; private set; }  // FldUnitPrice
    public int FieldTotalPrice { get; private set; }  // FldTotalPrice
    public int FieldBonus { get; private set; }  // FldBonus
    public int FieldBonusDiscount { get; private set; }  // FldBonusDisc
    public int FieldStore { get; private set; }  // FldStore
    public int FieldCostCenter { get; private set; }  // FldCostPtr
    public int FieldClass { get; private set; }  // FldStat: العمود الوحيد المقابل لفئة القلم ClassPtr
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
    public int FieldProductionDate { get; private set; }  // FldProdDate
    public int FieldExpireDate { get; private set; }  // FldExpireDate
    public int FieldNotes { get; private set; }  // FldNotes
    public int FieldVat { get; private set; }  // FldVAT
    public int FieldVatRatio { get; private set; }  // FldVATR
    public int FieldSpecification { get; private set; }  // FldSpec
    public int FieldGroup { get; private set; }  // FldGroup
    public int FieldSize { get; private set; }  // FldSize
    public int FieldPosition { get; private set; }  // FldPos
    public int FieldOrigin { get; private set; }  // FldOrigin
    public int FieldCompany { get; private set; }  // FldCompany
    public int FieldColor { get; private set; }  // FldColor
    public int FieldProvenance { get; private set; }  // FldProvenance
    public int FieldQuality { get; private set; }  // FldQuality
    public int FieldModel { get; private set; }  // FldModel
    public int FieldWholePrice { get; private set; }  // FldWholePrice
    public int FieldHalfPrice { get; private set; }  // FldSpecialPrice: مكانه بين الجملة والموزع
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
    public EntryPriceSource DefaultBonusPrice { get; private set; }  // DefBonusPrice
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
    /// <summary>أيام التسليم الافتراضية للطلبية.</summary>
    public int DefaultDeliveryDays { get; private set; }
    public bool NoPrepareCmd { get; private set; }  // bNoPrepareCmd
    public bool NoGenerateCmd { get; private set; }  // bNoGenerateCmd
    public bool NoPostCmd { get; private set; }  // bNoPostCmd
    public bool NoDivideOrder { get; private set; }  // bNoDivideOrder
    public bool RepeatedPhrase { get; private set; }  // bRepeatedPhrase
    public bool TaxBeforeDiscount { get; private set; }  // taxBeforeDiscount
    public bool UseSalesTax { get; private set; }  // useSalesTax
    public bool IsApplyTaxOnGifts { get; private set; }  // isApplyTaxOnGifts
    /// <summary>لكل طلبية جدول زمني بمراحلها. المصدر: GetOrderStates.</summary>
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

    public override string ToString() => Name;

    public void SetBranches(long mask) => BranchMask = mask;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        BillTypeGroup? group = null, int? sortNumber = null, int? menuGroup = null, BillKind? kind = null,
        int? sortFlag = null, string? name = null, string? latinName = null, string? abbreviation = null,
        string? latinAbbreviation = null, int? color1 = null, int? color2 = null, bool? barCodeBill = null,
        bool? isPosBill = null, bool? printReceipt = null, bool? payTerms = null, long? branchMask = null,
        string? menuName = null, string? menuLatinName = null, bool? cashBill = null, bool? noExpiredDate = null,
        bool? forceCost = null, bool? forcePayType = null, bool? forceDate = null, bool? fixedDefaultValues = null,
        bool? isStopDate = null, DateTime? stopDate = null, int? purchaseMaxLimit = null,
        bool? repeatedPhrase = null, int? stopDaysCount = null,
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
        RepeatedPhrase = repeatedPhrase ?? RepeatedPhrase;
        StopDaysCount = stopDaysCount ?? StopDaysCount;
        IsDetermineCustomer = isDetermineCustomer ?? IsDetermineCustomer;
        ShowItemsCount = showItemsCount ?? ShowItemsCount;
    }

    /// <summary>القيم والحسابات الافتراضية. يعدّل القيم الممررة فقط.</summary>
    public void SetDefaults(
        EntryPriceSource? defaultPrice = null, EntryPriceSource? defaultCostPrice = null, Guid? defaultStoreId = null,
        Guid? defaultBillAccountId = null, Guid? defaultCashAccountId = null, Guid? defaultDiscountAccountId = null,
        Guid? defaultExtraAccountId = null, Guid? defaultVatAccountId = null, Guid? defaultCostAccountId = null,
        Guid? defaultStockAccountId = null, Guid? defaultCostCenterId = null, Guid? defaultBonusAccountId = null,
        Guid? defaultBonusContraAccountId = null, EntryPriceSource? defaultBonusPrice = null, Guid? defaultBranchId = null,
        Guid? defaultCurrencyId = null)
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
    }

    /// <summary>حقول رأس الفاتورة المخفية. يعدّل القيم الممررة فقط.</summary>
    public void SetFields(
        bool? noCostField = null, bool? noStatField = null, bool? noVendorField = null, bool? noSalesmanField = null)
    {
        NoCostField = noCostField ?? NoCostField;
        NoStatField = noStatField ?? NoStatField;
        NoVendorField = noVendorField ?? NoVendorField;
        NoSalesmanField = noSalesmanField ?? NoSalesmanField;
    }

    /// <summary>لكل عمود خاصية باسمه تبدأ بـ Field، قيمتها ترتيبه في جدول المواد، والصفر يعني أنه مخفي.</summary>
    private static readonly Dictionary<BillColumn, PropertyInfo> ColumnProperties =
        Enum.GetValues<BillColumn>().ToDictionary(c => c, c => typeof(BillType).GetProperty($"Field{c}")!);

    /// <summary>أعمدة جدول المواد الظاهرة، مرتبة كما تظهر.</summary>
    public IReadOnlyList<BillColumn> GetColumns() =>
        [.. ColumnProperties.Select(p => (Column: p.Key, Position: (int)p.Value.GetValue(this)!))
            .Where(c => c.Position > 0).OrderBy(c => c.Position).Select(c => c.Column)];

    public void SetColumns(IReadOnlyList<BillColumn> columns)
    {
        Ensure(columns.Distinct().Count() == columns.Count && (columns.Contains(BillColumn.Name) || columns.Contains(BillColumn.Code)),
            "BillColumns", Messages.BillColumnsInvalid, Name);
        var positions = columns.Select((c, i) => (c, i)).ToDictionary(c => c.c, c => c.i + 1);
        foreach (var (column, property) in ColumnProperties)
            property.SetValue(this, positions.GetValueOrDefault(column));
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
        bool? autoPost = null, bool? extraToCash = null, bool? generateContraAccount = null, bool? shortEntry = null)
    {
        // الطلبية لا تحرّك المستودع ولا الحسابات، بل الفاتورة التي تُولّد منها
        Ensure(!IsOrder || !((autoPost is true && !AutoPost) || (autoEntry is true && !AutoEntry) || (noPost is false && NoPost) || (noEntry is false && NoEntry)),
            "OrderTypePosting", Messages.OrderTypeCannotPost, Name);
        NoEntry = noEntry ?? NoEntry;
        AutoEntry = autoEntry ?? AutoEntry;
        AutoEntryPost = autoEntryPost ?? AutoEntryPost;
        NoPost = noPost ?? NoPost;
        AutoPost = autoPost ?? AutoPost;
        ExtraToCash = extraToCash ?? ExtraToCash;
        GenerateContraAccount = generateContraAccount ?? GenerateContraAccount;
        ShortEntry = shortEntry ?? ShortEntry;
    }

    /// <summary>خيارات الطلبيات. يعدّل القيم الممررة فقط.</summary>
    public void SetOrderOptions(
        int? deliveryDays = null, bool? canPrepare = null, bool? canGenerateBills = null, bool? canPost = null,
        bool? canDivide = null, bool? usesTimeSchedule = null)
    {
        EnsureIsOrder();
        Ensure(deliveryDays is not < 0, "DeliveryDays", Messages.DeliveryDaysNegative, Name);
        DefaultDeliveryDays = deliveryDays ?? DefaultDeliveryDays;
        NoPrepareCmd = !(canPrepare ?? !NoPrepareCmd);
        NoGenerateCmd = !(canGenerateBills ?? !NoGenerateCmd);
        NoPostCmd = !(canPost ?? !NoPostCmd);
        NoDivideOrder = !(canDivide ?? !NoDivideOrder);
        IsTimeScheduleEnabled = usesTimeSchedule ?? IsTimeScheduleEnabled;
    }

    /// <summary>+1 إذا كانت الفاتورة تدخل المواد إلى المستودع، و-1 إذا كانت تخرجها.</summary>
    public int Direction => IsInput ? 1 : -1;

    /// <summary>
    /// يضبط الاتجاه والأثر والأعمدة والألوان حسب نوع الفاتورة. القيم هي إعدادات الأنماط الجاهزة في المأمون (bt000)،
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
        DefaultPrice = DefaultBonusPrice = EntryPriceSource.None;
        DefaultCostPrice = EntryPriceSource.Cost;

        SetColumns([BillColumn.Name, BillColumn.Quantity, BillColumn.UnitPrice, BillColumn.TotalPrice]);
        NoCostField = NoVendorField = true;
        (Color1, Color2) = kind switch
        {
            BillKind.Purchase => (0xFFF7EC, 0xFFD097),
            BillKind.Sale => (0xF4FBFB, 0x93C8C8),
            BillKind.PurchaseReturn => (0xECF7FF, 0x0082EC),
            BillKind.SaleReturn => (0xF4FBFB, 0x498F8F),
            BillKind.Input => (0xFFFFFF, 0xFFEDED),
            _ => (0xFFFFFF, 0x80FFFF)
        };
    }

    /// <summary>نمط طلبيات جديد: أعمدة نمط الفواتير المقابل وألوانه، دون أثر على المستودع أو الأسعار أو الحسابات.</summary>
    public void UseOrderDefaultsOf(OrderDirection direction)
    {
        UseDefaultsOf(direction == OrderDirection.Sales ? BillKind.Sale : BillKind.Purchase);
        Group = direction == OrderDirection.Sales ? BillTypeGroup.SalesOrder : BillTypeGroup.PurchaseOrder;
        AutoPost = AutoEntry = AutoEntryPost = false;
        NoPost = NoEntry = true;
        AffectsCostPrice = DiscountAffectsCost = ExtraAffectsCost = AffectsLastPrice = AffectsCustomerPrice = false;
        AffectsProfit = DiscountAffectsProfit = ExtraAffectsProfit = false;
    }

    /// <summary>هل يسجّل قيد فواتير النمط أقلامها على هذا الحساب؟</summary>
    public bool Records(CheckedAccount account) => !NoEntry && account switch
    {
        CheckedAccount.Cost => ContinuousInventory,
        CheckedAccount.Bonus => DefaultBonusPrice > EntryPriceSource.None || ConsideredGiftsOfSales,
        _ => true
    };

    /// <summary>أحد نمطي مناقلة بين مستودعين.</summary>
    public bool IsTransfer => Group is BillTypeGroup.TransferInput or BillTypeGroup.TransferOutput;

    /// <summary>إخراج المكوّنات أو إدخال المادة المجمّعة في فاتورة تجميع.</summary>
    public bool IsAssembly => Group is BillTypeGroup.AssemblyOutput or BillTypeGroup.AssemblyInput;

    /// <summary>فاتورته لا تُحفظ وحدها، بل مع الفاتورة المقابلة لها. القلم فيها بلا سعر يأخذ الكلفة.</summary>
    public bool IsPaired => IsTransfer || IsAssembly;

    public bool IsOrder => Group is BillTypeGroup.SalesOrder or BillTypeGroup.PurchaseOrder;

    public OrderDirection OrderDirection => Group == BillTypeGroup.SalesOrder ? OrderDirection.Sales : OrderDirection.Purchase;

    public void EnsureIsOrder() => Ensure(IsOrder, "OrderType", Messages.BillTypeIsNotOrder, Name);

    /// <summary>أنماط النظام (أول المدة وآخرها والإدخال والإخراج) تعرفها التقارير الختامية برقمها. المصدر: prcGetFinalAcc.</summary>
    public bool IsSystem => Group == BillTypeGroup.System;

    /// <summary>سعر البيع المقترح لقلم، أو null إذا كان النمط بلا سعر افتراضي.</summary>
    /// <param name="priceOf">سعر المادة الفعلي بوحدة القلم.</param>
    /// <param name="source">يحل محل السعر الافتراضي في النمط.</param>
    public decimal? SuggestPrice(
        Customer? customer, Func<MaterialPriceType, decimal> priceOf, EntryPriceSource source = EntryPriceSource.None) =>
        (source is EntryPriceSource.None or 0 ? DefaultPrice : source) switch
        {
            EntryPriceSource.CustomerPrice => customer?.PriceType is { } customerPrice ? priceOf(customerPrice) : null,
            var price when Enum.IsDefined((MaterialPriceType)price) => priceOf((MaterialPriceType)price),
            _ => null
        };

    /// <summary>يفحص ما يشترطه النمط في الفاتورة.</summary>
    public void EnsureAccepts(Bill bill) =>
        Ensure(!ForceCost || bill.CostCenterId != Guid.Empty || bill.Items.All(i => i.CostCenterId != Guid.Empty),
            "CostCenterRequired", Messages.BillCostCenterRequired, Name);

    /// <summary>إعادة التسعير بالكلفة للإخراج والمناقلات فقط: في المبيعات تمحو سعر البيع، وفي ما يؤثر على الوسطي تغيّر الكلفة نفسها.</summary>
    public void EnsureCanReprice() =>
        Ensure(Kind == BillKind.Output && !IsInput && !IsOrder && !IsAssembly && !AffectsCostPrice, "RepriceType", Messages.RepriceTypeNotSuitable, Name);

    public void EnsureCanDelete(bool isUsed)
    {
        Ensure(!IsSystem, "BillTypeSystem", Messages.BillTypeSystemDelete, Name);
        Ensure(!isUsed, "MamE0150", Messages.BillTypeInUse, Name);
    }
}
