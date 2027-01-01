using System.ComponentModel.DataAnnotations;

namespace AlMamoun.Contracts.DTOs.Settings;

/// <summary>خيارات الملف التي تغيّر عمل البرنامج. الحقل الذي لا يُرسل يبقى كما هو.</summary>
public sealed record FileSettingsRequest
{
    // ── الفترة ────────────────────────────────────────────────────
    /// <summary>أول يوم في السنة المالية.</summary>
    public DateTime? PeriodStart { get; init; }
    /// <summary>آخر يوم في السنة المالية.</summary>
    public DateTime? PeriodEnd { get; init; }
    /// <summary>أول يوم مفتوح: لا يُضاف ولا يُعدّل ولا يُحذف مستند تاريخه قبله. التاريخ 1980-01-01 يلغيه.</summary>
    public DateTime? StopDate { get; init; }
    /// <summary>هل للفواتير تاريخ إيقاف خاص، زيادة على StopDate؟</summary>
    public bool? BillsAreStopped { get; init; }
    /// <summary>أول يوم مفتوح للفواتير. يعمل مع BillsAreStopped.</summary>
    public DateTime? BillStopDate { get; init; }
    /// <summary>إغلاق آلي لكل يوم مضى عليه أكثر من هذا العدد من الأيام. الصفر يلغيه.</summary>
    [Range(0, 36500)]
    public int? StopDays { get; init; }

    // ── الفروع ────────────────────────────────────────────────────────────
    /// <summary>المستند لا يقبل إلا بطاقات فرعه، والكمية تُفحص في كل فرع أيضاً. لا أثر له قبل إضافة فرعين.</summary>
    public bool? BranchesAreEnabled { get; init; }
    /// <summary>حجب بطاقات بعينها عن مستخدم بعينه. عند التفعيل لا يرى غير المدراء أي حساب أو مركز أو مادة أو مستودع حتى تُعيَّن لهم من card-permissions.</summary>
    public bool? CardPermissionsAreEnabled { get; init; }
    /// <summary>تسجيل عمليات المستخدمين. لا أثر رجعياً له. العرض والإفراغ من user-logs.</summary>
    public bool? OperationsAreLogged { get; init; }

    // ── العرض ─────────────────────────────────────────────────────────────
    /// <summary>عدد المنازل العشرية عند عرض الأسعار والمبالغ.</summary>
    [Range(0, 9)] public int? PriceDecimals { get; init; }
    [Range(0, 9)] public int? QuantityDecimals { get; init; }
    [Range(0, 9)] public int? CurrencyRateDecimals { get; init; }

    // ── البطاقات ──────────────────────────────────────────────────────────
    /// <summary>يمنع تكرار الباركود بين المواد.</summary>
    public bool? MaterialBarcodeIsUnique { get; init; }
    public bool? MaterialNameCanRepeat { get; init; }
    /// <summary>الزبون الذي يُضاف دون حساب يُنشأ حسابه تحت CustomerParentAccountId.</summary>
    public bool? CustomerAccountIsAutomatic { get; init; }
    /// <summary>Guid.Empty يلغي الحساب.</summary>
    public Guid? CustomerParentAccountId { get; init; }

    // ── الحركات ───────────────────────────────────────────────────────────
    /// <summary>إذا كان معطلاً ينبّه البرنامج عند تكرار رقم الورقة المالية في النمط نفسه.</summary>
    public bool? ChequeNumberCanRepeat { get; init; }
    /// <summary>حدود الكمية تُفحص في كل مستودع وحده، وإلا ففي مجموع المستودعات.</summary>
    public bool? StockIsCheckedPerStore { get; init; }
    /// <summary>يمنع ترحيل فاتورة إخراج تجعل الكمية سالبة. إذا كان معطلاً يكتفي البرنامج بالتنبيه.</summary>
    public bool? NegativeStockIsPrevented { get; init; }
    /// <summary>ينبّه عند ترحيل فاتورة إخراج لزبون عليه فواتير مستحقة لم تُسدَّد.</summary>
    public bool? OverdueCustomersAreChecked { get; init; }
    /// <summary>يمنع استعمال المستودع الذي تحته مستودعات.</summary>
    public bool? MainStoreIsPrevented { get; init; }
    /// <summary>يمنع استعمال مركز الكلفة الذي تحته مراكز.</summary>
    public bool? MainCostCenterIsPrevented { get; init; }
    /// <summary>يمنع وضع المواد في المجموعة التي تحتها مجموعات.</summary>
    public bool? MainGroupIsPrevented { get; init; }
    /// <summary>موافقته على طلبية بيع تغني عن بقية الموافقات. Guid.Empty يلغيه.</summary>
    public Guid? SalesManagerId { get; init; }
    /// <summary>موافقته على طلبية شراء تغني عن بقية الموافقات. Guid.Empty يلغيه.</summary>
    public Guid? PurchaseManagerId { get; init; }
    /// <summary>من يلغي موافقته على طلبية لا تُلغى معها الموافقات التي جاءت بعدها.</summary>
    public bool? LaterApprovalsAreKept { get; init; }
    /// <summary>التنبيه إلى تجاوز الموازنات التقديرية عند ترحيل القيود وحفظ الطلبيات.</summary>
    public bool? BudgetsAreChecked { get; init; }
    /// <summary>نمط سند القيد الافتتاحي. قائمة التدفقات النقدية تعدّ قيوده رصيد أول المدة. Guid.Empty يلغيه.</summary>
    public Guid? OpeningVoucherTypeId { get; init; }
    /// <summary>حساب أرباح السنة في القوائم المالية. Guid.Empty يلغيه.</summary>
    public Guid? ProfitAccountId { get; init; }
}

/// <param name="PeriodStart">null إذا لم يُسجّل في القاعدة.</param>
/// <param name="DefaultCurrencyId">للقراءة فقط، لأن كل الأرصدة مسجّلة بها.</param>
public sealed record FileSettingsResponse(
    DateTime? PeriodStart, DateTime? PeriodEnd, DateTime? StopDate, bool BillsAreStopped, DateTime? BillStopDate, int StopDays, Guid DefaultCurrencyId,
    int PriceDecimals, int QuantityDecimals, int CurrencyRateDecimals,
    bool MaterialBarcodeIsUnique, bool MaterialNameCanRepeat, bool CustomerAccountIsAutomatic, Guid CustomerParentAccountId,
    bool ChequeNumberCanRepeat, bool StockIsCheckedPerStore, bool NegativeStockIsPrevented, bool OverdueCustomersAreChecked,
    bool MainStoreIsPrevented, bool MainCostCenterIsPrevented, bool MainGroupIsPrevented, bool BranchesAreEnabled, bool CardPermissionsAreEnabled, bool OperationsAreLogged,
    Guid SalesManagerId, Guid PurchaseManagerId, bool LaterApprovalsAreKept, bool BudgetsAreChecked,
    Guid OpeningVoucherTypeId, Guid ProfitAccountId);
