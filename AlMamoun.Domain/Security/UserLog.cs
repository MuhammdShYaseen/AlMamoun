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
