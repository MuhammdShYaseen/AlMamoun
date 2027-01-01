namespace AlMamoun.Kernel.Enums;

/// <summary>ما تُعطى عليه الصلاحية. الأرقام من القاعدة الأصلية (ui000.ReportId) فلا تتغير. المصدر: دوال fnGetUser*Sec.</summary>
public enum PermissionSubject
{
    MaterialBalance = 0x11,
    AccountBalance = 0x12,
    MaterialLastPrice = 0x1A,
    AveragePrice = 0x1C,
    /// <summary>ترحيل قيد إلى حساب قبل تاريخ مطابقته. المصدر: trg_ce000_CheckConstraints.</summary>
    ChangeReconciled = 0x1024,
    /// <summary>تعديل أو حذف ما وُضعت عليه علامة مراجعة. المصدر: trg_en000_delete و trg_ch000_useFlag.</summary>
    ChangeReviewed = 0x1025,
    Bill = 0x10010000,
    JournalEntry = 0x10014000,
    Cheque = 0x10015000,
    Voucher = 0x10016000,
    Account = 0x10017000,
    Customer = 0x10018000,
    Material = 0x10019000,
    MaterialGroup = 0x1001A000,
    CostCenter = 0x1001B000,
    Store = 0x1001D000,
    Branch = 0x1001F000,
    AssemblyBill = 0x1002E000,
    Manufacturing = 0x20002040,
    MaterialCostCard = 0x20005C70,
    ModifyApprovedOrder = 0x20016F90,
    DeleteApprovedOrder = 0x20016F91,

    // ── شاشات لا يُعرف رقمها في القاعدة الأصلية. الأرقام خاصة بالمأمون، وتُخزّن بقيمة System خاصة به فلا يقرؤها غيره. انظر Screens.
    Currencies = 0x7A000001,
    Banks = 0x7A000002,
    Departments = 0x7A000003,
    AlternativeMaterials = 0x7A000004,
    MaterialCodes = 0x7A000005,
    MaterialTargets = 0x7A000006,
    MaterialPriceHistory = 0x7A000007,
    DiscountCards = 0x7A000008,
    SpecialOffers = 0x7A000009,
    DocumentTypes = 0x7A00000A,
    BranchCards = 0x7A00000B,
    CustomFields = 0x7A00000C,
    SavedConditions = 0x7A00000D,
    CustomReports = 0x7A00000E,
    Pictures = 0x7A00000F,
    Settings = 0x7A000010,
    PaymentTerms = 0x7A000011,
    DebtSettlements = 0x7A000012,
    AccountReconciliations = 0x7A000013,
    Allotments = 0x7A000014,
    Budgets = 0x7A000015,
    StockCounts = 0x7A000016,
    PackingLists = 0x7A000017,
    SerialNumbers = 0x7A000018,
    LoyaltyCustomers = 0x7A000019,
    PurchasePlans = 0x7A00001A,
    Evaluations = 0x7A00001B,
    OrderUsers = 0x7A00001C,
    CostPrices = 0x7A00001D,
    Closing = 0x7A00001E,
    NewYear = 0x7A00001F,
    LinkedFiles = 0x7A000020,
    Backups = 0x7A000021,
    Maintenance = 0x7A000022,
    ReviewMarks = 0x7A000023,
    AccountReports = 0x7A000024,
    FinancialReports = 0x7A000025,
    StockReports = 0x7A000026,
    SalesReports = 0x7A000027,
    CustomerReports = 0x7A000028,
    ChequeReports = 0x7A000029,
    OrderReports = 0x7A00002A,
    /// <summary>سجل العمليات كله. والإفراغ بصلاحية الحذف.</summary>
    UserLog = 0x7A00002B,
    /// <summary>عمليات المستخدم نفسه في السجل.</summary>
    OwnLog = 0x7A00002C,
    /// <summary>المستخدمون والأدوار وصلاحياتهم. للمدير وحده فلا تُعيَّن، ويُسجّل بها ما يتغير فيها.</summary>
    UserCards = 0x7A00002D,
    /// <summary>الاستيراد من ملف، لكل نوع صلاحيته. المصدر: الوثائق الرسمية.</summary>
    ImportCustomers = 0x7A00002E,
    ImportAccounts = 0x7A00002F,
    ImportMaterials = 0x7A000030,
    ImportBills = 0x7A000031,
    /// <summary>قراءة القيم من Excel.</summary>
    DataExchange = 0x7A000032,
    /// <summary>نقل البيانات بين الملفات بـ XML.</summary>
    XmlExport = 0x7A000033,
    XmlImport = 0x7A000034,
    /// <summary>ورق اللصاقات وتصاميمها.</summary>
    LabelDesigns = 0x7A000035,
    LabelPrinting = 0x7A000036,
    /// <summary>إعدادات الصفحة عند المستخدمين الآخرين. إعداداته هو لا تحتاجها.</summary>
    PrintStyles = 0x7A000037,
    BillLayouts = 0x7A000038
}
