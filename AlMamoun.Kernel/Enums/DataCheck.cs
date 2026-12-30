namespace AlMamoun.Kernel.Enums;

/// <summary>فحوص سلامة البيانات. أسماؤها في ملفات اللغة.</summary>
public enum DataCheck
{
    // الحسابات
    AccountTree = 101,
    AccountParentType = 102,
    AccountType = 103,
    AccountFinal = 104,
    AccountItems = 105,
    AccountChildren = 106,
    AccountCurrency = 107,
    AccountBranches = 108,
    AccountUsage = 109,

    // مراكز الكلفة
    CostCenterTree = 201,
    CostCenterItems = 202,

    // المواد
    MaterialGroupTree = 301,
    MaterialUnits = 302,
    MaterialSerials = 303,
    MaterialPriceType = 304,
    MaterialCurrency = 305,
    MaterialCodes = 306,

    // المستودعات
    StoreTree = 401,

    // العملات
    BaseCurrency = 501,

    // أنماط المستندات
    BillTypeStore = 601,
    BillTypeAccounts = 602,
    VoucherTypeAccount = 603,
    ChequeTypeAccounts = 604,

    // الفواتير
    BillCustomer = 701,
    BillCustomerAccount = 702,
    BillStore = 703,
    BillItemStore = 704,
    BillItemMaterial = 705,
    BillItemQuantity = 706,
    BillItemUnits = 707,
    BillCurrency = 708,
    BillTotals = 709,
    BillWithoutEntry = 710,
    BillWithoutItems = 711,
    OrphanBillItems = 712,
    TransferBills = 713,
    BillPayments = 714,

    // القيود
    EntryType = 801,
    EntryCurrency = 802,
    EntryForeignRate = 803,
    EntryTotals = 804,
    EntryUnbalanced = 805,
    EntryAccount = 806,
    EntryParentAccount = 807,
    EntryContraAccount = 808,
    EntryCostCenter = 809,
    EntryWithoutLines = 810,
    OrphanEntryLines = 811,
    EntryRepeatedSource = 812,
    DocumentRepeatedEntry = 813,
    EntryMissingSource = 814,
    OrphanEntrySources = 815,
    EntryBranches = 816,

    // الأوراق المالية
    ChequeAccount = 901,

    // الحقول
    EmptyValues = 1001
}
