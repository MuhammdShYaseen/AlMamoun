using AlMamoun.Contracts.DTOs.Bills;

namespace AlMamoun.Contracts.DTOs.Stores;

/// <summary>في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
public sealed record StoreTransferTypeRequest
{
    public string? Name { get; init; }
    public string? LatinName { get; init; }
    public string? Abbreviation { get; init; }
    public string? LatinAbbreviation { get; init; }
    public int? SortNumber { get; init; }
    /// <summary>بقية خيارات فاتورة الإخراج: مستودعها وحساباتها وترحيلها وقيدها. النمط الجديد يُرحّل آلياً ولا يولّد قيداً.</summary>
    public BillTypeRequest? Out { get; init; }
    /// <summary>بقية خيارات فاتورة الإدخال.</summary>
    public BillTypeRequest? In { get; init; }
    /// <summary>تُكتب الإضافات في فاتورة الإدخال. كل خيارات التوزيع مفعّلة في النمط الجديد.</summary>
    public bool? ExtraBelongsToIn { get; init; }
    public bool? ExtraBelongsToOut { get; init; }
    public bool? DiscountBelongsToIn { get; init; }
    public bool? DiscountBelongsToOut { get; init; }
    public bool? ClassBelongsToIn { get; init; }
    public bool? ClassBelongsToOut { get; init; }
}

public sealed record StoreTransferTypeResponse(
    Guid Id, string Name, string LatinName, string Abbreviation, int SortNumber, Guid OutTypeId, Guid InTypeId,
    Guid FromStoreId, Guid ToStoreId);

public sealed record StoreTransferTypeDetails(
    Guid Id, BillTypeDetails Out, BillTypeDetails In, bool ExtraBelongsToIn, bool ExtraBelongsToOut, bool DiscountBelongsToIn,
    bool DiscountBelongsToOut, bool ClassBelongsToIn, bool ClassBelongsToOut);

public sealed record StoreTransferItemRequest
{
    public required Guid MaterialId { get; init; }
    public required decimal Quantity { get; init; }
    /// <summary>سعر وحدة القلم في الفاتورتين. إذا لم يُرسل: السعر الافتراضي في نمط الإخراج، وإلا فالكلفة.</summary>
    public decimal? Price { get; init; }
    public MaterialUnit Unit { get; init; } = MaterialUnit.First;
    /// <summary>كم وحدة أولى في وحدة هذا القلم. يُقبل فقط إذا كان معامل الوحدة متغيراً في بطاقة المادة.</summary>
    public decimal? UnitFactor { get; init; }
    public decimal? Quantity2 { get; init; }
    public decimal? Quantity3 { get; init; }
    /// <summary>حسم القلم كله، لا حسم الوحدة.</summary>
    public decimal Discount { get; init; }
    public decimal Extra { get; init; }
    /// <summary>إذا لم يُرسل فهو مستودع المناقلة.</summary>
    public Guid? FromStoreId { get; init; }
    public Guid? ToStoreId { get; init; }
    public string? Class { get; init; }
    public DateTime? ExpireDate { get; init; }
    public IReadOnlyList<string> SerialNumbers { get; init; } = [];
    public string? Notes { get; init; }
}

public sealed record StoreTransferRequest
{
    /// <summary>لا يتغير بعد الإضافة.</summary>
    public required Guid TypeId { get; init; }
    public required DateTime Date { get; init; }
    public required IReadOnlyList<StoreTransferItemRequest> Items { get; init; }
    public IReadOnlyList<BillAdjustmentRequest> Adjustments { get; init; } = [];
    /// <summary>إذا لم يُرسل فهو المستودع الافتراضي في نمط الإخراج.</summary>
    public Guid? FromStoreId { get; init; }
    /// <summary>إذا لم يُرسل فهو المستودع الافتراضي في نمط الإدخال.</summary>
    public Guid? ToStoreId { get; init; }
    public Guid? CostCenterId { get; init; }
    /// <summary>مركز كلفة الإدخال. إذا لم يُرسل فهو مركز الإخراج.</summary>
    public Guid? ToCostCenterId { get; init; }
    public Guid? BranchId { get; init; }
    /// <summary>فرع الإدخال. إذا لم يُرسل فهو فرع الإخراج.</summary>
    public Guid? ToBranchId { get; init; }
    public Guid? CurrencyId { get; init; }
    public decimal? CurrencyRate { get; init; }
    public string? Notes { get; init; }
    /// <summary>قيم الحقول الإضافية، وتُحفظ على الفاتورتين.</summary>
    public IReadOnlyList<CustomFieldInput>? CustomFields { get; init; }
}

/// <param name="TypeId">Guid.Empty إذا حُذف النمط في البرنامج الأصلي.</param>
public sealed record StoreTransferResponse(Guid Id, Guid TypeId, BillResponse Out, BillResponse In);

public sealed record StoreTransferSummary(
    Guid Id, int Number, DateTime Date, Guid OutBillId, Guid InBillId, Guid OutTypeId, Guid InTypeId, Guid FromStoreId, Guid ToStoreId,
    decimal Total, bool IsPosted, Guid BranchId, Guid ToBranchId, string Notes);
