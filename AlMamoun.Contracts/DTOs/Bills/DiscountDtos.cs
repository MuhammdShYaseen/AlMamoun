namespace AlMamoun.Contracts.DTOs.Bills;

/// <summary>شريحة حسب مجموع الفاتورة بالعملة الأساسية. الحدان ضمنها.</summary>
public sealed record DiscountRangeLine
{
    public required decimal From { get; init; }
    public required decimal To { get; init; }
    public DiscountKind Kind { get; init; }
    public required decimal Value { get; init; }
}

/// <summary>حسم على مادة أو على مواد مجموعة. يُرسل أحد المعرّفين فقط.</summary>
public sealed record DiscountItemLine
{
    public Guid? MaterialId { get; init; }
    /// <summary>مواد المجموعة نفسها، دون المجموعات التي تحتها. بند المادة يتقدم على بند مجموعتها.</summary>
    public Guid? MaterialGroupId { get; init; }
    public DiscountKind Kind { get; init; }
    /// <summary>نسبة من السعر، أو مبلغ يُحسم من كل وحدة.</summary>
    public required decimal Value { get; init; }
}

/// <summary>في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
public sealed record DiscountTypeRequest
{
    public string? Name { get; init; }
    public string? LatinName { get; init; }
    public string? Abbreviation { get; init; }
    public string? LatinAbbreviation { get; init; }
    public int? SortNumber { get; init; }
    /// <summary>أقل مجموع يُمنح عنده الحسم، بالعملة الأساسية.</summary>
    public decimal? MinimumTotal { get; init; }
    /// <summary>أول يوم. ‏1980-01-01 تلغي التاريخ.</summary>
    public DateTime? BeginDate { get; init; }
    /// <summary>آخر يوم. ‏1980-01-01 تلغي التاريخ.</summary>
    public DateTime? EndDate { get; init; }
    /// <summary>الحساب الذي يُسجّل عليه الحسم.</summary>
    public Guid? AccountId { get; init; }
    public DiscountKind? Kind { get; init; }
    public decimal? Value { get; init; }
    /// <summary>true يحسم على المواد المذكورة في Items وحدها، و false على مجموع الفاتورة.</summary>
    public bool? IsDetailed { get; init; }
    /// <summary>الشريحة المطابقة تحل محل Value. القائمة المرسلة تحل محل السابقة كلها.</summary>
    public IReadOnlyList<DiscountRangeLine>? Ranges { get; init; }
    /// <summary>القائمة المرسلة تحل محل السابقة كلها.</summary>
    public IReadOnlyList<DiscountItemLine>? Items { get; init; }
}

public sealed record DiscountTypeResponse(
    Guid Id, int Number, int SortNumber, string Name, string LatinName, string Abbreviation, DiscountKind Kind, decimal Value, bool IsDetailed,
    decimal MinimumTotal, DateTime? BeginDate, DateTime? EndDate, Guid AccountId);

/// <param name="Name">اسم المادة أو المجموعة.</param>
public sealed record DiscountItemResponse(string Code, string Name, DiscountItemLine Line);

public sealed record DiscountTypeDetails(
    DiscountTypeResponse Type, string LatinAbbreviation, IReadOnlyList<DiscountRangeLine> Ranges, IReadOnlyList<DiscountItemResponse> Items);

// ── الحساب ────────────────────────────────────────────────────────────────────

/// <param name="Price">سعر وحدة القلم.</param>
/// <param name="Quantity">الكمية بوحدة القلم.</param>
public sealed record DiscountCalculationItem(Guid MaterialId, decimal Price, decimal Quantity);

/// <summary>أقلام الفاتورة قبل الحسم، بالعملة الأساسية.</summary>
public sealed record DiscountCalculationRequest
{
    /// <summary>إذا لم يُرسل فهو اليوم.</summary>
    public DateTime? Date { get; init; }
    public required IReadOnlyList<DiscountCalculationItem> Items { get; init; }
}

/// <summary>نتيجة الحساب، ولا تُحفظ: تُرسل بعدها مع الفاتورة في حسم القلم أو في حسميات الفاتورة.</summary>
/// <param name="Obstacle">لماذا لم يُمنح الحسم، أو null إذا مُنح.</param>
/// <param name="BillDiscount">الحسم على مجموع الفاتورة، ويُسجّل على AccountId.</param>
/// <param name="ItemDiscounts">حسم كل قلم كله، بترتيب الأقلام المرسلة.</param>
public sealed record DiscountCalculation(
    Guid DiscountTypeId, Guid AccountId, decimal Total, decimal BillDiscount, IReadOnlyList<decimal> ItemDiscounts, DomainWarning? Obstacle)
{
    public decimal TotalDiscount => BillDiscount + ItemDiscounts.Sum();
}

// ── بطاقات الحسم ──────────────────────────────────────────────────────────────

/// <summary>في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
public sealed record DiscountCardTypeRequest
{
    public string? Name { get; init; }
    /// <summary>الحسم الذي تعطيه البطاقة.</summary>
    public Guid? DiscountTypeId { get; init; }
    /// <summary>المشتريات التي تُمنح عندها البطاقة، بعملتها. للعلم فقط.</summary>
    public decimal? MinimumPurchases { get; init; }
    /// <summary>مدة البطاقة كما تُكتب في بطاقة النمط. لا تُحسب منها نهاية البطاقة.</summary>
    public int? Period { get; init; }
    /// <summary>إذا لم تُرسل عند الإضافة فالعملة الأساسية.</summary>
    public Guid? CurrencyId { get; init; }
    public decimal? CurrencyRate { get; init; }
    public bool? UsesPoints { get; init; }
    public decimal? CollectPoint { get; init; }
    public decimal? SpendPoint { get; init; }
    public bool? HasEndDate { get; init; }
}

public sealed record DiscountCardTypeResponse(
    Guid Id, int Number, string Name, Guid DiscountTypeId, string DiscountTypeName, decimal MinimumPurchases, int Period, Guid CurrencyId,
    decimal CurrencyRate, bool UsesPoints, decimal CollectPoint, decimal SpendPoint, bool HasEndDate);

/// <summary>في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
public sealed record DiscountCardStatusRequest
{
    public string? Name { get; init; }
    /// <summary>رقم الحالة في البرنامج الأصلي. يُحفظ كما هو، ولا يمنع استعمال البطاقة: لمنعها استخدم القفل.</summary>
    public int? State { get; init; }
}

public sealed record DiscountCardStatusResponse(Guid Id, int Number, string Name, int State);

/// <summary>في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
public sealed record DiscountCardRequest
{
    /// <summary>لا يتكرر بين البطاقات.</summary>
    public string? Code { get; init; }
    public Guid? CardTypeId { get; init; }
    public Guid? CustomerId { get; init; }
    public Guid? StatusId { get; init; }
    /// <summary>أول يوم. ‏1980-01-01 تلغي التاريخ.</summary>
    public DateTime? StartDate { get; init; }
    /// <summary>آخر يوم. ‏1980-01-01 تلغي التاريخ.</summary>
    public DateTime? EndDate { get; init; }
    public string? Notes { get; init; }
    public Guid? BranchId { get; init; }
}

/// <param name="CardNumber">رقم تسلسلي. الأكبر هو بطاقة الزبون الأحدث.</param>
public sealed record DiscountCardResponse(
    Guid Id, string Code, int CardNumber, Guid CustomerId, string CustomerName, Guid CardTypeId, string CardTypeName, Guid StatusId, string StatusName,
    DateTime? StartDate, DateTime? EndDate, bool IsLocked, decimal TotalBuy, decimal TotalPoints, Guid BranchId, string Notes);
