namespace AlMamoun.Contracts.DTOs.Reports;

/// <summary>
/// أعمار البضاعة الموجودة في To: ما خرج يُخصم من أقدم المشتريات، فالباقي هو الأحدث. مرتجع المبيعات لا يصير بضاعة جديدة، بل يُنقص ما خرج.
/// </summary>
public sealed record MaterialAgesFilter : StockReportFilter
{
    /// <summary>عدد الفترات. الأخيرة تشمل كل ما هو أقدم.</summary>
    public int PeriodCount { get; init; } = 3;
    public int PeriodDays { get; init; } = 30;
    /// <summary>فواتير الإدخال والمناقلة بضاعة لها عمر من تاريخها. وإلا فهي تُنقص ما خرج كالمرتجع.</summary>
    public bool InputsHaveAge { get; init; }
    /// <summary>كل مستودع وحده. ما وصله بمناقلة لا عمر له دون InputsHaveAge.</summary>
    public bool PerStore { get; init; }
    /// <summary>دون الهدايا، في الإدخال والإخراج.</summary>
    public bool WithoutBonus { get; init; }
    /// <summary>الفواتير التي منها الباقي.</summary>
    public bool WithBills { get; init; }
    /// <summary>المواد التي لا كمية لها أيضاً.</summary>
    public bool IncludeEmpty { get; init; }
}

/// <param name="Value">بصافي سعر فاتورة الشراء.</param>
public sealed record MaterialAgeCell(decimal Quantity, decimal Value);

/// <summary>قلم بقيت منه كمية.</summary>
/// <param name="Price">صافي سعر الوحدة بعد الحسم والإضافة.</param>
/// <param name="IsTransferred">جزء من بضاعة أول المدة، وتاريخه من الملف السابق.</param>
public sealed record MaterialAgeBill(
    Guid BillId, Guid ItemId, int BillNumber, Guid BillTypeId, string BillTypeName, DateTime Date, int Age, DateTime? ExpireDate, decimal Quantity, decimal Remaining,
    decimal Price, bool IsTransferred, string Notes)
{
    public decimal Value => Remaining * Price;
}

/// <param name="StoreId">null إذا لم يُطلب التفصيل حسب المستودعات.</param>
/// <param name="Quantity">الموجود بوحدة التقرير.</param>
/// <param name="Unmatched">ما لا يقابله شراء، فلا عمر له. وسالب إذا خرج أكثر مما دخل.</param>
/// <param name="Periods">الأحدث أولاً. مجموع كمياتها الموجود ناقص Unmatched.</param>
/// <param name="Bills">الأقدم أولاً. فارغة إذا لم تُطلب.</param>
public sealed record MaterialAgeRow(
    Guid MaterialId, string Code, string Name, Guid GroupId, string Unit, Guid? StoreId, string? StoreName, decimal Quantity, decimal Unmatched, decimal Value,
    IReadOnlyList<MaterialAgeCell> Periods, IReadOnlyList<MaterialAgeBill> Bills);
