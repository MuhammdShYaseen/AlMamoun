namespace AlMamoun.Domain.Security;

/// <summary>سجل عمليات المستخدمين. الجدول: lg000</summary>
public class UserLog : AggregateRoot
{
    public DateTime LogTime { get; private set; } = DateTime.Now;
    public Guid UserId { get; private set; }  // UserGUID
    public string Computer { get; private set; } = string.Empty;
    public int Operation { get; private set; }
    public decimal ReportId { get; private set; }  // RepId
    public Guid RecordId { get; private set; }  // RecGUID
    public Guid AccountId { get; private set; }  // AccGUID
    public Guid CustomerId { get; private set; }  // CustGUID
    public Guid MaterialId { get; private set; }  // MatGUID
    public Guid GroupId { get; private set; }  // GrpGUID
    public Guid StoreId { get; private set; }  // StoreGUID
    public Guid CostCenterId { get; private set; }  // CostGUID
    public Guid BranchId { get; private set; }  // Branch
    public Guid OtherId { get; private set; }  // OtherGUID
    public Guid CurrencyId { get; private set; }  // CurrencyGUID
    public decimal CurrencyRate { get; private set; }  // CurrencyVal
    public DateTime StartDate { get; private set; } = NoDate;
    public DateTime EndDate { get; private set; } = NoDate;
    public int MaterialConditionNumber { get; private set; }  // MatCondId
    public int CustomerConditionNumber { get; private set; }  // CustCondId
    public string Notes { get; private set; } = string.Empty;
    public int Category { get; private set; }
    public Guid SubId { get; private set; }  // SubGUID
    public int RecordNumber { get; private set; }  // RecNum
    public int OperationType { get; private set; }

    /// <summary>شاشة السجل في القاعدة الأصلية. المصدر: fnGetCardRecLog.</summary>
    public const int LogScreen = 0x200051B0;
    /// <summary>الدخول والخروج وكلمة المرور. الرقم خاص بالمأمون.</summary>
    public const int SessionScreen = 0x7A00F001;

    /// <summary>أرقام أحداث شاشة السجل تبدأ بعد هذا. المصدر: fnGetCardRecLog.</summary>
    private const int LogEventShift = UserLogEvent.LogStart - (UserLogEvent)2;

    private static long _last;

    /// <summary>ترتيب الإنشاء، لأن الوقت لا يكفي داخل العملية الواحدة. لا يُخزّن.</summary>
    public long Order { get; } = Interlocked.Increment(ref _last);

    public UserLogEvent Event => (UserLogOperation)Operation == UserLogOperation.Screen && ReportId == LogScreen
        ? (UserLogEvent)(OperationType + LogEventShift)
        : (UserLogEvent)OperationType;

    private UserLog() { }

    public UserLog(Guid userId, string computer, UserLogOperation operation, UserLogEvent happened)
    {
        UserId = userId;
        Computer = Limit(computer, Computer, 250);
        Operation = (int)operation;
        if (happened >= UserLogEvent.LogStart)
            (ReportId, OperationType) = (LogScreen, (int)happened - LogEventShift);
        else
            OperationType = (int)happened;
    }

    /// <summary>يجمع حدثين على السجل نفسه في عملية واحدة: ما أُضيف ثم عُدّل إضافة، وما عُدّل ثم حُذف حذف.</summary>
    /// <returns>false إذا أُضيف ثم حُذف، فلا يبقى ما يُسجّل.</returns>
    public bool Absorb(UserLog later)
    {
        if (Event == UserLogEvent.Add)
            return later.Event != UserLogEvent.Delete;
        OperationType = later.OperationType;
        if (later.Notes.Length > 0)
            Notes = later.Notes;
        return true;
    }

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        DateTime? logTime = null, Guid? userId = null, string? computer = null, int? operation = null,
        decimal? reportId = null, Guid? recordId = null, Guid? accountId = null, Guid? customerId = null,
        Guid? materialId = null, Guid? groupId = null, Guid? storeId = null, Guid? costCenterId = null,
        Guid? branchId = null, Guid? otherId = null, Guid? currencyId = null, decimal? currencyRate = null,
        DateTime? startDate = null, DateTime? endDate = null, int? materialConditionNumber = null,
        int? customerConditionNumber = null, string? notes = null, int? category = null, Guid? subId = null,
        int? recordNumber = null, int? operationType = null)
    {
        LogTime = logTime ?? LogTime;
        UserId = userId ?? UserId;
        Computer = Limit(computer, Computer, 250);
        Operation = operation ?? Operation;
        ReportId = reportId ?? ReportId;
        RecordId = recordId ?? RecordId;
        AccountId = accountId ?? AccountId;
        CustomerId = customerId ?? CustomerId;
        MaterialId = materialId ?? MaterialId;
        GroupId = groupId ?? GroupId;
        StoreId = storeId ?? StoreId;
        CostCenterId = costCenterId ?? CostCenterId;
        BranchId = branchId ?? BranchId;
        OtherId = otherId ?? OtherId;
        CurrencyId = currencyId ?? CurrencyId;
        CurrencyRate = currencyRate ?? CurrencyRate;
        StartDate = startDate ?? StartDate;
        EndDate = endDate ?? EndDate;
        MaterialConditionNumber = materialConditionNumber ?? MaterialConditionNumber;
        CustomerConditionNumber = customerConditionNumber ?? CustomerConditionNumber;
        Notes = Limit(notes, Notes, 300);
        Category = category ?? Category;
        SubId = subId ?? SubId;
        RecordNumber = recordNumber ?? RecordNumber;
        OperationType = operationType ?? OperationType;
    }
}
