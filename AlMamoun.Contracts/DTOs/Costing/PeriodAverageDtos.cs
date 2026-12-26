namespace AlMamoun.Contracts.DTOs.Costing;

public sealed record PeriodAverageRequest
{
    /// <summary>أول يوم في أول فترة. كل فترة شهر.</summary>
    public required DateTime From { get; init; }
    /// <summary>أي يوم في آخر فترة.</summary>
    public required DateTime To { get; init; }
    public Guid? MaterialId { get; init; }
    public Guid? GroupId { get; init; }
    public Guid? ConditionId { get; init; }
    /// <summary>في شهر بداية المدة: تبقى أسعار المواد التي لا كمية لها كما هي، مثل الأسعار المدخلة يدوياً.</summary>
    public bool KeepEmptyInFirstPeriod { get; init; }
}

public sealed record PeriodAveragePrice(DateTime Start, DateTime End, decimal Price);

public sealed record PeriodAverageRow(
    Guid MaterialId, string Code, string Name, string Unit, decimal Quantity, IReadOnlyList<PeriodAveragePrice> Prices);
