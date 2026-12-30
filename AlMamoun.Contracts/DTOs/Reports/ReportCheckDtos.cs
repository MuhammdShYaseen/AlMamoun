namespace AlMamoun.Contracts.DTOs.Reports;

/// <summary>من راجع السطر ومتى. الأحدث إذا راجعه أكثر من مستخدم.</summary>
public sealed record CheckMark(Guid UserId, string UserName, DateTime Date);

/// <summary>وضع علامة المراجعة على أسطر تقرير، أو إزالتها.</summary>
public sealed record ReportCheckRequest
{
    public required CheckedReport Report { get; init; }
    /// <summary>معرّف سطر القيد في دفتر الأستاذ، والقيد في اليومية، والقلم في حركة المواد، والفاتورة أو الطلبية في تقريريهما.</summary>
    public required IReadOnlyList<Guid> Ids { get; init; }
    /// <summary>false تزيل علامة المستخدم الحالي وحده.</summary>
    public bool IsChecked { get; init; } = true;
    /// <summary>علامة واحدة لكل المستخدمين: تحل محل علامات غيره.</summary>
    public bool ReplacesOthers { get; init; }
}

public sealed record ReportCheckFilter
{
    public CheckedReport? Report { get; init; }
    public Guid? UserId { get; init; }
    /// <summary>تاريخ المراجعة.</summary>
    public DateTime? From { get; init; }
    public DateTime? To { get; init; }
}

public sealed record ReportCheckResponse(CheckedReport Report, Guid ObjectId, Guid UserId, string UserName, DateTime Date);
