namespace AlMamoun.Contracts.DTOs.Bills;

/// <summary>قلم في الفاتورة. الكميات بوحدة القلم، والأسعار بعملة الفاتورة.</summary>
public sealed record BillItemRequest
{
    public required Guid MaterialId { get; init; }
    public required decimal Quantity { get; init; }
    /// <summary>سعر وحدة القلم. في نظام TTC أرسله شاملاً الضريبة.</summary>
    public required decimal Price { get; init; }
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
    public decimal Extra { get; init; }
    /// <summary>نسبة الضريبة. إذا لم تُرسل تؤخذ من بطاقة المادة.</summary>
    public decimal? VatRatio { get; init; }
    /// <summary>إذا لم يُرسل فهو مستودع الفاتورة.</summary>
    public Guid? StoreId { get; init; }
    public Guid? CostCenterId { get; init; }
    public DateTime? ExpireDate { get; init; }
    public IReadOnlyList<string> SerialNumbers { get; init; } = [];
    public string? Notes { get; init; }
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
    /// <summary>إذا لم يُرسل فهو مستودع النمط الافتراضي.</summary>
    public Guid? StoreId { get; init; }
    public Guid? CostCenterId { get; init; }
    public Guid? BranchId { get; init; }
    public Guid? CurrencyId { get; init; }
    public decimal? CurrencyRate { get; init; }
    public string? Notes { get; init; }
    /// <summary>نسب توزيع خاصة بهذه الفاتورة، إذا كان أحد حساباتها أو مركز كلفتها توزيعياً ويسمح بتغيير نسبه. في التعديل: null تُبقي النسب كما هي.</summary>
    public IReadOnlyList<DocumentDistribution>? Distributions { get; init; }
}

public sealed record BillItemResponse(
    int Number, Guid MaterialId, string MaterialCode, string MaterialName, MaterialUnit Unit, decimal Quantity,
    decimal BonusQuantity, decimal Price, decimal Discount, decimal Extra, decimal VatRatio, decimal Vat, decimal Profits,
    Guid StoreId, DateTime? ExpireDate, IReadOnlyList<string> SerialNumbers, string Notes);

public sealed record BillAdjustmentResponse(Guid AccountId, decimal Discount, decimal Extra, Guid ContraAccountId, string Notes);

/// <summary>المبالغ بالعملة الأساسية. اقسمها على CurrencyRate لتحصل عليها بعملة الفاتورة.</summary>
public sealed record BillResponse(
    Guid Id, int Number, DateTime Date, Guid BillTypeId, string BillTypeName, Guid CustomerId, string CustomerName,
    Guid AccountId, PaymentMethod PaymentMethod, Guid StoreId, Guid CurrencyId, decimal CurrencyRate,
    decimal Total, decimal TotalDiscount, decimal TotalExtra, decimal Vat, decimal NetTotal, decimal FirstPayment,
    decimal Profits, bool IsPosted, bool HasEntry, string Notes,
    IReadOnlyList<BillItemResponse> Items, IReadOnlyList<BillAdjustmentResponse> Adjustments,
    IReadOnlyList<DocumentDistribution> Distributions);

public sealed record BillSummary(
    Guid Id, int Number, DateTime Date, Guid BillTypeId, Guid CustomerId, string CustomerName, PaymentMethod PaymentMethod,
    decimal Total, decimal TotalDiscount, decimal TotalExtra, decimal Vat, bool IsPosted)
{
    public decimal NetTotal => Total - TotalDiscount + TotalExtra + Vat;
}

/// <summary>نمط الفاتورة. في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
public sealed record BillTypeRequest
{
    public string? Name { get; init; }
    public string? LatinName { get; init; }
    /// <summary>للإضافة فقط: يحدد الاتجاه، وهل تؤثر الفاتورة في الكلفة والربح وآخر سعر.</summary>
    public BillKind Kind { get; init; } = BillKind.Sale;
    public VatSystem? VatSystem { get; init; }
    public Guid? StoreId { get; init; }

    /// <summary>المبيعات أو المشتريات</summary>
    public Guid? MaterialAccountId { get; init; }
    /// <summary>الصندوق</summary>
    public Guid? CashAccountId { get; init; }
    public Guid? DiscountAccountId { get; init; }
    public Guid? ExtraAccountId { get; init; }
    public Guid? VatAccountId { get; init; }
    public Guid? BonusAccountId { get; init; }
    public Guid? BonusContraAccountId { get; init; }

    /// <summary>جرد مستمر: يولّد قيد الكلفة والمخزون مع كل فاتورة. يلزمه الحسابان التاليان.</summary>
    public bool? ContinuousInventory { get; init; }
    public Guid? CostAccountId { get; init; }
    public Guid? StockAccountId { get; init; }

    /// <summary>هل تُرحّل الفاتورة إلى المستودعات عند حفظها؟</summary>
    public bool? AutoPost { get; init; }
    /// <summary>هل يُولّد قيدها عند حفظها؟</summary>
    public bool? AutoEntry { get; init; }
    /// <summary>هل يُرحّل قيدها عند توليده؟</summary>
    public bool? AutoEntryPost { get; init; }
    /// <summary>لا ترحّل إلى المستودعات أبداً، مثل عرض السعر.</summary>
    public bool? NoPost { get; init; }
    /// <summary>لا تولّد قيداً أبداً.</summary>
    public bool? NoEntry { get; init; }
    /// <summary>قيد مختصر: سطر واحد لكل حساب.</summary>
    public bool? ShortEntry { get; init; }
    /// <summary>هل يُكتب مركز الكلفة على أسطر المواد؟</summary>
    public bool? CostToItems { get; init; }
    /// <summary>هل يُكتب مركز الكلفة على سطر الزبون؟</summary>
    public bool? CostToCustomer { get; init; }
}

public sealed record BillTypeResponse(
    Guid Id, string Name, string LatinName, BillKind Kind, bool IsInput, VatSystem VatSystem, Guid StoreId,
    Guid MaterialAccountId, Guid CashAccountId, bool ContinuousInventory, bool AutoPost, bool AutoEntry, bool AutoEntryPost,
    bool NoPost, bool NoEntry);
