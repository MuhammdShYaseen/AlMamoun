namespace AlMamoun.Contracts.DTOs.Printing;

/// <summary>حقل من رأس الفاتورة أو ذيلها.</summary>
public sealed record BillLayoutFieldDto
{
    public int FieldId { get; init; }
    public int Type { get; init; }
    public int Kind { get; init; }
    public string Caption { get; init; } = "";
    public int Line { get; init; }
    public int Column { get; init; }
    public int Width { get; init; }
    public int Alignment { get; init; }
    public bool ShowInPrinter { get; init; }
    public bool ShowInScreen { get; init; }
}

/// <param name="Line">موضع القيمة داخل العمود من الأعلى.</param>
public sealed record BillLayoutColumnFieldDto(int Field, int Line);

/// <summary>عمود في جدول الأقلام.</summary>
public sealed record BillLayoutColumnDto
{
    public string Caption { get; init; } = "";
    public int Position { get; init; }
    public int Width { get; init; }
    public IReadOnlyList<BillLayoutColumnFieldDto> Fields { get; init; } = [];
}

/// <summary>تنسيق طباعة الفاتورة. في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
public sealed record BillLayoutRequest
{
    public string? Name { get; init; }
    public string? LatinName { get; init; }
    public int? HorizontalLine { get; init; }
    public int? VerticalLine { get; init; }
    public int? EndBillDistance { get; init; }
    public int? PricePrecision { get; init; }
    public bool? ShowGridLines { get; init; }
    public bool? DataOnly { get; init; }
    public bool? HideStockMaterials { get; init; }
    public bool? HideServices { get; init; }
    public bool? ExcludeStockFromTotal { get; init; }
    public bool? ExcludeServicesFromTotal { get; init; }
    public bool? HideStockPrices { get; init; }
    public bool? HideServicePrices { get; init; }
    public bool? DiscardTopMarginAfterFirstPage { get; init; }
    public bool? GroupItems { get; init; }
    public int? GroupField { get; init; }
    public int? QuantityPrecision { get; init; }
    public bool? ShowDebtAgesForCreditBills { get; init; }
    public int? SortBy { get; init; }
    public bool? ShowPosPaymentDetails { get; init; }
    public bool? DetailItemsByStore { get; init; }
    /// <summary>القائمة المرسلة تحل محل السابقة كلها.</summary>
    public IReadOnlyList<BillLayoutFieldDto>? Fields { get; init; }
    public IReadOnlyList<BillLayoutColumnDto>? Columns { get; init; }
}

public sealed record BillLayoutSummary(Guid Id, int Number, string Name, string LatinName, Guid UserId);

/// <summary>التنسيق كاملاً.</summary>
public sealed record BillLayoutDetails
{
    public required Guid Id { get; init; }
    public required int Number { get; init; }
    public required string Name { get; init; }
    public required string LatinName { get; init; }
    public required Guid UserId { get; init; }
    public required int HorizontalLine { get; init; }
    public required int VerticalLine { get; init; }
    public required int EndBillDistance { get; init; }
    public required int PricePrecision { get; init; }
    public required bool ShowGridLines { get; init; }
    public required bool DataOnly { get; init; }
    public required bool HideStockMaterials { get; init; }
    public required bool HideServices { get; init; }
    public required bool ExcludeStockFromTotal { get; init; }
    public required bool ExcludeServicesFromTotal { get; init; }
    public required bool HideStockPrices { get; init; }
    public required bool HideServicePrices { get; init; }
    public required bool DiscardTopMarginAfterFirstPage { get; init; }
    public required bool GroupItems { get; init; }
    public required int GroupField { get; init; }
    public required int QuantityPrecision { get; init; }
    public required bool ShowDebtAgesForCreditBills { get; init; }
    public required int SortBy { get; init; }
    public required bool ShowPosPaymentDetails { get; init; }
    public required bool DetailItemsByStore { get; init; }
    public required IReadOnlyList<BillLayoutFieldDto> Fields { get; init; }
    public required IReadOnlyList<BillLayoutColumnDto> Columns { get; init; }
}

public sealed record BillPrintOptionRequest
{
    public required Guid LayoutId { get; init; }
    /// <summary>تنسيقات تُطبع مع الرئيسي، نسخة لكل منها.</summary>
    public IReadOnlyList<Guid> CopyLayoutIds { get; init; } = [];
}

/// <param name="LayoutId">null إذا لم يُحدد تنسيق لهذا النمط.</param>
public sealed record BillPrintOptionResponse(Guid? LayoutId, IReadOnlyList<Guid> CopyLayoutIds);
