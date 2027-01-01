namespace AlMamoun.Contracts.DTOs.Reports;

/// <summary>البطاقات برمزها أو اسمها. كل دالة تأخذ حقولها وحدها.</summary>
public sealed record DataValueRequest
{
    public string? Account { get; init; }
    public string? ContraAccount { get; init; }
    public string? CostCenter { get; init; }
    public string? Currency { get; init; }
    public DateTime? From { get; init; }
    public DateTime? To { get; init; }
    public string? Customer { get; init; }
    public string? Material { get; init; }
    public string? Store { get; init; }
    public string? Group { get; init; }
    /// <summary>أنماط الفواتير باختصاراتها أو أسمائها.</summary>
    public IReadOnlyList<string>? BillTypes { get; init; }
    public ReportUnit Unit { get; init; } = ReportUnit.Default;
    /// <summary>فواتير زبائن هذا الحساب وحدها.</summary>
    public string? CustomerAccount { get; init; }
    public bool ShowUnposted { get; init; }
}

/// <summary>رقم أو نص حسب الدالة.</summary>
public sealed record DataValue(decimal? Number, string? Text);

public sealed record DataFunctionInfo(DataFunction Function, string Name, DataCategory Category, IReadOnlyList<DataFunctionField> Fields);

public sealed record DataFunctionField(DataField Field, bool IsRequired);
