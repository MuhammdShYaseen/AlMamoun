namespace AlMamoun.Contracts.DTOs.Settings;

/// <summary>في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
public sealed record CustomReportRequest
{
    public int? Number { get; init; }
    public int? Type { get; init; }
    public string? Name { get; init; }
    public string? LatinName { get; init; }
    public string? Abbreviation { get; init; }
    public string? LatinAbbreviation { get; init; }
    public string? FileName { get; init; }
    /// <summary>محتوى ملف التصميم. يُحفظ كما هو.</summary>
    public string? Template { get; init; }
    /// <summary>رقم القائمة الرئيسية التي يظهر فيها التقرير.</summary>
    public int? MainMenu { get; init; }
    public int? SubMenu { get; init; }
    public int? MenuGroup { get; init; }
    public string? Notes { get; init; }
    /// <summary>درجة السرية المطلوبة لرؤية التقرير.</summary>
    public int? Security { get; init; }
    public bool? ApplyStyle { get; init; }
}

public sealed record CustomReportResponse(
    Guid Id, int Number, int Type, string Name, string LatinName, string Abbreviation, string LatinAbbreviation, string FileName,
    int MainMenu, int SubMenu, int MenuGroup, string Notes, int Security, bool ApplyStyle);

public sealed record CustomReportDetails(CustomReportResponse Report, string Template);
