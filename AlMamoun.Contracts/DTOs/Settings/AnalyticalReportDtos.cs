namespace AlMamoun.Contracts.DTOs.Settings;

/// <summary>في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
public sealed record AnalyticalReportGroupRequest
{
    public string? Name { get; init; }
    public string? LatinName { get; init; }
    public int? Number { get; init; }
}

public sealed record AnalyticalReportGroupResponse(
    Guid Id, int Number, string Name, string LatinName, IReadOnlyList<AnalyticalReportResponse> Reports);

public sealed record AnalyticalReportResponse(Guid Id, int Number, string Name, string LatinName, string Notes, string LatinNotes);

/// <summary>في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
public sealed record AnalyticalReportRequest
{
    /// <summary>مطلوبة عند الإضافة. إرسالها في التعديل ينقل التقرير.</summary>
    public Guid? GroupId { get; init; }
    public string? Name { get; init; }
    public string? LatinName { get; init; }
    public string? Notes { get; init; }
    public string? LatinNotes { get; init; }
    public int? Number { get; init; }
    /// <summary>البنود بترتيبها. القائمة المرسلة تحل محل القائمة السابقة كلها.</summary>
    public IReadOnlyList<AnalyticalReportLine>? Items { get; init; }
}

public sealed record AnalyticalReportDetails
{
    public required Guid Id { get; init; }
    public required Guid GroupId { get; init; }
    public required int Number { get; init; }
    public required string Name { get; init; }
    public required string LatinName { get; init; }
    public required string Notes { get; init; }
    public required string LatinNotes { get; init; }
    public required IReadOnlyList<AnalyticalReportLine> Items { get; init; }
}

public sealed record AnalyticalReportLine
{
    public required string Name { get; init; }
    public string LatinName { get; init; } = "";
    /// <summary>نوع البند كما يرقّمه البرنامج الأصلي.</summary>
    public int Type { get; init; }
    public int SubType { get; init; }
    /// <summary>البطاقة التي تؤخذ منها القيمة، حسب نوع البند.</summary>
    public Guid ObjectId { get; init; }
    public Guid StoreId { get; init; }
    public Guid CostCenterId { get; init; }
    public decimal ConstantValue { get; init; }
    /// <summary>الأنماط التي تؤخذ منها حركات البند.</summary>
    public IReadOnlyList<Guid> SourceIds { get; init; } = [];
}
