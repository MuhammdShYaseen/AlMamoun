namespace AlMamoun.Contracts.DTOs.Security;

/// <summary>الحقل الذي لا يُرسل لا يقيّد الاختيار.</summary>
public sealed record UserLogFilter
{
    public DateTime? From { get; init; }
    public DateTime? To { get; init; }
    /// <summary>من له صلاحية سجله وحده يرى عملياته مهما أرسل.</summary>
    public Guid? UserId { get; init; }
    public IReadOnlyList<UserLogOperation>? Operations { get; init; }
    public IReadOnlyList<UserLogEvent>? Events { get; init; }
    /// <summary>أنماط الفواتير والسندات والأوراق.</summary>
    public IReadOnlyList<Guid>? TypeIds { get; init; }
    /// <summary>رقم المستند أو البطاقة.</summary>
    public int? Number { get; init; }
}

/// <param name="OperationName">نوع المستند أو البطاقة، أو اسم الشاشة.</param>
/// <param name="TypeName">نمط المستند.</param>
/// <param name="Notes">رمز البطاقة واسمها كما كانا، أو العملية على الورقة، أو مسار الطلب في الشاشات.</param>
public sealed record UserLogRow(
    Guid Id, DateTime Time, Guid UserId, string UserName, string Computer, UserLogOperation Operation, string OperationName, UserLogEvent Event, string EventName,
    Guid RecordId, int RecordNumber, Guid TypeId, string TypeName, Guid BranchId, string Notes);

/// <summary>ما يُفرَّغ من السجل. المدة مطلوبة.</summary>
public sealed record UserLogClearRequest
{
    public required DateTime From { get; init; }
    public required DateTime To { get; init; }
    public Guid? UserId { get; init; }
    public IReadOnlyList<UserLogOperation>? Operations { get; init; }
    public IReadOnlyList<UserLogEvent>? Events { get; init; }
}
