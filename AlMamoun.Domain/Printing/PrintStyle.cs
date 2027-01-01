namespace AlMamoun.Domain.Printing;

/// <summary>إعدادات الصفحة لتقرير عند مستخدم: الهوامش والمسافات والطابعة وخطوط الأقسام. المصدر: prcPrintStyles. الجدول: prs000</summary>
public class PrintStyle : AggregateRoot
{
    public string Name { get; private set; } = string.Empty;
    public string LatinName { get; private set; } = string.Empty;
    public Guid UserId { get; private set; }  // UserGuid
    public int LineHeight { get; private set; }  // CYLine
    public int HeaderHeight { get; private set; }  // CYHeader
    public int BodyTop { get; private set; }  // CYStart
    public int BodyBottom { get; private set; }  // CYEnd
    public int FooterHeight { get; private set; }  // CYFooter
    public int BodyHeaderHeight { get; private set; }  // CYBodyHeader
    public int BodyFooterHeight { get; private set; }  // CYBodyFooter
    public int CurrentY { get; private set; }  // CY
    public int IsPrinter { get; private set; }
    public int PageNumber { get; private set; }
    public int StartPage { get; private set; }
    public int EndPage { get; private set; }
    public int BodyFieldCount { get; private set; }  // BodyFldCnt
    public int LineCount { get; private set; }  // LineCnt
    public int LineSpace { get; private set; }
    public int CurrentLine { get; private set; }
    public int Extra { get; private set; }
    public int PageWidth { get; private set; }  // CXPage
    public int PageHeight { get; private set; }  // CYPage
    public decimal LeftMargin { get; private set; }
    public decimal TopMargin { get; private set; }
    public decimal BottomMargin { get; private set; }
    public decimal RightMargin { get; private set; }
    public int VerticalSpacing { get; private set; }  // CYSpacing
    public int HeaderSpacing { get; private set; }  // HdrSpacing
    public int FirstLineWidth { get; private set; }  // WLine1
    public int SecondLineWidth { get; private set; }  // WLine2
    public string PrinterName { get; private set; } = string.Empty;  // DevDeviceName
    public int PrinterFields { get; private set; }  // DevFields
    public int Orientation { get; private set; }  // DevOrientation
    public int PaperSize { get; private set; }  // DevPaperSize
    public int PaperLength { get; private set; }  // DevPaperLength
    public int PaperWidth { get; private set; }  // DevPaperWidth
    public int Scale { get; private set; }  // DevScale
    public int PaperSource { get; private set; }  // DevDefaultSource
    public int PrintQuality { get; private set; }  // DevPrintQuality
    public int ColorMode { get; private set; }  // DevColor
    public int VerticalResolution { get; private set; }  // DevYResolution
    public int TrueTypeOption { get; private set; }  // DevTTOption
    public int Copies { get; private set; }  // DevCopies

    private readonly List<PrintStyleSection> _sections = [];
    public IReadOnlyList<PrintStyleSection> Sections => _sections;

    private PrintStyle() { }

    public PrintStyle(Guid userId, string name)
    {
        UserId = userId;
        Name = NotBlank(name, Name, 250);
    }

    public override string ToString() => Name;

    /// <summary>يعدّل القيم الممررة فقط، ويترك الباقي كما هو.</summary>
    public void Update(
        string? name = null, string? latinName = null, int? lineHeight = null, int? headerHeight = null, int? bodyTop = null,
        int? bodyBottom = null, int? footerHeight = null, int? bodyHeaderHeight = null, int? bodyFooterHeight = null, int? currentY = null,
        int? isPrinter = null, int? pageNumber = null, int? startPage = null, int? endPage = null, int? bodyFieldCount = null,
        int? lineCount = null, int? lineSpace = null, int? currentLine = null, int? extra = null, int? pageWidth = null, int? pageHeight = null,
        decimal? leftMargin = null, decimal? topMargin = null, decimal? bottomMargin = null, decimal? rightMargin = null,
        int? verticalSpacing = null, int? headerSpacing = null, int? firstLineWidth = null, int? secondLineWidth = null, string? printerName = null,
        int? printerFields = null, int? orientation = null, int? paperSize = null, int? paperLength = null, int? paperWidth = null,
        int? scale = null, int? paperSource = null, int? printQuality = null, int? colorMode = null, int? verticalResolution = null,
        int? trueTypeOption = null, int? copies = null)
    {
        Name = NotBlank(name, Name, 250);
        LatinName = Limit(latinName, LatinName, 250);
        LineHeight = lineHeight ?? LineHeight;
        HeaderHeight = headerHeight ?? HeaderHeight;
        BodyTop = bodyTop ?? BodyTop;
        BodyBottom = bodyBottom ?? BodyBottom;
        FooterHeight = footerHeight ?? FooterHeight;
        BodyHeaderHeight = bodyHeaderHeight ?? BodyHeaderHeight;
        BodyFooterHeight = bodyFooterHeight ?? BodyFooterHeight;
        CurrentY = currentY ?? CurrentY;
        IsPrinter = isPrinter ?? IsPrinter;
        PageNumber = pageNumber ?? PageNumber;
        StartPage = startPage ?? StartPage;
        EndPage = endPage ?? EndPage;
        BodyFieldCount = bodyFieldCount ?? BodyFieldCount;
        LineCount = lineCount ?? LineCount;
        LineSpace = lineSpace ?? LineSpace;
        CurrentLine = currentLine ?? CurrentLine;
        Extra = extra ?? Extra;
        PageWidth = pageWidth ?? PageWidth;
        PageHeight = pageHeight ?? PageHeight;
        LeftMargin = leftMargin ?? LeftMargin;
        TopMargin = topMargin ?? TopMargin;
        BottomMargin = bottomMargin ?? BottomMargin;
        RightMargin = rightMargin ?? RightMargin;
        VerticalSpacing = verticalSpacing ?? VerticalSpacing;
        HeaderSpacing = headerSpacing ?? HeaderSpacing;
        FirstLineWidth = firstLineWidth ?? FirstLineWidth;
        SecondLineWidth = secondLineWidth ?? SecondLineWidth;
        PrinterName = Limit(printerName, PrinterName, 250);
        PrinterFields = printerFields ?? PrinterFields;
        Orientation = orientation ?? Orientation;
        PaperSize = paperSize ?? PaperSize;
        PaperLength = paperLength ?? PaperLength;
        PaperWidth = paperWidth ?? PaperWidth;
        Scale = scale ?? Scale;
        PaperSource = paperSource ?? PaperSource;
        PrintQuality = printQuality ?? PrintQuality;
        ColorMode = colorMode ?? ColorMode;
        VerticalResolution = verticalResolution ?? VerticalResolution;
        TrueTypeOption = trueTypeOption ?? TrueTypeOption;
        Copies = copies ?? Copies;
    }

    /// <summary>القائمة الممررة تحل محل السابقة كلها.</summary>
    public void SetSections(IReadOnlyList<PrintStyleSection> sections)
    {
        _sections.Clear();
        foreach (var item in sections)
            item.AttachTo(Id);
        _sections.AddRange(sections);
    }
}
