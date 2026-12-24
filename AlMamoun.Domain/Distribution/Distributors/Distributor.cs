namespace AlMamoun.Domain.Distribution.Distributors;

/// <summary>موزع وإعداداته. الجدول: Distributor000</summary>
public class Distributor : CardEntity, IBranchCard
{
    public Guid HierarchyId { get; private set; }  // HierarchyGUID
    public Guid VanId { get; private set; }  // VanGUID
    public Guid StoreId { get; private set; }  // StoreGUID
    public string PalmUserName { get; private set; } = string.Empty;
    public Guid MaterialGroupId { get; private set; }  // MatGroupGUID
    public Guid CustomerAccountId { get; private set; }  // CustAccGUID
    public Guid AccountId { get; private set; }  // AccountGUID
    public Guid ExportStoreId { get; private set; }  // ExportStoreGUID
    public Guid ExportCostId { get; private set; }  // ExportCostGUID
    public string MaterialSortField { get; private set; } = string.Empty;  // MatSortFld
    public string CustomerSortField { get; private set; } = string.Empty;  // CustSortFld
    public DateTime LedgerStartDate { get; private set; } = NoDate;  // GLStartDate
    public DateTime LedgerEndDate { get; private set; } = NoDate;  // GLEndDate
    public int LedgerStartDateFlag { get; private set; }  // GLStartDateFlag
    public int ExportAccountFlag { get; private set; }  // ExportAccFlag
    public int ExportStoreFlag { get; private set; }
    public int ExportCostsFlag { get; private set; }
    public int MaterialConditionNumber { get; private set; }  // MatCondId
    public int CustomerConditionNumber { get; private set; }  // CustCondId
    public int ExportSerialNumberFlag { get; private set; }  // ExportSerialNumFlag
    public int ExportEmptyMaterialFlag { get; private set; }
    public string License { get; private set; } = string.Empty;
    public Guid PrimSalesmanId { get; private set; }  // PrimSalesmanGUID
    public Guid AssisSalesmanId { get; private set; }  // AssisSalesmanGUID
    public Guid DriverAccountId { get; private set; }  // DriverAccGUID
    public Guid TypeId { get; private set; }  // TypeGuid
    public int CurrentSalesman { get; private set; }  // CurrSaleMan
    public int VisitPerDay { get; private set; }
    public int ItemDiscountType { get; private set; }  // ItemDiscType
    public Guid CustomersAccountId { get; private set; }  // CustomersAccGUID
    public bool AutoPostBill { get; private set; }
    public bool AutoGenerateBillEntry { get; private set; }  // AutoGenBillEntry
    public bool AccessByBarcode { get; private set; }
    public bool NoOvertakeMaxDebit { get; private set; }
    public bool CustomerBalanceByJobCost { get; private set; }  // CustBalanceByJobCost
    public bool OutNegative { get; private set; }
    public bool CanChangePrice { get; private set; }
    public bool ShowTodayRoute { get; private set; }
    public bool UseCustomerLastPrice { get; private set; }  // UseCustLastPrice
    public bool ExportAllCustomerDetailFlag { get; private set; }  // ExportAllCustDetailFlag
    public bool CustomerBarcodeHasValidate { get; private set; }  // CustBarcodeHasValidate
    public int DefaultPayType { get; private set; }
    public string DistributorPassword { get; private set; } = string.Empty;
    public string SupervisorPassword { get; private set; } = string.Empty;
    public long BranchMask { get; private set; }  // branchMask
    public bool CanChangeCustomerBarcode { get; private set; }  // CanChangeCustBarcode
    public int PrintPrice { get; private set; }
    public bool ExportOffers { get; private set; }
    public bool CheckBillOffers { get; private set; }
    public bool CanAddBonus { get; private set; }
    public bool AddMaterialByBarcode { get; private set; }  // AddMatByBarcode
    public bool CanUpdateOffer { get; private set; }
    public bool ExportAfterZeroAccount { get; private set; }  // ExportAfterZeroAcc
    public bool CanAddCustomer { get; private set; }
    public bool ChangeCustomerCard { get; private set; }  // ChangeCustCard
    public bool IsSync { get; private set; }
    public Guid MaterialConditionId { get; private set; }  // MatCondGUID
    public Guid CustomerConditionId { get; private set; }  // CustCondGUID
    public int DeviceType { get; private set; }
    public bool ExportCustomerAccount { get; private set; }  // ExportCustAcc
    public bool AccessByRfid { get; private set; }  // AccessByRFID
    public bool IgnoreNoDetailsVisits { get; private set; }
    public bool ExportCustomerAccountDays { get; private set; }  // ExportCustAccDays
    public int ExportCustomerAccountDaysNumber { get; private set; }  // ExportCustAccDaysNumber
    public bool ExportDetailedCustomerAccount { get; private set; }  // ExportDetailedCustAcc
    public bool ExportCustomerInRouteOnly { get; private set; }  // ExportCustInRouteOnly
    public int OutRouteVisitsNumber { get; private set; }
    public bool CanUpdateBill { get; private set; }
    public bool CanDeleteBill { get; private set; }
    public bool EndVisitByBarcode { get; private set; }
    public int UseStockOfCustomer { get; private set; }  // UseStockOfCust
    public int UseShelfShare { get; private set; }
    public int UseActivity { get; private set; }
    public int UseCustomerTarget { get; private set; }  // UseCustTarget
    public int ShowCustomerInfo { get; private set; }  // ShowCustInfo
    public int ShowQuestionnaire { get; private set; }
    public int ShowBills { get; private set; }
    public int ShowEntries { get; private set; }
    public int ShowRequiredMaterials { get; private set; }
    public bool SpecifyOrder { get; private set; }
    public int LastBillNumber { get; private set; }  // LastBuNumber
    public int LastEnNumber { get; private set; }
    public string UploadPassword { get; private set; } = string.Empty;
    public int ResetDaily { get; private set; }
    public int UseCustomerPrice { get; private set; }
    public bool HideEmptyMaterialInEntryBills { get; private set; }  // HideEmptyMatInEntryBills
    public bool CanUseGprs { get; private set; }  // CanUseGPRS
    public Guid VerificationStore { get; private set; }
    public Guid GprsTransferTypeId { get; private set; }  // GPRSTransferType
    public Guid UploadBranch { get; private set; }
    public decimal AverageVisitPeriod { get; private set; }
    public bool ShowNearbyCustomersOnly { get; private set; }
    public int NewCustomerDefaultPrice { get; private set; }
    public int CanUseExpenses { get; private set; }
    public Guid UserId { get; private set; }  // UserGuid

    private Distributor() { }

    public Distributor(string code, string name)
    {
        SetCard(code, name);
    }

    public void SetBranches(long mask) => BranchMask = mask;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? code = null, string? name = null, string? latinName = null, int? number = null, int? security = null,
        Guid? hierarchyId = null, string? palmUserName = null, Guid? materialGroupId = null,
        string? materialSortField = null, string? customerSortField = null, int? materialConditionNumber = null,
        int? customerConditionNumber = null, Guid? typeId = null, int? currentSalesman = null,
        int? visitPerDay = null, int? itemDiscountType = null, bool? customerBalanceByJobCost = null,
        int? defaultPayType = null, long? branchMask = null, Guid? materialConditionId = null,
        Guid? customerConditionId = null, int? outRouteVisitsNumber = null, int? lastBillNumber = null,
        int? lastEnNumber = null, Guid? verificationStore = null, decimal? averageVisitPeriod = null,
        int? newCustomerDefaultPrice = null, Guid? userId = null)
    {
        SetCard(code, name, latinName, number, security);
        HierarchyId = hierarchyId ?? HierarchyId;
        PalmUserName = Limit(palmUserName, PalmUserName, 250);
        MaterialGroupId = materialGroupId ?? MaterialGroupId;
        MaterialSortField = Limit(materialSortField, MaterialSortField, 250);
        CustomerSortField = Limit(customerSortField, CustomerSortField, 250);
        MaterialConditionNumber = materialConditionNumber ?? MaterialConditionNumber;
        CustomerConditionNumber = customerConditionNumber ?? CustomerConditionNumber;
        TypeId = typeId ?? TypeId;
        CurrentSalesman = currentSalesman ?? CurrentSalesman;
        VisitPerDay = visitPerDay ?? VisitPerDay;
        ItemDiscountType = itemDiscountType ?? ItemDiscountType;
        CustomerBalanceByJobCost = customerBalanceByJobCost ?? CustomerBalanceByJobCost;
        DefaultPayType = defaultPayType ?? DefaultPayType;
        BranchMask = branchMask ?? BranchMask;
        MaterialConditionId = materialConditionId ?? MaterialConditionId;
        CustomerConditionId = customerConditionId ?? CustomerConditionId;
        OutRouteVisitsNumber = outRouteVisitsNumber ?? OutRouteVisitsNumber;
        LastBillNumber = lastBillNumber ?? LastBillNumber;
        LastEnNumber = lastEnNumber ?? LastEnNumber;
        VerificationStore = verificationStore ?? VerificationStore;
        AverageVisitPeriod = averageVisitPeriod ?? AverageVisitPeriod;
        NewCustomerDefaultPrice = newCustomerDefaultPrice ?? NewCustomerDefaultPrice;
        UserId = userId ?? UserId;
    }

    /// <summary>الحسابات والمستودعات والمندوبون. يعدّل القيم الممررة فقط.</summary>
    public void SetAccounts(
        Guid? vanId = null, Guid? storeId = null, Guid? customerAccountId = null, Guid? accountId = null,
        Guid? exportStoreId = null, Guid? exportCostId = null, Guid? primSalesmanId = null,
        Guid? assisSalesmanId = null, Guid? driverAccountId = null, Guid? customersAccountId = null)
    {
        VanId = vanId ?? VanId;
        StoreId = storeId ?? StoreId;
        CustomerAccountId = customerAccountId ?? CustomerAccountId;
        AccountId = accountId ?? AccountId;
        ExportStoreId = exportStoreId ?? ExportStoreId;
        ExportCostId = exportCostId ?? ExportCostId;
        PrimSalesmanId = primSalesmanId ?? PrimSalesmanId;
        AssisSalesmanId = assisSalesmanId ?? AssisSalesmanId;
        DriverAccountId = driverAccountId ?? DriverAccountId;
        CustomersAccountId = customersAccountId ?? CustomersAccountId;
    }

    /// <summary>التصدير إلى جهاز الموزع. يعدّل القيم الممررة فقط.</summary>
    public void SetExport(
        DateTime? ledgerStartDate = null, DateTime? ledgerEndDate = null, int? ledgerStartDateFlag = null,
        int? exportAccountFlag = null, int? exportStoreFlag = null, int? exportCostsFlag = null,
        int? exportSerialNumberFlag = null, int? exportEmptyMaterialFlag = null, string? license = null,
        bool? exportAllCustomerDetailFlag = null, string? distributorPassword = null,
        string? supervisorPassword = null, bool? exportOffers = null, bool? exportAfterZeroAccount = null,
        bool? isSync = null, int? deviceType = null, bool? exportCustomerAccount = null,
        bool? exportCustomerAccountDays = null, int? exportCustomerAccountDaysNumber = null,
        bool? exportDetailedCustomerAccount = null, bool? exportCustomerInRouteOnly = null,
        string? uploadPassword = null, int? resetDaily = null, Guid? gprsTransferTypeId = null,
        Guid? uploadBranch = null)
    {
        LedgerStartDate = ledgerStartDate ?? LedgerStartDate;
        LedgerEndDate = ledgerEndDate ?? LedgerEndDate;
        LedgerStartDateFlag = ledgerStartDateFlag ?? LedgerStartDateFlag;
        ExportAccountFlag = exportAccountFlag ?? ExportAccountFlag;
        ExportStoreFlag = exportStoreFlag ?? ExportStoreFlag;
        ExportCostsFlag = exportCostsFlag ?? ExportCostsFlag;
        ExportSerialNumberFlag = exportSerialNumberFlag ?? ExportSerialNumberFlag;
        ExportEmptyMaterialFlag = exportEmptyMaterialFlag ?? ExportEmptyMaterialFlag;
        License = Limit(license, License, 250);
        ExportAllCustomerDetailFlag = exportAllCustomerDetailFlag ?? ExportAllCustomerDetailFlag;
        DistributorPassword = Limit(distributorPassword, DistributorPassword, 250);
        SupervisorPassword = Limit(supervisorPassword, SupervisorPassword, 250);
        ExportOffers = exportOffers ?? ExportOffers;
        ExportAfterZeroAccount = exportAfterZeroAccount ?? ExportAfterZeroAccount;
        IsSync = isSync ?? IsSync;
        DeviceType = deviceType ?? DeviceType;
        ExportCustomerAccount = exportCustomerAccount ?? ExportCustomerAccount;
        ExportCustomerAccountDays = exportCustomerAccountDays ?? ExportCustomerAccountDays;
        ExportCustomerAccountDaysNumber = exportCustomerAccountDaysNumber ?? ExportCustomerAccountDaysNumber;
        ExportDetailedCustomerAccount = exportDetailedCustomerAccount ?? ExportDetailedCustomerAccount;
        ExportCustomerInRouteOnly = exportCustomerInRouteOnly ?? ExportCustomerInRouteOnly;
        UploadPassword = Limit(uploadPassword, UploadPassword, 250);
        ResetDaily = resetDaily ?? ResetDaily;
        GprsTransferTypeId = gprsTransferTypeId ?? GprsTransferTypeId;
        UploadBranch = uploadBranch ?? UploadBranch;
    }

    /// <summary>صلاحيات الموزع على الجهاز. يعدّل القيم الممررة فقط.</summary>
    public void SetPermissions(
        bool? autoPostBill = null, bool? autoGenerateBillEntry = null, bool? accessByBarcode = null,
        bool? noOvertakeMaxDebit = null, bool? outNegative = null, bool? canChangePrice = null,
        bool? showTodayRoute = null, bool? useCustomerLastPrice = null, bool? customerBarcodeHasValidate = null,
        bool? canChangeCustomerBarcode = null, int? printPrice = null, bool? checkBillOffers = null,
        bool? canAddBonus = null, bool? addMaterialByBarcode = null, bool? canUpdateOffer = null,
        bool? canAddCustomer = null, bool? changeCustomerCard = null, bool? accessByRfid = null,
        bool? ignoreNoDetailsVisits = null, bool? canUpdateBill = null, bool? canDeleteBill = null,
        bool? endVisitByBarcode = null, int? useStockOfCustomer = null, int? useShelfShare = null,
        int? useActivity = null, int? useCustomerTarget = null, int? showCustomerInfo = null,
        int? showQuestionnaire = null, int? showBills = null, int? showEntries = null,
        int? showRequiredMaterials = null, bool? specifyOrder = null, int? useCustomerPrice = null,
        bool? hideEmptyMaterialInEntryBills = null, bool? canUseGprs = null, bool? showNearbyCustomersOnly = null,
        int? canUseExpenses = null)
    {
        AutoPostBill = autoPostBill ?? AutoPostBill;
        AutoGenerateBillEntry = autoGenerateBillEntry ?? AutoGenerateBillEntry;
        AccessByBarcode = accessByBarcode ?? AccessByBarcode;
        NoOvertakeMaxDebit = noOvertakeMaxDebit ?? NoOvertakeMaxDebit;
        OutNegative = outNegative ?? OutNegative;
        CanChangePrice = canChangePrice ?? CanChangePrice;
        ShowTodayRoute = showTodayRoute ?? ShowTodayRoute;
        UseCustomerLastPrice = useCustomerLastPrice ?? UseCustomerLastPrice;
        CustomerBarcodeHasValidate = customerBarcodeHasValidate ?? CustomerBarcodeHasValidate;
        CanChangeCustomerBarcode = canChangeCustomerBarcode ?? CanChangeCustomerBarcode;
        PrintPrice = printPrice ?? PrintPrice;
        CheckBillOffers = checkBillOffers ?? CheckBillOffers;
        CanAddBonus = canAddBonus ?? CanAddBonus;
        AddMaterialByBarcode = addMaterialByBarcode ?? AddMaterialByBarcode;
        CanUpdateOffer = canUpdateOffer ?? CanUpdateOffer;
        CanAddCustomer = canAddCustomer ?? CanAddCustomer;
        ChangeCustomerCard = changeCustomerCard ?? ChangeCustomerCard;
        AccessByRfid = accessByRfid ?? AccessByRfid;
        IgnoreNoDetailsVisits = ignoreNoDetailsVisits ?? IgnoreNoDetailsVisits;
        CanUpdateBill = canUpdateBill ?? CanUpdateBill;
        CanDeleteBill = canDeleteBill ?? CanDeleteBill;
        EndVisitByBarcode = endVisitByBarcode ?? EndVisitByBarcode;
        UseStockOfCustomer = useStockOfCustomer ?? UseStockOfCustomer;
        UseShelfShare = useShelfShare ?? UseShelfShare;
        UseActivity = useActivity ?? UseActivity;
        UseCustomerTarget = useCustomerTarget ?? UseCustomerTarget;
        ShowCustomerInfo = showCustomerInfo ?? ShowCustomerInfo;
        ShowQuestionnaire = showQuestionnaire ?? ShowQuestionnaire;
        ShowBills = showBills ?? ShowBills;
        ShowEntries = showEntries ?? ShowEntries;
        ShowRequiredMaterials = showRequiredMaterials ?? ShowRequiredMaterials;
        SpecifyOrder = specifyOrder ?? SpecifyOrder;
        UseCustomerPrice = useCustomerPrice ?? UseCustomerPrice;
        HideEmptyMaterialInEntryBills = hideEmptyMaterialInEntryBills ?? HideEmptyMaterialInEntryBills;
        CanUseGprs = canUseGprs ?? CanUseGprs;
        ShowNearbyCustomersOnly = showNearbyCustomersOnly ?? ShowNearbyCustomersOnly;
        CanUseExpenses = canUseExpenses ?? CanUseExpenses;
    }

    public void EnsureCanDelete(bool isUsed) =>
        Ensure(!isUsed, "MamE0601", Messages.DistributorInUse);
}
