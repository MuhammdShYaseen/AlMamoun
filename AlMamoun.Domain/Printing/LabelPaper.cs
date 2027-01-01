namespace AlMamoun.Domain.Printing;

/// <summary>ورق لصاقات: قياس الورقة وهوامشها وتوزيع اللصاقات عليها. القياسات بعُشر الميليمتر. الجدول: pp000</summary>
public class LabelPaper : AggregateRoot
{
    public string Name { get; private set; } = string.Empty;
    public string LatinName { get; private set; } = string.Empty;
    public int Size { get; private set; }
    public int PaperWidth { get; private set; }
    public int PaperHeight { get; private set; }
    public int TopMargin { get; private set; }
    public int SideMargin { get; private set; }
    public int VerticalStep { get; private set; }  // VertStep
    public int HorizontalStep { get; private set; }  // HorzStep
    public int LabelWidth { get; private set; }
    public int LabelHeight { get; private set; }
    public int Columns { get; private set; }  // XLabelCnt
    public int Rows { get; private set; }  // YLabelCnt

    private LabelPaper() { }

    public LabelPaper(string name) => Name = NotBlank(name, Name, 250);

    public override string ToString() => Name;

    public int LabelsPerSheet => Columns * Rows;

    /// <summary>أكبر عدد أعمدة يتسع له عرض الورقة.</summary>
    public int MaxColumns => HorizontalStep <= 0 ? 0 : Math.Max(0, (PaperWidth - SideMargin) / HorizontalStep);

    /// <summary>أكبر عدد أسطر يتسع له طول الورقة.</summary>
    public int MaxRows => VerticalStep <= 0 ? 0 : Math.Max(0, (PaperHeight - TopMargin) / VerticalStep);

    public void EnsureValid() => Ensure(Columns > 0 && Rows > 0 && PaperWidth > 0 && PaperHeight > 0 && LabelWidth > 0 && LabelHeight > 0
        && VerticalStep >= 0 && HorizontalStep >= 0 && TopMargin >= 0 && SideMargin >= 0, "LabelPaper", Messages.LabelPaperInvalid, Name);

    /// <summary>نموذج A4 بثلاثة أعمدة و11 سطراً، وهو ما يفتح به الأصل ورقة جديدة.</summary>
    public void UseStandardSheet() => Update(paperWidth: 2100, paperHeight: 2970, topMargin: 70, sideMargin: 50, verticalStep: 254, horizontalStep: 667,
        labelWidth: 667, labelHeight: 254, columns: 3, rows: 11);

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? name = null, string? latinName = null, int? size = null, int? paperWidth = null, int? paperHeight = null, int? topMargin = null,
        int? sideMargin = null, int? verticalStep = null, int? horizontalStep = null, int? labelWidth = null, int? labelHeight = null,
        int? columns = null, int? rows = null)
    {
        Name = NotBlank(name, Name, 250);
        LatinName = Limit(latinName, LatinName, 250);
        Size = size ?? Size;
        PaperWidth = paperWidth ?? PaperWidth;
        PaperHeight = paperHeight ?? PaperHeight;
        TopMargin = topMargin ?? TopMargin;
        SideMargin = sideMargin ?? SideMargin;
        VerticalStep = verticalStep ?? VerticalStep;
        HorizontalStep = horizontalStep ?? HorizontalStep;
        LabelWidth = labelWidth ?? LabelWidth;
        LabelHeight = labelHeight ?? LabelHeight;
        Columns = columns ?? Columns;
        Rows = rows ?? Rows;
    }
}
