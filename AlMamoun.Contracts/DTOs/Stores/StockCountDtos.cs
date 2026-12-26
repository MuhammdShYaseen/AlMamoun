namespace AlMamoun.Contracts.DTOs.Stores;

/// <summary>ما في المستودع حسب الفواتير المرحّلة. الكميات بالوحدة الأولى.</summary>
/// <param name="ExpireDate">سطر لكل تاريخ صلاحية.</param>
/// <param name="SerialNumber">سطر لكل رقم تسلسلي موجود.</param>
/// <param name="Quantity2">بالوحدة الثانية إذا كان معاملها متغيراً، وإلا فصفر.</param>
public sealed record StockSheetRow(
    Guid MaterialId, string MaterialCode, string MaterialName, string UnitName, DateTime? ExpireDate, string? SerialNumber,
    decimal Quantity, decimal Quantity2, decimal Quantity3);

public sealed record StockCountLine
{
    public required Guid MaterialId { get; init; }
    /// <summary>الكمية المعدودة بوحدة السطر. الصفر يعني أن المادة غير موجودة.</summary>
    public required decimal Quantity { get; init; }
    public MaterialUnit Unit { get; init; } = MaterialUnit.First;
    /// <summary>كم وحدة أولى في وحدة هذا السطر. يُقبل فقط إذا كان معامل الوحدة متغيراً في بطاقة المادة.</summary>
    public decimal? UnitFactor { get; init; }
    /// <summary>المعدود بالوحدة الثانية، إذا كان معاملها متغيراً ولم تكن هي وحدة السطر.</summary>
    public decimal? Quantity2 { get; init; }
    public decimal? Quantity3 { get; init; }
    /// <summary>للمادة ذات الصلاحية سطر لكل تاريخ.</summary>
    public DateTime? ExpireDate { get; init; }
    /// <summary>للمادة ذات الأرقام التسلسلية سطر لكل رقم، وكميته 1 إذا وُجد و0 إذا لم يوجد.</summary>
    public string? SerialNumber { get; init; }
}

/// <summary>في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
public sealed record StockCountRequest
{
    /// <summary>مطلوب مع الأسطر، لمقارنتها بما في البرنامج.</summary>
    public Guid? StoreId { get; init; }
    /// <summary>تُقارن الكميات بما في المستودع حتى نهاية هذا اليوم. إذا لم يُرسل عند الإضافة فهو اليوم.</summary>
    public DateTime? Date { get; init; }
    /// <summary>إذا لم يُرسل عند الإضافة فهو اسم المستودع.</summary>
    public string? Description { get; init; }
    public string? Note { get; init; }
    /// <summary>القائمة المرسلة تحل محل السابقة كلها. المادة التي لا ترد فيها لا تُسوّى.</summary>
    public IReadOnlyList<StockCountLine>? Items { get; init; }
}

public sealed record StockCountSummary(
    Guid Id, int Number, DateTime Date, string Description, string Note, int ItemsCount, bool IsAdjusted);

/// <param name="Quantity">الكميات بوحدة السطر.</param>
/// <param name="StockQuantity">ما كان في البرنامج.</param>
public sealed record StockCountItemResponse(
    int Number, Guid MaterialId, string MaterialCode, string MaterialName, MaterialUnit Unit, decimal UnitFactor, DateTime? ExpireDate,
    string? SerialNumber, decimal Quantity, decimal StockQuantity, decimal Difference, decimal Quantity2, decimal StockQuantity2,
    decimal Quantity3, decimal StockQuantity3);

/// <param name="StoreId">يُعرف بعد التسوية فقط: جدول المحاضر الأصلي لا يحفظ المستودع.</param>
public sealed record StockCountDetails(
    Guid Id, int Number, DateTime Date, string Description, string Note, Guid UserId, Guid? StoreId, IReadOnlyList<Guid> AdjustmentBillIds,
    IReadOnlyList<StockCountItemResponse> Items);

/// <param name="InBillId">فاتورة الزيادة، أو null إذا لم توجد زيادة.</param>
/// <param name="OutBillId">فاتورة النقص، أو null إذا لم يوجد نقص.</param>
public sealed record StockAdjustmentResult(Guid? InBillId, Guid? OutBillId, IReadOnlyList<DomainWarning> Warnings);

/// <summary>خيارات إحدى فاتورتي التسوية. الحقل الذي لا يُرسل يبقى كما هو.</summary>
public sealed record StockAdjustmentSideRequest
{
    public Guid? BillTypeId { get; init; }
    public Guid? CostCenterId { get; init; }
    /// <summary>سعر المواد في الفاتورة. None يأخذ السعر الافتراضي في النمط، وإلا فالكلفة.</summary>
    public EntryPriceSource? Price { get; init; }
    public Guid? CustomerId { get; init; }
    public PaymentMethod? PaymentMethod { get; init; }
    public int? VendorNumber { get; init; }
    public int? SalesmanNumber { get; init; }
}

public sealed record StockAdjustmentSettingsRequest
{
    /// <summary>فاتورة الزيادة.</summary>
    public StockAdjustmentSideRequest? In { get; init; }
    /// <summary>فاتورة النقص.</summary>
    public StockAdjustmentSideRequest? Out { get; init; }
}

public sealed record StockAdjustmentSide(
    Guid BillTypeId, Guid CostCenterId, EntryPriceSource Price, Guid CustomerId, PaymentMethod PaymentMethod, int VendorNumber, int SalesmanNumber);

/// <param name="StoreId">Guid.Empty للإعداد العام.</param>
public sealed record StockAdjustmentSettingsResponse(Guid StoreId, StockAdjustmentSide In, StockAdjustmentSide Out);
