namespace AlMamoun.Contracts.DTOs.Budgets;

/// <summary>في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
public sealed record BudgetPeriodRequest
{
    public string? Code { get; init; }
    public string? Name { get; init; }
    public string? LatinName { get; init; }
    public string? Notes { get; init; }
    /// <summary>مطلوب في الإضافة.</summary>
    public DateTime? StartDate { get; init; }
    /// <summary>آخر يوم في الفترة. مطلوب في الإضافة.</summary>
    public DateTime? EndDate { get; init; }
    /// <summary>الفترة التي فوقها، مثل السنة فوق الشهر. Guid.Empty يجعلها في أعلى الشجرة.</summary>
    public Guid? ParentId { get; init; }
    public int? Security { get; init; }
}

/// <param name="Level">0 لأعلى القائمة المطلوبة.</param>
/// <param name="DescendantCount">كل ما تحت الفترة بكل المستويات.</param>
public sealed record BudgetPeriodResponse(
    Guid Id, string Code, string Name, string LatinName, DateTime StartDate, DateTime EndDate, Guid ParentId, int Level, int DescendantCount);

public sealed record BudgetPeriodDetails(
    Guid Id, int Number, string Code, string Name, string LatinName, string Notes, DateTime StartDate, DateTime EndDate,
    Guid ParentId, int Security);
