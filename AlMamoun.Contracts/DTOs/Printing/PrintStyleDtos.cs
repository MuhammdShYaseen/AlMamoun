namespace AlMamoun.Contracts.DTOs.Printing;

/// <summary>قسم من الصفحة. المحتوى نص RTF: رأس الصفحة في القسم 8 وذيلها في القسم 9.</summary>
public sealed record PrintStyleSectionDto
{
    public int Section { get; init; }
    public int Color { get; init; }
    public int Alignment { get; init; }
    public int Pattern { get; init; }
    public int LeftBorder { get; init; }
    public int TopBorder { get; init; }
    public int RightBorder { get; init; }
    public int BottomBorder { get; init; }
    public int Flags { get; init; }
    public int ExtendedFlags { get; init; }
    public int BackColor { get; init; }
    public int ForeColor { get; init; }
    public int ContentType { get; init; }
    public int Height { get; init; }
    public string Contents { get; init; } = "";
    public PrintFont Font { get; init; } = new();
}

/// <summary>إعدادات الصفحة. الهوامش بالسنتيمتر. في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
public sealed record PrintStyleRequest
{
    public string? Name { get; init; }
    public string? LatinName { get; init; }
    public int? StartPage { get; init; }
    public int? EndPage { get; init; }
    public int? LineCount { get; init; }
    public int? LineSpace { get; init; }
    public int? PageWidth { get; init; }
    public int? PageHeight { get; init; }
    public decimal? LeftMargin { get; init; }
    public decimal? TopMargin { get; init; }
    public decimal? BottomMargin { get; init; }
    public decimal? RightMargin { get; init; }
    public int? VerticalSpacing { get; init; }
    public int? HeaderSpacing { get; init; }
    public int? FirstLineWidth { get; init; }
    public int? SecondLineWidth { get; init; }
    public string? PrinterName { get; init; }
    public int? PrinterFields { get; init; }
    public int? Orientation { get; init; }
    public int? PaperSize { get; init; }
    public int? PaperLength { get; init; }
    public int? PaperWidth { get; init; }
    public int? Scale { get; init; }
    public int? PaperSource { get; init; }
    public int? PrintQuality { get; init; }
    public int? ColorMode { get; init; }
    public int? VerticalResolution { get; init; }
    public int? TrueTypeOption { get; init; }
    public int? Copies { get; init; }
    /// <summary>القائمة المرسلة تحل محل الأقسام كلها. إذا لم تُرسل عند الإضافة تؤخذ أقسام CopyFromId، وإلا فأقسام بخط واحد.</summary>
    public IReadOnlyList<PrintStyleSectionDto>? Sections { get; init; }
    /// <summary>عند الإضافة: الإعدادات التي يبدأ منها.</summary>
    public Guid? CopyFromId { get; init; }
}

/// <param name="UserId">صاحبها، أو Guid.Empty للمشتركة.</param>
public sealed record PrintStyleSummary(Guid Id, string Name, string LatinName, Guid UserId);

/// <summary>إعدادات الصفحة مع أقسامها.</summary>
public sealed record PrintStyleDetails
{
    public required Guid Id { get; init; }
    public required string Name { get; init; }
    public required string LatinName { get; init; }
    public required Guid UserId { get; init; }
    public required int StartPage { get; init; }
    public required int EndPage { get; init; }
    public required int LineCount { get; init; }
    public required int LineSpace { get; init; }
    public required int PageWidth { get; init; }
    public required int PageHeight { get; init; }
    public required decimal LeftMargin { get; init; }
    public required decimal TopMargin { get; init; }
    public required decimal BottomMargin { get; init; }
    public required decimal RightMargin { get; init; }
    public required int VerticalSpacing { get; init; }
    public required int HeaderSpacing { get; init; }
    public required int FirstLineWidth { get; init; }
    public required int SecondLineWidth { get; init; }
    public required string PrinterName { get; init; }
    public required int PrinterFields { get; init; }
    public required int Orientation { get; init; }
    public required int PaperSize { get; init; }
    public required int PaperLength { get; init; }
    public required int PaperWidth { get; init; }
    public required int Scale { get; init; }
    public required int PaperSource { get; init; }
    public required int PrintQuality { get; init; }
    public required int ColorMode { get; init; }
    public required int VerticalResolution { get; init; }
    public required int TrueTypeOption { get; init; }
    public required int Copies { get; init; }
    public required IReadOnlyList<PrintStyleSectionDto> Sections { get; init; }
}

/// <summary>إلى من تُنسخ الإعدادات. إعدادات بالاسم نفسه عنده تُستبدل.</summary>
public sealed record PrintStyleCopyRequest
{
    /// <summary>مستخدم واحد. إذا لم يُرسل ولم تُطلب نسخة للجميع، تُنسخ إلى الإعدادات المشتركة.</summary>
    public Guid? UserId { get; init; }
    public bool AllUsers { get; init; }
}

public sealed record PrintStyleOwner(Guid UserId, string LoginName, Guid StyleId);
