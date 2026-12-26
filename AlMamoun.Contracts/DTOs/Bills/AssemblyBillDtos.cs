namespace AlMamoun.Contracts.DTOs.Bills;

/// <summary>في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
public sealed record AssemblyBillTypeRequest
{
    public string? Name { get; init; }
    public string? LatinName { get; init; }
    public string? Abbreviation { get; init; }
    public string? LatinAbbreviation { get; init; }
    public int? SortNumber { get; init; }
    /// <summary>خيارات فاتورة إخراج المكوّنات: مستودعها وحساباتها وترحيلها وقيدها. النمط الجديد يُرحّل آلياً ولا يولّد قيداً.</summary>
    public BillTypeRequest? Out { get; init; }
    /// <summary>خيارات فاتورة إدخال المادة المجمّعة. تدخل بكلفة مكوّناتها، فتؤثر في سعرها الوسطي.</summary>
    public BillTypeRequest? In { get; init; }
    /// <summary>نمط بيع عادي تُباع به المادة المجمّعة فور تجميعها. Guid.Empty: التجميع إلى المستودع فقط.</summary>
    public Guid? FinalTypeId { get; init; }
}

public sealed record AssemblyBillTypeResponse(
    Guid Id, string Name, string LatinName, string Abbreviation, int SortNumber, Guid OutTypeId, Guid InTypeId, Guid FinalTypeId,
    Guid FromStoreId, Guid ToStoreId);

public sealed record AssemblyBillTypeDetails(Guid Id, BillTypeDetails Out, BillTypeDetails In, Guid FinalTypeId);

/// <summary>مكوّن في مادة مجمّعة.</summary>
public sealed record AssemblyComponentRequest
{
    public required Guid MaterialId { get; init; }
    /// <summary>الكمية في وحدة أولى واحدة من المادة المجمّعة، كما في بطاقتها.</summary>
    public required decimal Quantity { get; init; }
    public MaterialUnit Unit { get; init; } = MaterialUnit.First;
    /// <summary>إذا لم يُرسل فهو مستودع الإخراج.</summary>
    public Guid? StoreId { get; init; }
    public string? Class { get; init; }
    public DateTime? ExpireDate { get; init; }
    public IReadOnlyList<string> SerialNumbers { get; init; } = [];
    public string? Notes { get; init; }
}

/// <summary>مادة مجمّعة. السعر والحسم والإضافة والضريبة لفاتورة البيع، أما الإدخال فبكلفة المكوّنات دائماً.</summary>
public sealed record AssemblyItemRequest
{
    public required Guid MaterialId { get; init; }
    public required decimal Quantity { get; init; }
    public MaterialUnit Unit { get; init; } = MaterialUnit.First;
    /// <summary>سعر بيع وحدة القلم. إذا لم يُرسل: السعر الافتراضي في نمط البيع.</summary>
    public decimal? Price { get; init; }
    /// <summary>حسم القلم كله، لا حسم الوحدة.</summary>
    public decimal Discount { get; init; }
    public decimal Extra { get; init; }
    public decimal? VatRatio { get; init; }
    public string? Class { get; init; }
    public DateTime? ExpireDate { get; init; }
    public IReadOnlyList<string> SerialNumbers { get; init; } = [];
    public string? Notes { get; init; }
    /// <summary>إذا لم تُرسل فمكوّنات البطاقة. المكوّن المرن وحده تتغير كميته أو يُستبدل، والإلزامي لا يُحذف دون بديل.</summary>
    public IReadOnlyList<AssemblyComponentRequest>? Components { get; init; }
}

public sealed record AssemblyBillRequest
{
    /// <summary>لا يتغير بعد الإضافة.</summary>
    public required Guid TypeId { get; init; }
    public required DateTime Date { get; init; }
    public required IReadOnlyList<AssemblyItemRequest> Items { get; init; }
    /// <summary>مستودع المكوّنات. إذا لم يُرسل فهو المستودع الافتراضي في نمط الإخراج.</summary>
    public Guid? FromStoreId { get; init; }
    /// <summary>مستودع المادة المجمّعة، ومنه تُباع. إذا لم يُرسل فهو المستودع الافتراضي في نمط الإدخال.</summary>
    public Guid? ToStoreId { get; init; }
    public Guid? CostCenterId { get; init; }
    public Guid? BranchId { get; init; }
    public Guid? CurrencyId { get; init; }
    public decimal? CurrencyRate { get; init; }
    public string? Notes { get; init; }

    // ── فاتورة البيع: لا تُقبل إذا كان النمط يجمع إلى المستودع فقط ────────
    public Guid? CustomerId { get; init; }
    /// <summary>إذا لم يُرسل: حساب الزبون للآجلة، وحساب النمط الافتراضي للنقدية.</summary>
    public Guid? AccountId { get; init; }
    public PaymentMethod PaymentMethod { get; init; } = PaymentMethod.Cash;
    public decimal FirstPayment { get; init; }
    public Guid? FirstPaymentAccountId { get; init; }
    public IReadOnlyList<BillAdjustmentRequest> Adjustments { get; init; } = [];
    /// <summary>قيم الحقول الإضافية في فاتورة البيع.</summary>
    public IReadOnlyList<CustomFieldInput>? CustomFields { get; init; }
}

/// <param name="ItemNumber">رقم قلم المادة المجمّعة في فاتورة الإدخال.</param>
/// <param name="Quantity">الكمية في وحدة أولى واحدة من المادة المجمّعة.</param>
/// <param name="Price">كلفة وحدة المكوّن بالعملة الأساسية.</param>
public sealed record AssemblyComponentResponse(
    int ItemNumber, Guid ParentMaterialId, Guid MaterialId, string Code, string Name, decimal Quantity, MaterialUnit Unit, decimal Price,
    bool IsFlexible, bool IsRequired, bool PrintInBill, bool PrintPriceInBill, string Class, string Notes);

/// <param name="TypeId">Guid.Empty إذا حُذف النمط في البرنامج الأصلي.</param>
/// <param name="Final">فاتورة البيع، أو null إذا كان التجميع إلى المستودع فقط.</param>
public sealed record AssemblyBillResponse(
    Guid Id, Guid TypeId, BillResponse Out, BillResponse In, BillResponse? Final, IReadOnlyList<AssemblyComponentResponse> Components);

/// <param name="Cost">كلفة ما جُمع.</param>
public sealed record AssemblyBillSummary(
    Guid Id, int Number, DateTime Date, Guid OutBillId, Guid InBillId, Guid? FinalBillId, int? FinalNumber, string? CustomerName,
    Guid FromStoreId, Guid ToStoreId, decimal Cost, bool IsPosted, Guid BranchId, string Notes);
