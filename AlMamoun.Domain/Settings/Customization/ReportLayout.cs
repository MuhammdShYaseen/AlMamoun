namespace AlMamoun.Domain.Settings.Customization;

/// <summary>شكل محفوظ لعرض تقرير: أعمدته وترتيبها وعرضها. الجدول: ReportLayout000</summary>
public class ReportLayout : AggregateRoot
{
    public string Name { get; private set; } = string.Empty;
    public string Content { get; private set; } = string.Empty;  // Value
    public int ReportId { get; private set; }  // ReportID
    public Guid UserId { get; private set; }  // UserGuid
    public int Index { get; private set; }
    public string LatinName { get; private set; } = string.Empty;
    public DateTime CreatedAt { get; private set; } = NoDate;  // CreateDate

    /// <summary>يراه كل المستخدمين، ولا يعدّله إلا صاحبه.</summary>
    public bool IsShared { get; private set; }

    /// <summary>يُفتح به التقرير عند صاحبه.</summary>
    public bool IsDefault { get; private set; }

    public bool IsDeletable { get; private set; }

    private ReportLayout() { }

    public ReportLayout(int reportId, Guid userId, string name, DateTime createdAt)
    {
        Ensure(reportId != 0, "Required", Messages.ValueRequired, nameof(reportId));
        ReportId = reportId;
        UserId = userId;
        Name = NotBlank(name, Name, 250);
        CreatedAt = createdAt;
        IsDeletable = true;
    }

    public override string ToString() => Name;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? name = null, string? latinName = null, string? content = null, int? index = null, bool? isShared = null, bool? isDefault = null)
    {
        Name = NotBlank(name, Name, 250);
        LatinName = Limit(latinName, LatinName, 250);
        Content = content ?? Content;
        Index = index ?? Index;
        IsShared = isShared ?? IsShared;
        IsDefault = isDefault ?? IsDefault;
    }

    public void EnsureOwnedBy(Guid userId) =>
        Ensure(UserId == userId, "LayoutOwner", Messages.LayoutNotOwned, this);

    public void EnsureCanDelete(Guid userId)
    {
        EnsureOwnedBy(userId);
        Ensure(IsDeletable, "LayoutFixed", Messages.LayoutNotDeletable, this);
    }
}
