namespace AlMamoun.Domain.FixedAssets.Assets;

/// <summary>بطاقة أصل فرعية (قطعة برقم تسلسلي). الجدول: ad000</summary>
public class AssetItem : AggregateRoot, IBranchDocument
{
    public int Number { get; private set; }  // Number (float)
    public string SerialNumber { get; private set; } = string.Empty;  // SN
    public Guid ParentId { get; private set; }  // ParentGUID
    public decimal InValue { get; private set; }  // InVal
    public Guid InCurrencyId { get; private set; }  // InCurrencyGUID
    public decimal InCurrencyRate { get; private set; }  // InCurrencyVal
    public DateTime InDate { get; private set; } = NoDate;
    public decimal OutValue { get; private set; }  // OutVal
    public Guid OutCurrencyId { get; private set; }  // OutCurrencyGUID
    public decimal OutCurrencyRate { get; private set; }  // OutCurrencyVal
    public DateTime OutDate { get; private set; } = NoDate;
    public decimal AddedValue { get; private set; }  // AddedVal
    public decimal DeductValue { get; private set; }  // DeductVal
    public decimal MaintenValue { get; private set; }  // MaintenVal
    public decimal DeprecationValue { get; private set; }  // DeprecationVal
    public string PurchaseOrder { get; private set; } = string.Empty;
    public DateTime PurchaseOrderDate { get; private set; } = NoDate;
    public string Model { get; private set; } = string.Empty;
    public string Origin { get; private set; } = string.Empty;
    public string Company { get; private set; } = string.Empty;
    public DateTime ManufacturingDate { get; private set; } = NoDate;  // ManufDate
    public string Supplier { get; private set; } = string.Empty;
    public string LKind { get; private set; } = string.Empty;
    public string LetterOfCreditNumber { get; private set; } = string.Empty;  // LCNum
    public DateTime LetterOfCreditDate { get; private set; } = NoDate;  // LCDate
    public string ImportPermit { get; private set; } = string.Empty;
    public DateTime ArrivalDate { get; private set; } = NoDate;  // ArrvDate
    public string ArrivalPlace { get; private set; } = string.Empty;  // ArrvPlace
    public string CustomsStatement { get; private set; } = string.Empty;
    public string CustomsCost { get; private set; } = string.Empty;
    public DateTime CustomsDate { get; private set; } = NoDate;
    public string ContractGuaranty { get; private set; } = string.Empty;
    public DateTime ContractGuarantyDate { get; private set; } = NoDate;
    public DateTime ContractGuarantyEndDate { get; private set; } = NoDate;
    public string JobPolicy { get; private set; } = string.Empty;
    public string Notes { get; private set; } = string.Empty;
    public decimal ScrapValue { get; private set; }
    public Guid BillId { get; private set; }  // BillGUID
    public int UseFlag { get; private set; }  // UseFlag (float)
    public decimal DailyRental { get; private set; }
    public string Site { get; private set; } = string.Empty;  // SITE
    public string Guarantee { get; private set; } = string.Empty;  // GUARANTEE
    public DateTime GuaranteeBeginDate { get; private set; } = NoDate;  // GUARANTEE_BEGINDATE
    public DateTime GuaranteeEndDate { get; private set; } = NoDate;  // GUARANTEE_ENDDATE
    public string Department { get; private set; } = string.Empty;  // DEPARTMENT
    public string Barcode { get; private set; } = string.Empty;  // BARCODE
    public int Security { get; private set; }
    public Guid CostCenterId { get; private set; }  // CoGuid
    public Guid BranchId { get; private set; }  // BrGuid
    public int Status { get; private set; }  // status
    public Guid SerialNumberId { get; private set; }  // SnGuid
    public decimal Age { get; private set; }

    private AssetItem() { }

    public AssetItem(Guid parentId)
    {
        ParentId = NotEmpty(parentId);
    }

    public void SetBranch(Guid branchId) => BranchId = branchId;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? number = null, string? serialNumber = null, string? model = null, string? origin = null,
        string? company = null, DateTime? manufacturingDate = null, string? lKind = null, string? jobPolicy = null,
        string? notes = null, int? useFlag = null, decimal? dailyRental = null, string? site = null,
        string? guarantee = null, DateTime? guaranteeBeginDate = null, DateTime? guaranteeEndDate = null,
        string? department = null, string? barcode = null, int? security = null, Guid? costCenterId = null,
        Guid? branchId = null, int? status = null, Guid? serialNumberId = null, decimal? age = null)
    {
        Number = number ?? Number;
        SerialNumber = Limit(serialNumber, SerialNumber, 250);
        Model = Limit(model, Model, 250);
        Origin = Limit(origin, Origin, 250);
        Company = Limit(company, Company, 250);
        ManufacturingDate = manufacturingDate ?? ManufacturingDate;
        LKind = Limit(lKind, LKind, 250);
        JobPolicy = Limit(jobPolicy, JobPolicy, 250);
        Notes = Limit(notes, Notes, 250);
        UseFlag = useFlag ?? UseFlag;
        DailyRental = dailyRental ?? DailyRental;
        Site = Limit(site, Site, 250);
        Guarantee = Limit(guarantee, Guarantee, 250);
        GuaranteeBeginDate = guaranteeBeginDate ?? GuaranteeBeginDate;
        GuaranteeEndDate = guaranteeEndDate ?? GuaranteeEndDate;
        Department = Limit(department, Department, 250);
        Barcode = Limit(barcode, Barcode, 250);
        Security = security ?? Security;
        CostCenterId = costCenterId ?? CostCenterId;
        BranchId = branchId ?? BranchId;
        Status = status ?? Status;
        SerialNumberId = serialNumberId ?? SerialNumberId;
        Age = age ?? Age;
    }

    /// <summary>بيانات الشراء والاعتماد والجمارك. يعدّل القيم الممررة فقط.</summary>
    public void SetPurchase(
        decimal? inValue = null, Guid? inCurrencyId = null, decimal? inCurrencyRate = null, DateTime? inDate = null,
        string? purchaseOrder = null, DateTime? purchaseOrderDate = null, string? supplier = null,
        string? letterOfCreditNumber = null, DateTime? letterOfCreditDate = null, string? importPermit = null,
        DateTime? arrivalDate = null, string? arrivalPlace = null, string? customsStatement = null,
        string? customsCost = null, DateTime? customsDate = null, string? contractGuaranty = null,
        DateTime? contractGuarantyDate = null, DateTime? contractGuarantyEndDate = null, Guid? billId = null)
    {
        InValue = inValue ?? InValue;
        InCurrencyId = inCurrencyId ?? InCurrencyId;
        InCurrencyRate = inCurrencyRate ?? InCurrencyRate;
        InDate = inDate ?? InDate;
        PurchaseOrder = Limit(purchaseOrder, PurchaseOrder, 250);
        PurchaseOrderDate = purchaseOrderDate ?? PurchaseOrderDate;
        Supplier = Limit(supplier, Supplier, 250);
        LetterOfCreditNumber = Limit(letterOfCreditNumber, LetterOfCreditNumber, 250);
        LetterOfCreditDate = letterOfCreditDate ?? LetterOfCreditDate;
        ImportPermit = Limit(importPermit, ImportPermit, 250);
        ArrivalDate = arrivalDate ?? ArrivalDate;
        ArrivalPlace = Limit(arrivalPlace, ArrivalPlace, 250);
        CustomsStatement = Limit(customsStatement, CustomsStatement, 250);
        CustomsCost = Limit(customsCost, CustomsCost, 21);
        CustomsDate = customsDate ?? CustomsDate;
        ContractGuaranty = Limit(contractGuaranty, ContractGuaranty, 250);
        ContractGuarantyDate = contractGuarantyDate ?? ContractGuarantyDate;
        ContractGuarantyEndDate = contractGuarantyEndDate ?? ContractGuarantyEndDate;
        BillId = billId ?? BillId;
    }

    /// <summary>بيانات الإخراج والقيم المتراكمة. يعدّل القيم الممررة فقط.</summary>
    public void SetDisposal(
        decimal? outValue = null, Guid? outCurrencyId = null, decimal? outCurrencyRate = null,
        DateTime? outDate = null, decimal? addedValue = null, decimal? deductValue = null,
        decimal? maintenValue = null, decimal? deprecationValue = null, decimal? scrapValue = null)
    {
        OutValue = outValue ?? OutValue;
        OutCurrencyId = outCurrencyId ?? OutCurrencyId;
        OutCurrencyRate = outCurrencyRate ?? OutCurrencyRate;
        OutDate = outDate ?? OutDate;
        AddedValue = addedValue ?? AddedValue;
        DeductValue = deductValue ?? DeductValue;
        MaintenValue = maintenValue ?? MaintenValue;
        DeprecationValue = deprecationValue ?? DeprecationValue;
        ScrapValue = scrapValue ?? ScrapValue;
    }
}
