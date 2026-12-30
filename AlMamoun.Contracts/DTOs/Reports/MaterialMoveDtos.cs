namespace AlMamoun.Contracts.DTOs.Reports;

/// <summary>قلم فاتورة في تقارير المواد. الكميات والأسعار بوحدة التقرير، والمبالغ بعملته.</summary>
public sealed record MaterialMoveRow
{
    /// <summary>null إذا لم يُراجَع.</summary>
    public CheckMark? Check { get; init; }
    public required Guid BillId { get; init; }
    public required Guid ItemId { get; init; }
    public required int BillNumber { get; init; }
    public required Guid BillTypeId { get; init; }
    public required string BillTypeName { get; init; }
    public required BillKind Kind { get; init; }
    public required DateTime Date { get; init; }
    public required bool IsPosted { get; init; }
    public required bool IsInput { get; init; }
    public required Guid MaterialId { get; init; }
    public required string Code { get; init; }
    public required string Name { get; init; }
    public required string Unit { get; init; }
    public required decimal Quantity { get; init; }
    public required decimal Bonus { get; init; }
    public required decimal Quantity2 { get; init; }
    public required decimal Quantity3 { get; init; }
    public required decimal Price { get; init; }
    /// <summary>قبل الحسم والإضافة.</summary>
    public required decimal Value { get; init; }
    /// <summary>حسم القلم وحصته من حسم الفاتورة.</summary>
    public required decimal Discount { get; init; }
    public required decimal Extra { get; init; }
    public required decimal Vat { get; init; }
    public required decimal Profits { get; init; }
    public required Guid StoreId { get; init; }
    public required string StoreName { get; init; }
    public required Guid CostCenterId { get; init; }
    public required string CostCenterName { get; init; }
    public required Guid BranchId { get; init; }
    public required string BranchName { get; init; }
    public required Guid CustomerId { get; init; }
    public required string CustomerName { get; init; }
    public required PaymentMethod PaymentMethod { get; init; }
    public required long SalesmanNumber { get; init; }
    public required long VendorNumber { get; init; }
    public required string Class { get; init; }
    public DateTime? ExpireDate { get; init; }
    public DateTime? ProductionDate { get; init; }
    public required decimal Length { get; init; }
    public required decimal Width { get; init; }
    public required decimal Height { get; init; }
    public required decimal Count { get; init; }
    public required string BillNotes { get; init; }
    public required string Notes { get; init; }
    /// <summary>الكمية بعد هذا القلم، في حركة مادة واحدة.</summary>
    public decimal? Balance { get; init; }
    /// <summary>السعر الذي قورن به سعر القلم، إذا طُلبت مقارنة.</summary>
    public decimal? ComparedPrice { get; init; }
}

/// <param name="OpeningQuantity">الكمية قبل المدة ضمن الشروط نفسها.</param>
/// <param name="OpeningPrice">السعر الوسطي في آخر يوم قبل المدة.</param>
/// <param name="ClosingPrice">السعر الوسطي في آخر المدة.</param>
public sealed record MaterialLedger(
    Guid MaterialId, string Code, string Name, string Unit, decimal OpeningQuantity, decimal OpeningPrice, IReadOnlyList<MaterialMoveRow> Rows,
    decimal Quantity, decimal ClosingPrice);

/// <summary>أقلام الفواتير، ويمكن أن يبقى منها ما بيع أو اشتُري بسعر أقل أو أكثر من سعر معيّن.</summary>
public sealed record MaterialMovesFilter : StockReportFilter
{
    /// <summary>true للأسطر التي عليها علامة مراجعة، و false للتي ليست عليها.</summary>
    public bool? IsChecked { get; init; }
    /// <summary>علامات كل المستخدمين، لا علامات المستخدم الحالي وحده.</summary>
    public bool AllUsersChecks { get; init; }
    /// <summary>إذا لم يُرسل فلا مقارنة.</summary>
    public PriceReference? CompareWith { get; init; }
    public PriceComparison Comparison { get; init; }
    /// <summary>مع MaterialPrice.</summary>
    public InventoryPriceMethod Method { get; init; }
    /// <summary>مع Value، بوحدة التقرير وعملته.</summary>
    public decimal Price { get; init; }
    /// <summary>يُقارن السعر بعد الحسم والإضافة.</summary>
    public bool UseNetPrice { get; init; }
}

/// <param name="Price">سعر الوحدة.</param>
public sealed record MaterialPriceRow(Guid MaterialId, string Code, string Name, string Unit, decimal Price, decimal Quantity, decimal Bonus, int Moves);

/// <param name="ByPrice">الأقلام نفسها مجموعة حسب المادة والسعر.</param>
public sealed record MaterialMovesReport(IReadOnlyList<MaterialMoveRow> Rows, IReadOnlyList<MaterialPriceRow> ByPrice);

/// <summary>مناقلة وأقلامها. المستودعان ومركزا الكلفة من رأسي الفاتورتين.</summary>
/// <param name="Rows">من فاتورة الإدخال، أو من فاتورة الإخراج إذا كانت وحدها ضمن الشروط.</param>
public sealed record TransferMovementRow(
    Guid TransferId, DateTime Date, Guid InBillId, int InNumber, Guid InTypeId, string InTypeName, Guid OutBillId, int OutNumber, Guid FromStoreId, string FromStoreName,
    Guid ToStoreId, string ToStoreName, Guid FromCostCenterId, Guid ToCostCenterId, Guid FromAccountId, string FromAccountName, Guid ToAccountId, string ToAccountName,
    Guid BranchId, bool IsPosted, string Notes, decimal Value, decimal Discount, decimal Extra, IReadOnlyList<MaterialMoveRow> Rows)
{
    public decimal Net => Value - Discount + Extra;
}

/// <summary>أقل سعر دُفع في مادة لكل مورّد ومستودع ومركز كلفة، وآخر فاتورة كان فيها.</summary>
public sealed record LowestPurchasePriceRow(
    Guid MaterialId, string Code, string Name, string Unit, Guid CustomerId, string CustomerName, Guid StoreId, string StoreName, Guid CostCenterId, string CostCenterName,
    decimal Price, Guid BillId, int BillNumber, DateTime Date);

/// <summary>أسعار مادة من حركات فرع وحده.</summary>
public sealed record BranchPriceRow(
    Guid MaterialId, string Code, string Name, string Unit, Guid BranchId, string BranchName, Guid? StoreId, string? StoreName, decimal Quantity,
    decimal AveragePrice, decimal LastPrice, DateTime? LastPriceDate, decimal MaxPrice);

/// <summary>حركة مادة واحدة. العلامة تُخفي الأقلام وحدها، والرصيد بعد كل قلم من كل الأقلام.</summary>
public sealed record MaterialLedgerFilter : StockReportFilter
{
    /// <summary>true للأسطر التي عليها علامة مراجعة، و false للتي ليست عليها.</summary>
    public bool? IsChecked { get; init; }
    /// <summary>علامات كل المستخدمين، لا علامات المستخدم الحالي وحده.</summary>
    public bool AllUsersChecks { get; init; }
}
