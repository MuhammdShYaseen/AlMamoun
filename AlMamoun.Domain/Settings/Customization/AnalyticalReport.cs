namespace AlMamoun.Domain.Settings.Customization;

/// <summary>تقرير تحليلي يصممه المستخدم من بنود. الجدول: re000. المصدر: repGetAnlyseRep.</summary>
public class AnalyticalReport : AggregateRoot
{
    public Guid GroupId { get; private set; }  // ParentGUID
    public string Name { get; private set; } = string.Empty;
    public string LatinName { get; private set; } = string.Empty;
    public string Notes { get; private set; } = string.Empty;
    public string LatinNotes { get; private set; } = string.Empty;
    public int Number { get; private set; }

    private readonly List<AnalyticalReportItem> _items = [];

    public IReadOnlyList<AnalyticalReportItem> Items => _items;

    private AnalyticalReport() { }

    public AnalyticalReport(Guid groupId, string name, int number)
    {
        GroupId = NotEmpty(groupId);
        Name = NotBlank(name, Name, 250);
        Number = number;
    }

    public override string ToString() => Name;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? name = null, string? latinName = null, string? notes = null, string? latinNotes = null, int? number = null)
    {
        Name = NotBlank(name, Name, 250);
        LatinName = Limit(latinName, LatinName, 250);
        Notes = Limit(notes, Notes, 250);
        LatinNotes = Limit(latinNotes, LatinNotes, 250);
        Number = number ?? Number;
    }

    /// <summary>ينقل التقرير إلى مجموعة أخرى.</summary>
    public void MoveTo(Guid groupId) => GroupId = NotEmpty(groupId);

    /// <summary>يستبدل البنود كلها بترتيبها الممرَّر.</summary>
    public void SetItems(IReadOnlyList<AnalyticalReportItem> items)
    {
        _items.Clear();
        for (var i = 0; i < items.Count; i++)
            items[i].AttachTo(Id, i + 1);
        _items.AddRange(items);
    }
}
