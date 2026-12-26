namespace AlMamoun.Contracts.DTOs.Settings;

/// <summary>في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
public sealed record ReportLayoutRequest
{
    /// <summary>رقم التقرير. مطلوب عند الإضافة، ولا يتغير بعدها.</summary>
    public int? ReportId { get; init; }
    public string? Name { get; init; }
    public string? LatinName { get; init; }
    /// <summary>الشكل كما تكتبه الشاشة: الأعمدة وترتيبها وعرضها.</summary>
    public string? Content { get; init; }
    public int? Index { get; init; }
    /// <summary>يراه كل المستخدمين.</summary>
    public bool? IsShared { get; init; }
    /// <summary>يُفتح به التقرير. يلغي الافتراضي السابق للتقرير نفسه.</summary>
    public bool? IsDefault { get; init; }
}

/// <param name="IsMine">هل هو للمستخدم الحالي؟ لا يعدّله إلا صاحبه.</param>
public sealed record ReportLayoutResponse(
    Guid Id, int ReportId, string Name, string LatinName, int Index, DateTime CreatedAt, bool IsShared, bool IsDefault, bool IsDeletable, bool IsMine);

public sealed record ReportLayoutDetails(ReportLayoutResponse Layout, string Content);

public sealed record ReportStateRequest
{
    /// <summary>حتى 1000 حرف.</summary>
    public required string State { get; init; }
}

/// <param name="State">null إذا لم تُحفظ حالة.</param>
public sealed record ReportStateResponse(string? State);

public sealed record BillTypeOrderResponse(Guid BillTypeId, string Name, int Position);
