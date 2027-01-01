namespace AlMamoun.Domain.Printing;

/// <summary>حقل من رأس الفاتورة أو ذيلها في التنسيق. الجدول: BLHeader000</summary>
public class BillLayoutField : Entity
{
    public int FieldId { get; private set; }  // Id
    public int Type { get; private set; }
    public int Kind { get; private set; }
    public string Caption { get; private set; } = string.Empty;
    public Guid LayoutId { get; private set; }  // ParentGUID
    public int Line { get; private set; }  // LineNumber
    public int Column { get; private set; }  // ColumnNumber
    public int Width { get; private set; }
    public int Alignment { get; private set; }  // AlignmentMode
    public bool ShowInPrinter { get; private set; }  // bShowInPrinter
    public bool ShowInScreen { get; private set; }  // bShowInScreen

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? fieldId = null, int? type = null, int? kind = null, string? caption = null, int? line = null, int? column = null, int? width = null,
        int? alignment = null, bool? showInPrinter = null, bool? showInScreen = null)
    {
        FieldId = fieldId ?? FieldId;
        Type = type ?? Type;
        Kind = kind ?? Kind;
        Caption = Limit(caption, Caption, 250);
        Line = line ?? Line;
        Column = column ?? Column;
        Width = width ?? Width;
        Alignment = alignment ?? Alignment;
        ShowInPrinter = showInPrinter ?? ShowInPrinter;
        ShowInScreen = showInScreen ?? ShowInScreen;
    }

    internal void AttachTo(Guid parentId) => LayoutId = parentId;
}
