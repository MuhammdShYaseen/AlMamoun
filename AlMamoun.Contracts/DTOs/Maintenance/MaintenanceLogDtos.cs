namespace AlMamoun.Contracts.DTOs.Maintenance;

/// <summary>ما لم يُرسل لا يُقيّد.</summary>
public sealed record MaintenanceLogFilter
{
    public MaintenanceOperation? Operation { get; init; }
    /// <summary>يوم بدء العملية.</summary>
    public DateTime? From { get; init; }
    public DateTime? To { get; init; }
    public Guid? UserId { get; init; }
    public string? Computer { get; init; }
}

/// <param name="OperationName">اسم العملية، أو رقمها إذا لم تُعرف.</param>
/// <param name="End">null إذا توقفت العملية قبل نهايتها.</param>
/// <param name="Parameters">شروط العملية كما سجّلتها.</param>
/// <param name="ItemCount">عدد البنود. العملية الواحدة تسجّل 500 بند على الأكثر.</param>
/// <param name="Problems">ما لم يُصحّح منها.</param>
public sealed record MaintenanceLogSummary(
    Guid Id, MaintenanceOperation Operation, string OperationName, DateTime Start, DateTime? End, Guid UserId, string UserName, string Computer, string Parameters,
    int ItemCount, int Problems);

/// <param name="SourceId">البطاقة أو المستند.</param>
/// <param name="SourceName">اسمه الآن، أو فارغ إذا حُذف أو لم يُسجّل نوعه.</param>
public sealed record MaintenanceLogItemResponse(
    MaintenanceSeverity Severity, string SeverityName, DateTime Time, Guid SourceId, string SourceName, Guid OtherSourceId, string OtherSourceName, string Notes);

public sealed record MaintenanceLogDetails(MaintenanceLogSummary Log, IReadOnlyList<MaintenanceLogItemResponse> Items);
