namespace AlMamoun.Domain.Printing;

/// <summary>قسم في إعدادات الصفحة: خطه ولونه وحدوده ومحتواه. المصدر: prcGetPrintStyleSections. الجدول: prh000</summary>
public class PrintStyleSection : Entity
{
    public Guid StyleId { get; private set; }  // ParentGUID
    public int Section { get; private set; }  // SectionID
    public Guid FontId { get; private set; }  // FontGUID
    public int Color { get; private set; }
    public int Alignment { get; private set; }  // Just
    public int Pattern { get; private set; }  // Pat
    public int LeftBorder { get; private set; }
    public int TopBorder { get; private set; }
    public int RightBorder { get; private set; }
    public int BottomBorder { get; private set; }
    public int Flags { get; private set; }
    public int ExtendedFlags { get; private set; }  // ExtFlags
    public int BackColor { get; private set; }
    public int ForeColor { get; private set; }  // FrontColor
    public int ContentType { get; private set; }
    public int Height { get; private set; }
    public string Contents { get; private set; } = string.Empty;  // HdrContents

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        int? section = null, Guid? fontId = null, int? color = null, int? alignment = null, int? pattern = null, int? leftBorder = null,
        int? topBorder = null, int? rightBorder = null, int? bottomBorder = null, int? flags = null, int? extendedFlags = null,
        int? backColor = null, int? foreColor = null, int? contentType = null, int? height = null, string? contents = null)
    {
        Section = section ?? Section;
        FontId = fontId ?? FontId;
        Color = color ?? Color;
        Alignment = alignment ?? Alignment;
        Pattern = pattern ?? Pattern;
        LeftBorder = leftBorder ?? LeftBorder;
        TopBorder = topBorder ?? TopBorder;
        RightBorder = rightBorder ?? RightBorder;
        BottomBorder = bottomBorder ?? BottomBorder;
        Flags = flags ?? Flags;
        ExtendedFlags = extendedFlags ?? ExtendedFlags;
        BackColor = backColor ?? BackColor;
        ForeColor = foreColor ?? ForeColor;
        ContentType = contentType ?? ContentType;
        Height = height ?? Height;
        Contents = Limit(contents, Contents);
    }

    internal void AttachTo(Guid parentId) => StyleId = parentId;
}
