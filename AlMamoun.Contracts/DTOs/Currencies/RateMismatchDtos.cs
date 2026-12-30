namespace AlMamoun.Contracts.DTOs.Currencies;

/// <summary>المستندات التي يخالف سعر عملتها سعر يومها في سجل الأسعار. الحقل الذي لا يُرسل لا يقيّد الاختيار.</summary>
public record RateMismatchFilter
{
    public DateTime? From { get; init; }
    public DateTime? To { get; init; }
    public IReadOnlyList<RatedDocument>? Kinds { get; init; }
    /// <summary>أنماط الفواتير والسندات والأوراق المالية.</summary>
    public IReadOnlyList<Guid>? TypeIds { get; init; }
    public Guid? CurrencyId { get; init; }
}

/// <param name="Rate">السعر في المستند، أو في أسطر منه.</param>
/// <param name="ListedRate">سعر اليوم في السجل، أو في بطاقة العملة.</param>
public sealed record RateMismatch(
    RatedDocument Kind, Guid Id, int Number, DateTime Date, Guid TypeId, string TypeName, Guid CurrencyId, string CurrencyCode, decimal Rate, decimal ListedRate);

/// <summary>تصحيح المستندات التي تعطيها هذه الشروط. المبالغ بعملاتها لا تتغير، ويُعاد ترحيل المرحّل منها.</summary>
public sealed record RateFixRequest : RateMismatchFilter
{
    /// <summary>هذه المستندات وحدها.</summary>
    public IReadOnlyList<Guid>? Ids { get; init; }
}

/// <param name="ErrorCode">null إذا صُحّح.</param>
/// <param name="Error">سبب بقائه كما هو، مثل قيد يختل توازنه أو ورقة عليها عمليات.</param>
public sealed record RateFixResult(RatedDocument Kind, Guid Id, int Number, string? ErrorCode, string? Error)
{
    public bool IsFixed => ErrorCode is null;
}
