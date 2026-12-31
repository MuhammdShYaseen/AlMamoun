using System.ComponentModel.DataAnnotations;
namespace AlMamoun.Contracts.DTOs.Bills;

/// <summary>قلم في الفاتورة. الكميات بوحدة القلم، والأسعار بعملة الفاتورة.</summary>
public sealed record BillItemRequest
{
    public required Guid MaterialId { get; init; }
    public required decimal Quantity { get; init; }
    /// <summary>سعر وحدة القلم. في نظام TTC أرسله شاملاً الضريبة. إذا لم يُرسل يؤخذ حسب السعر الافتراضي في النمط.</summary>
    public decimal? Price { get; init; }
    public MaterialUnit Unit { get; init; } = MaterialUnit.First;
    /// <summary>كم وحدة أولى في وحدة هذا القلم. يُقبل فقط إذا كان معامل الوحدة متغيراً في بطاقة المادة.</summary>
    public decimal? UnitFactor { get; init; }
    /// <summary>كمية القلم بالوحدة الثانية، إذا كان معاملها متغيراً ولم تكن هي وحدة القلم.</summary>
    public decimal? Quantity2 { get; init; }
    public decimal? Quantity3 { get; init; }
    /// <summary>كمية الهدايا.</summary>
    public decimal BonusQuantity { get; init; }
    /// <summary>حسم القلم كله، لا حسم الوحدة.</summary>
    public decimal Discount { get; init; }
    /// <summary>إضافة القلم كله، دون كلف الاعتماد: هذه تُحسب من قيمها وتُضاف إليها عند الحفظ.</summary>
    public decimal Extra { get; init; }
    /// <summary>نسبة الضريبة. إذا لم تُرسل تؤخذ من بطاقة المادة.</summary>
    public decimal? VatRatio { get; init; }
    /// <summary>إذا لم يُرسل فهو مستودع الفاتورة.</summary>
    public Guid? StoreId { get; init; }
    public Guid? CostCenterId { get; init; }
    /// <summary>الفئة، كما تُكتب في عمودها.</summary>
    public string? Class { get; init; }
    public DateTime? ExpireDate { get; init; }
    public IReadOnlyList<string> SerialNumbers { get; init; } = [];
    public string? Notes { get; init; }
    /// <summary>بند العرض الخاص الذي أخذه القلم: مادة منه أو هدية أو ميزانية فترة. العروض المناسبة من special-offers/proposals، ولا تُطبَّق وحدها.</summary>
    public Guid? SpecialOfferLineId { get; init; }
    /// <summary>رقم المجموعة في العرض متعدد المواد.</summary>
    public int SpecialOfferGroup { get; init; }
    /// <summary>بند العقد الذي أخذه القلم.</summary>
    public Guid? ContractItemId { get; init; }
    /// <summary>حصة العقد من Discount، وتُسجّل على حساب حسم العقد.</summary>
    public decimal ContractDiscount { get; init; }
}

/// <summary>حسم أو إضافة على الفاتورة كلها، مثل أجور النقل.</summary>
public sealed record BillAdjustmentRequest
{
    public required Guid AccountId { get; init; }
    public decimal Discount { get; init; }
    public decimal Extra { get; init; }
    /// <summary>من يتحمل المبلغ بدل الزبون.</summary>
    public Guid? ContraAccountId { get; init; }
    public string? Notes { get; init; }
}

public sealed record BillRequest
{
    public required Guid BillTypeId { get; init; }
    public required DateTime Date { get; init; }
    public required IReadOnlyList<BillItemRequest> Items { get; init; }
    public IReadOnlyList<BillAdjustmentRequest> Adjustments { get; init; } = [];
    public Guid? CustomerId { get; init; }
    /// <summary>الحساب الذي تُسجّل عليه الفاتورة. إذا لم يُرسل: حساب الزبون للآجلة، وحساب النمط الافتراضي للنقدية.</summary>
    public Guid? AccountId { get; init; }
    public PaymentMethod PaymentMethod { get; init; } = PaymentMethod.Cash;
    /// <summary>ما دفعه الزبون من الفاتورة الآجلة عند تسجيلها.</summary>
    public decimal FirstPayment { get; init; }
    public Guid? FirstPaymentAccountId { get; init; }
    /// <summary>استحقاق الفاتورة الآجلة. إذا لم يُرسل: شرط الزبون ثم شرط النمط في الفاتورة الجديدة، وشرط الفاتورة نفسها في التعديل.</summary>
    public DateTime? DueDate { get; init; }
    /// <summary>إذا لم يُرسل فهو مستودع النمط الافتراضي.</summary>
    public Guid? StoreId { get; init; }
    public Guid? CostCenterId { get; init; }
    public Guid? BranchId { get; init; }
    public Guid? CurrencyId { get; init; }
    public decimal? CurrencyRate { get; init; }
    public string? Notes { get; init; }
    /// <summary>درجة السرية من 1 إلى 3. في الإضافة: 1 إذا لم تُرسل، وفي التعديل تبقى كما هي.</summary>
    [Range(1, 3)] public int? Security { get; init; }
    /// <summary>رقم المندوب. في التعديل: null يبقيه كما هو.</summary>
    public long? VendorNumber { get; init; }
    /// <summary>رقم البائع. في التعديل: null يبقيه كما هو.</summary>
    public long? SalesmanNumber { get; init; }
    /// <summary>نسب توزيع خاصة بهذه الفاتورة، إذا كان أحد حساباتها أو مركز كلفتها توزيعياً ويسمح بتغيير نسبه. في التعديل: null تُبقي النسب كما هي.</summary>
    public IReadOnlyList<DocumentDistribution>? Distributions { get; init; }
    /// <summary>قيم الحقول الإضافية. في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    public IReadOnlyList<CustomFieldInput>? CustomFields { get; init; }
}

/// <summary>البيان وملاحظات الأقلام، وهي وحدها تُعدّل دون فك الترحيل.</summary>
public sealed record BillNotesRequest
{
    /// <summary>إذا لم يُرسل يبقى كما هو.</summary>
    public string? Notes { get; init; }
    /// <summary>القلم الذي لا يُرسل تبقى ملاحظته كما هي.</summary>
    public IReadOnlyList<BillItemNote> Items { get; init; } = [];
}

/// <param name="Number">رقم القلم في الفاتورة.</param>
public sealed record BillItemNote(int Number, string Notes);

/// <param name="Extra">إضافة القلم نفسه، دون حصته من كلف الاعتماد.</param>
/// <param name="LetterOfCreditCosts">حصته من كلف الاعتماد، وهي داخلة في TotalExtra.</param>
public sealed record BillItemResponse(
    int Number, Guid MaterialId, string MaterialCode, string MaterialName, MaterialUnit Unit, decimal Quantity,
    decimal BonusQuantity, decimal Price, decimal Discount, decimal Extra, decimal VatRatio, decimal Vat, decimal Profits,
    Guid StoreId, DateTime? ExpireDate, IReadOnlyList<string> SerialNumbers, string Notes, string Class, Guid? SpecialOfferLineId,
    int SpecialOfferGroup, Guid? ContractItemId, decimal ContractDiscount, decimal LetterOfCreditCosts);

public sealed record BillAdjustmentResponse(Guid AccountId, decimal Discount, decimal Extra, Guid ContraAccountId, string Notes);

/// <summary>المبالغ بالعملة الأساسية. اقسمها على CurrencyRate لتحصل عليها بعملة الفاتورة.</summary>
public sealed record BillResponse(
    Guid Id, int Number, DateTime Date, Guid BillTypeId, string BillTypeName, Guid CustomerId, string CustomerName,
    Guid AccountId, PaymentMethod PaymentMethod, Guid StoreId, Guid CurrencyId, decimal CurrencyRate,
    decimal Total, decimal TotalDiscount, decimal TotalExtra, decimal Vat, decimal NetTotal, decimal FirstPayment,
    decimal Profits, bool IsPosted, bool HasEntry, string Notes,
    IReadOnlyList<BillItemResponse> Items, IReadOnlyList<BillAdjustmentResponse> Adjustments,
    IReadOnlyList<DocumentDistribution> Distributions, Guid BranchId, IReadOnlyList<CustomFieldValueResponse> CustomFields, DateTime? DueDate,
    long VendorNumber, long SalesmanNumber, int Security);

public sealed record BillSummary(
    Guid Id, int Number, DateTime Date, Guid BillTypeId, Guid CustomerId, string CustomerName, PaymentMethod PaymentMethod,
    decimal Total, decimal TotalDiscount, decimal TotalExtra, decimal Vat, bool IsPosted, Guid BranchId)
{
    public decimal NetTotal => Total - TotalDiscount + TotalExtra + Vat;
}
