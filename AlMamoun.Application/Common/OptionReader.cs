using System.Globalization;
using AlMamoun.Domain.Settings;

namespace AlMamoun.Application.Common;

/// <summary>أسماء خيارات الملف كما هي مخزّنة في القاعدة.</summary>
internal static class OptionNames
{
    public const string PeriodStart = "AmnCfg_FPDate";
    public const string PeriodEnd = "AmnCfg_EPDate";
    /// <summary>أول يوم مفتوح، وما قبله مغلق. انظر DocumentLock.</summary>
    public const string StopDate = "AmnCfg_StopDate";
    public const string BillsAreStopped = "AmnCfg_IsBillStoped";
    public const string BillStopDate = "AmnCfg_BillStopDate";
    public const string StopDays = "AmnCfg_StopDays";
    public const string DefaultCurrency = "AmnCfg_DefaultCurrency";
    /// <summary>المصدر: fnGetPeriod.</summary>
    public const string FirstDayOfWeek = "AmnCfg_StartOfWeekDay";
    public const string PriceDecimals = "AmnCfg_PricePrec";
    public const string QuantityDecimals = "AmnCfg_QtyPrec";
    public const string CurrencyRateDecimals = "AmnCfg_CurrPrec";
    /// <summary>منع تكرار الباركود بين المواد</summary>
    public const string MaterialBarcodeIsUnique = "AmnCfg_MatUniqueBarcode";
    /// <summary>السماح بتكرار اسم المادة</summary>
    public const string MaterialNameCanRepeat = "AmnCfg_CanDuplicateMatName";
    public const string CustomerAccountIsAutomatic = "AmnCfg_UseAutoAcc";
    public const string CustomerParentAccount = "AmnCfg_AutoAccPtr";
    public const string ChequeNumberCanRepeat = "AmnCfg_CanDuplicateCheckNumber";
    public const string StockIsCheckedPerStore = "AmnCfg_MatQtyByStore";
    public const string NegativeStockIsPrevented = "AmnCfg_NotAllowNegativeOut";
    /// <summary>التنبيه إلى الزبون الذي عليه فواتير مستحقة، عند ترحيل فاتورة إخراج له. المصدر: trg_bu000_StopCustomer.</summary>
    public const string OverdueCustomersAreChecked = "AmncfStopCustomer";
    public const string MainStoreIsPrevented = "AmncfNotallowmainStore";
    public const string MainCostCenterIsPrevented = "AmncfNotallowmainCost";
    public const string MainGroupIsPrevented = "AmncfNotallowmainGroup";
    /// <summary>خيار الأجهزة المحمولة: الحساب الذي يضاف تحته زبائنها. المصدر: trg_ac000_CheckConstraints.</summary>
    public const string PocketCustomersAccount = "Orders_PocketNewCustomersParentAccount";

    /// <summary>كم يوماً قبل انتهاء الصلاحية يبدأ التنبيه، لكل مستخدم.</summary>
    public const string ExpiryNoticeDays = "AmnCfg_NotificationPeriod";

    /// <summary>تفعيل الفروع. قاعدة البرنامج الأصلي تتبعه عند النسخ: BranchViews.</summary>
    public const string BranchesAreEnabled = "EnableBranches";

    /// <summary>حجب بطاقات بعينها عن مستخدم بعينه: CardPermission.</summary>
    public const string CardPermissionsAreEnabled = "EnableItemSecurity";

    /// <summary>تسجيل عمليات المستخدمين. المصدر: prcCopyBills.</summary>
    public const string OperationsAreLogged = "AmnCfg_UseLogging";

    /// <summary>أدنى درجة بين المستخدم وأدواره بدل أعلاها. المصدر: prcUser_RebuildSecurityTable.</summary>
    public const string LowestPermissionWins = "AmnCfg_PessimisticSecurity";

    /// <summary>موافقته على طلبية بيع تغني عن بقية الموافقات. المصدر: fnOrderApprovalState.</summary>
    public const string SalesManager = "SalesManager";
    public const string PurchaseManager = "PurchaseManager";
    /// <summary>من يلغي موافقته على طلبية لا تُلغى معها الموافقات التي بعدها. المصدر: prcInsertOrderApprovalState.</summary>
    public const string LaterApprovalsAreKept = "AmnOrders_PreventCancelApproval";

    /// <summary>التنبيه إلى تجاوز الموازنة التقديرية. المصدر: trg_ce000_post.</summary>
    public const string BudgetsAreChecked = "AmnCfg_CheckBudgetBal";

    /// <summary>نمط سند القيد الافتتاحي. المصدر: repCashFlow.</summary>
    public const string OpeningVoucherType = "FSCfg_OpeningEntryType";
    public const string ProfitAccount = "FSCfg_ProfitAccount";

    /// <summary>أول أسماء خيارات، قيمة كل منها نمط طلبيات شراء تُحسب كمياته متوفرة في خطط الشراء. المصدر: prcCalculateUnavailableQuantity.</summary>
    public const string PreparationSources = "AmnOrders_PreparationSources";

    /// <summary>خيارات لها قواعد، فتُعدّل من شاشة الإعدادات لا بالاسم.</summary>
    public static readonly string[] InSettings =
    [
        PeriodStart, PeriodEnd, StopDate, BillsAreStopped, BillStopDate, StopDays, DefaultCurrency, PriceDecimals, QuantityDecimals, CurrencyRateDecimals,
        MaterialBarcodeIsUnique, MaterialNameCanRepeat, CustomerAccountIsAutomatic, CustomerParentAccount,
        ChequeNumberCanRepeat, StockIsCheckedPerStore, NegativeStockIsPrevented, OverdueCustomersAreChecked,
        MainStoreIsPrevented, MainCostCenterIsPrevented, MainGroupIsPrevented, BranchesAreEnabled, CardPermissionsAreEnabled, OperationsAreLogged,
        SalesManager, PurchaseManager, LaterApprovalsAreKept, BudgetsAreChecked, OpeningVoucherType, ProfitAccount
    ];

    /// <summary>
    /// خيارات تغيّر بنية القاعدة نفسها (دقة الصفر)، فتغيير قيمتها وحدها يفسد عملها. المصدر: prc_InstallZeroValue.
    /// </summary>
    public static readonly string[] Structural =
        ["AmnCfgZerAccuracy", "AmnCfgZerAccuracyQty"];
}

/// <summary>قراءة خيارات الملف. المصدر: fnOption_Get.</summary>
internal static class OptionReader
{
    public static IQueryable<Option> OfFile(this IRepository<Option> options) =>
        options.Query().Where(o => o.Type == (int)OptionScope.File);

    /// <summary>هل الخيار مفعّل؟ الخيار غير الموجود غير مفعّل.</summary>
    public static Task<bool> IsOnAsync(this IRepository<Option> options, string name, CancellationToken ct) =>
        options.OfFile().AnyAsync(o => o.Name == name && o.Value == "1", ct);

    public static async Task<Guid> GetGuidAsync(this IRepository<Option> options, string name, CancellationToken ct) =>
        ToGuid(await options.OfFile().Where(o => o.Name == name).Select(o => o.Value).FirstOrDefaultAsync(ct));

    public static async Task<DateTime?> GetDateAsync(this IRepository<Option> options, string name, CancellationToken ct) =>
        ToDate(await options.OfFile().Where(o => o.Name == name).Select(o => o.Value).FirstOrDefaultAsync(ct));

    /// <summary>أول أيام الأسبوع. في الأصل: الأحد 1 وما بعده إلى السبت 7، و0 يعني السبت.</summary>
    public static async Task<DayOfWeek?> GetFirstDayOfWeekAsync(this IRepository<Option> options, CancellationToken ct) =>
        int.TryParse(await options.OfFile().Where(o => o.Name == OptionNames.FirstDayOfWeek).Select(o => o.Value).FirstOrDefaultAsync(ct), out var day)
            && day is >= 0 and <= 7 ? (DayOfWeek)((day + 6) % 7) : null;

    public static Guid ToGuid(string? value) => Guid.TryParse(value, out var id) ? id : Guid.Empty;

    public static int ToInt(string? value) =>
        int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out var number) ? number : 0;

    /// <summary>الصيغة المخزّنة yyyy-MM-dd، وفي الملفات القديمة اليوم قبل الشهر.</summary>
    public static DateTime? ToDate(string? value) =>
        DateTime.TryParseExact(value, ["yyyy-M-d", "d-M-yyyy", "yyyy/M/d", "d/M/yyyy"], CultureInfo.InvariantCulture, DateTimeStyles.None, out var date)
            ? date
            : null;
}
