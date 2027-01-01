namespace AlMamoun.Domain.Printing;

/// <summary>عمود في جدول الأقلام. الجدول: BLItemsHeader000</summary>
public class BillLayoutColumn : Entity
{
    public string Caption { get; private set; } = string.Empty;
    public int Position { get; private set; }  // X
    public Guid LayoutId { get; private set; }  // ParentGUID
    public int Width { get; private set; }

    private readonly List<BillLayoutColumnField> _fields = [];
    public IReadOnlyList<BillLayoutColumnField> Fields => _fields;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? caption = null, int? position = null, int? width = null)
    {
        Caption = Limit(caption, Caption, 250);
        Position = position ?? Position;
        Width = width ?? Width;
    }

    internal void AttachTo(Guid parentId) => LayoutId = parentId;

    /// <summary>القائمة الممررة تحل محل السابقة كلها.</summary>
    public void SetFields(IReadOnlyList<BillLayoutColumnField> fields)
    {
        _fields.Clear();
        foreach (var item in fields)
            item.AttachTo(Id);
        _fields.AddRange(fields);
    }
}
