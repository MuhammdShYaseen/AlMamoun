namespace AlMamoun.Contracts.DTOs.Printing;

/// <summary>خط نص في التصميم. الارتفاع السالب بالنقاط، كما يكتبه ويندوز.</summary>
public sealed record PrintFont
{
    public string Name { get; init; } = "Tahoma";
    public int Height { get; init; } = -9;
    public int Width { get; init; }
    /// <summary>400 عادي و700 عريض.</summary>
    public int Weight { get; init; } = 400;
    public int Italic { get; init; }
    public int Underline { get; init; }
    public int StrikeOut { get; init; }
    public int CharSet { get; init; } = 1;
    public int Color { get; init; }
    public int Escapement { get; init; }
    public int Orientation { get; init; }
    public int OutPrecision { get; init; }
    public int ClipPrecision { get; init; }
    public int Quality { get; init; }
    public int PitchAndFamily { get; init; }
}

/// <summary>ورق لصاقات. القياسات بعُشر الميليمتر. ما لا يُرسل عند الإضافة يؤخذ من ورقة A4 بثلاثة أعمدة و11 سطراً. في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
public sealed record LabelPaperRequest
{
    public string? Name { get; init; }
    public string? LatinName { get; init; }
    public int? Size { get; init; }
    public int? PaperWidth { get; init; }
    public int? PaperHeight { get; init; }
    public int? TopMargin { get; init; }
    public int? SideMargin { get; init; }
    public int? VerticalStep { get; init; }
    public int? HorizontalStep { get; init; }
    public int? LabelWidth { get; init; }
    public int? LabelHeight { get; init; }
    public int? Columns { get; init; }
    public int? Rows { get; init; }
}

/// <summary>ورق لصاقات.</summary>
public sealed record LabelPaperResponse
{
    public required Guid Id { get; init; }
    public required string Name { get; init; }
    public required string LatinName { get; init; }
    public required int Size { get; init; }
    public required int PaperWidth { get; init; }
    public required int PaperHeight { get; init; }
    public required int TopMargin { get; init; }
    public required int SideMargin { get; init; }
    public required int VerticalStep { get; init; }
    public required int HorizontalStep { get; init; }
    public required int LabelWidth { get; init; }
    public required int LabelHeight { get; init; }
    public required int Columns { get; init; }
    public required int Rows { get; init; }
    public required int LabelsPerSheet { get; init; }
    /// <summary>أكبر عدد يتسع له عرض الورقة.</summary>
    public required int MaxColumns { get; init; }
    /// <summary>أكبر عدد يتسع له طولها.</summary>
    public required int MaxRows { get; init; }
    /// <summary>هل تقع كل اللصاقات داخل الورقة؟</summary>
    public required bool Fits { get; init; }
}

/// <summary>خاصية إضافية لحقل.</summary>
public sealed record LabelFieldAttributeDto
{
    public int Type { get; init; }
    public decimal Value { get; init; }
    public string Text { get; init; } = "";
}

/// <summary>حقل في التصميم. ترتيبه في القائمة هو رقمه.</summary>
public sealed record LabelFieldDto
{
    public int Type { get; init; }
    public int X { get; init; }
    public int Y { get; init; }
    public int Width { get; init; }
    public int Height { get; init; }
    public string Text { get; init; } = "";
    public int Select { get; init; }
    public int FontColor { get; init; }
    public int Alignment { get; init; }
    public int Direction { get; init; }
    public int RightToLeft { get; init; }
    public int WrapText { get; init; }
    public int BackColor { get; init; }
    public int BorderColor { get; init; }
    public int LeftBorder { get; init; }
    public int RightBorder { get; init; }
    public int TopBorder { get; init; }
    public int BottomBorder { get; init; }
    public int AsBarcode { get; init; }
    public PrintFont Font { get; init; } = new();
    public IReadOnlyList<LabelFieldAttributeDto> Attributes { get; init; } = [];
}

/// <summary>تصميم لصاقة. النوع لا يتغير بعد الإضافة. في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
public sealed record LabelDesignRequest
{
    public int? Type { get; init; }
    public string? Name { get; init; }
    public string? LatinName { get; init; }
    public int? Width { get; init; }
    public int? Height { get; init; }
    /// <summary>القائمة المرسلة تحل محل الحقول كلها.</summary>
    public IReadOnlyList<LabelFieldDto>? Fields { get; init; }
}

public sealed record LabelDesignSummary(Guid Id, int Number, int Type, string Name, string LatinName, int Width, int Height);

public sealed record LabelDesignDetails(LabelDesignSummary Design, IReadOnlyList<LabelFieldDto> Fields);
