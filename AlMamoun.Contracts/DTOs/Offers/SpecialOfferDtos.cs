namespace AlMamoun.Contracts.DTOs.Offers;

// ── البطاقة ───────────────────────────────────────────────────────────────────

/// <summary>مادة أو مجموعة أو شرط مواد يشمله العرض.</summary>
public sealed record SpecialOfferItemLine
{
    /// <summary>معرّف البند الموجود عند التعديل. أرسله كما جاء، لأن أقلام الفواتير تشير إليه. البند الذي لا يُرسل يُحذف.</summary>
    public Guid? Id { get; init; }
    public OfferItemType ItemType { get; init; }
    /// <summary>معرّف المادة أو المجموعة أو الشرط المحفوظ حسب ItemType.</summary>
    public required Guid ItemId { get; init; }
    /// <summary>المجموعات التي تحت المجموعة أيضاً.</summary>
    public bool IncludesSubgroups { get; init; }
    /// <summary>في العرض متعدد المواد: الكمية كلها من قلم واحد، ولا تُجمع من عدة أقلام.</summary>
    public bool IsSpecified { get; init; }
    /// <summary>الكمية التي يتحقق عندها العرض. تجوز صفراً في العقد وحده.</summary>
    public decimal Quantity { get; init; }
    public OfferUnit Unit { get; init; } = OfferUnit.First;
    /// <summary>السعر الجديد للمادة. لعروض الحسم والعقود.</summary>
    public OfferPriceKind PriceKind { get; init; }
    /// <summary>مع PriceKind.PriceType: أحد أسعار بطاقة المادة، أو سعر الزبون.</summary>
    public EntryPriceSource? PriceType { get; init; }
    /// <summary>مع PriceKind.Specified: سعر وحدة البند بالعملة الأساسية.</summary>
    public decimal Price { get; init; }
    public OfferDiscountKind DiscountKind { get; init; }
    /// <summary>في العقد مبلغ دائماً، ويُجمع مع DiscountRatio.</summary>
    public decimal Discount { get; init; }
    /// <summary>نسبة الحسم في العقد.</summary>
    public decimal DiscountRatio { get; init; }
    /// <summary>هدايا من المادة نفسها في العقد، بوحدة البند، لكل مرة تتحقق فيها الكمية.</summary>
    public decimal BonusQuantity { get; init; }
    /// <summary>مع DiscountKind.PercentOfGift: ترتيب الهدية في Gifts، بدءاً من 1.</summary>
    public int? GiftNumber { get; init; }
}

/// <summary>ما يعطيه العرض. في عرض الهدايا يُضاف إلى الفاتورة، وفي العرض متعدد المواد يكون من أقلامها.</summary>
public sealed record SpecialOfferGiftLine
{
    /// <summary>معرّف البند الموجود عند التعديل. البند الذي لا يُرسل يُحذف.</summary>
    public Guid? Id { get; init; }
    public OfferItemType ItemType { get; init; }
    /// <summary>إذا لم يُرسل في عرض الهدايا فالهدية من المادة المشتراة نفسها.</summary>
    public Guid? ItemId { get; init; }
    public bool IncludesSubgroups { get; init; }
    public required decimal Quantity { get; init; }
    public OfferUnit Unit { get; init; } = OfferUnit.First;
    /// <summary>Unchanged تعني السعر المعتاد.</summary>
    public OfferPriceKind PriceKind { get; init; }
    public EntryPriceSource? PriceType { get; init; }
    /// <summary>مع PriceKind.Specified: سعر وحدة البند بالعملة CurrencyId.</summary>
    public decimal Price { get; init; }
    /// <summary>إذا لم تُرسل فالعملة الأساسية.</summary>
    public Guid? CurrencyId { get; init; }
    public decimal? CurrencyRate { get; init; }
    /// <summary>تُسجّل في كمية الهدايا، لا في الكمية.</summary>
    public bool IsBonus { get; init; }
    public OfferDiscountKind DiscountKind { get; init; }
    public decimal Discount { get; init; }
}

/// <summary>حسم في العقد على مشتريات الزبون من مادة أو مجموعة إذا بلغت حداً. يُحتسب بقيد من offer-contracts.</summary>
public sealed record ConditionalDiscountLine
{
    /// <summary>معرّف البند الموجود عند التعديل. البند الذي لا يُرسل يُحذف.</summary>
    public Guid? Id { get; init; }
    public OfferItemType ItemType { get; init; }
    /// <summary>مواد المجموعة نفسها، دون المجموعات التي تحتها.</summary>
    public required Guid ItemId { get; init; }
    public OfferThresholdKind ThresholdKind { get; init; }
    /// <summary>أقل كمية أو قيمة في السنة.</summary>
    public decimal Threshold { get; init; }
    public OfferUnit Unit { get; init; } = OfferUnit.First;
    public required decimal DiscountRatio { get; init; }
}

/// <summary>ميزانية الحسم لفترة من فترات الموازنة.</summary>
public sealed record OfferBudgetLine
{
    /// <summary>معرّف البند الموجود عند التعديل. البند الذي لا يُرسل يُحذف.</summary>
    public Guid? Id { get; init; }
    public required Guid PeriodId { get; init; }
    public required decimal Budget { get; init; }
}

/// <summary>في التعديل: الحقل الذي لا يُرسل يبقى كما هو، والقائمة المرسلة تحل محل السابقة كلها.</summary>
public sealed record SpecialOfferRequest
{
    /// <summary>إذا لم يُرسل عند الإضافة فهو رقم العرض.</summary>
    public string? Code { get; init; }
    public string? Name { get; init; }
    public string? LatinName { get; init; }
    /// <summary>لا يتغير بعد الإضافة.</summary>
    public SpecialOfferKind? Kind { get; init; }
    /// <summary>أول يوم. لا يلزم لعرض الميزانية، لأن فتراته تحدد مدته.</summary>
    public DateTime? StartDate { get; init; }
    /// <summary>آخر يوم، وهو ضمن العرض.</summary>
    public DateTime? EndDate { get; init; }
    public bool? IsActive { get; init; }
    /// <summary>العرض لزبائن هذا الحساب وما تحته. المعرّف الفارغ يلغيه.</summary>
    public Guid? AccountId { get; init; }
    /// <summary>العرض لفواتير هذا المركز وما تحته. المعرّف الفارغ يلغيه.</summary>
    public Guid? CostCenterId { get; init; }
    /// <summary>شرط زبائن محفوظ. في العقد يحل محل AccountId. المعرّف الفارغ يلغيه.</summary>
    public Guid? CustomerConditionId { get; init; }
    /// <summary>أنماط الفواتير التي يعمل فيها. القائمة الفارغة تعني كل الأنماط.</summary>
    public IReadOnlyList<Guid>? BillTypeIds { get; init; }
    public string? Class { get; init; }
    public string? Group { get; init; }
    public OfferItemsCondition? ItemsCondition { get; init; }
    public OfferGiftsCondition? GiftsCondition { get; init; }
    /// <summary>مع ItemsCondition.Total: الكمية المجموعة من كل البنود.</summary>
    public decimal? Quantity { get; init; }
    public OfferUnit? Unit { get; init; }
    /// <summary>أقلام العقد يجوز أن تدخل في عرض آخر أيضاً.</summary>
    public bool? CanCombine { get; init; }
    /// <summary>حساب المبيعات لأقلام العرض، بدل حساب المادة أو النمط. المعرّف الفارغ يلغيه.</summary>
    public Guid? ItemsAccountId { get; init; }
    public Guid? ItemsDiscountAccountId { get; init; }
    public Guid? GiftsAccountId { get; init; }
    public Guid? GiftsDiscountAccountId { get; init; }
    public IReadOnlyList<SpecialOfferItemLine>? Items { get; init; }
    public IReadOnlyList<SpecialOfferGiftLine>? Gifts { get; init; }
    public IReadOnlyList<ConditionalDiscountLine>? ConditionalDiscounts { get; init; }
    public IReadOnlyList<OfferBudgetLine>? Budgets { get; init; }
}

/// <param name="IsRunning">فعّال وتاريخ اليوم ضمن مدته. عرض الميزانية: فعّال فقط.</param>
/// <param name="IsUsed">دخل في فاتورة.</param>
public sealed record SpecialOfferSummary(
    Guid Id, int Number, string Code, string Name, string LatinName, SpecialOfferKind Kind, DateTime? StartDate, DateTime? EndDate, bool IsActive,
    bool IsRunning, bool IsUsed);

/// <param name="Code">رمز المادة أو المجموعة. الشرط لا رمز له.</param>
/// <param name="Name">اسم المادة أو المجموعة أو الشرط.</param>
public sealed record SpecialOfferItemResponse(string Code, string Name, SpecialOfferItemLine Line);

public sealed record SpecialOfferGiftResponse(string Code, string Name, SpecialOfferGiftLine Line);

public sealed record ConditionalDiscountResponse(string Code, string Name, ConditionalDiscountLine Line);

/// <param name="Applied">ما مُنح من الحسم في هذه الفترة.</param>
public sealed record OfferBudgetResponse(string PeriodName, DateTime? From, DateTime? To, decimal Applied, OfferBudgetLine Line)
{
    public decimal Remaining => Line.Budget - Applied;
}

/// <param name="LastUsedOn">تاريخ آخر فاتورة دخل فيها العرض.</param>
/// <param name="UsedBillTypeIds">أنماط الفواتير التي استعملته، ولا تُزال منه.</param>
public sealed record SpecialOfferDetails(
    SpecialOfferSummary Offer, Guid AccountId, Guid CostCenterId, Guid CustomerConditionId, IReadOnlyList<Guid> BillTypeIds, string Class, string Group,
    OfferItemsCondition ItemsCondition, OfferGiftsCondition GiftsCondition, decimal Quantity, OfferUnit Unit, bool CanCombine, Guid ItemsAccountId,
    Guid ItemsDiscountAccountId, Guid GiftsAccountId, Guid GiftsDiscountAccountId, IReadOnlyList<SpecialOfferItemResponse> Items,
    IReadOnlyList<SpecialOfferGiftResponse> Gifts, IReadOnlyList<ConditionalDiscountResponse> ConditionalDiscounts,
    IReadOnlyList<OfferBudgetResponse> Budgets, DateTime? LastUsedOn, IReadOnlyList<Guid> UsedBillTypeIds);

// ── التقارير ──────────────────────────────────────────────────────────────────

/// <summary>ما أعطاه عرض في فاتورة.</summary>
/// <param name="Count">كم مرة تحقق العرض. للعقد 1، وللميزانية عدد الأقلام.</param>
/// <param name="Discount">بالعملة الأساسية.</param>
/// <param name="GiftQuantity">بالوحدة الأولى.</param>
public sealed record OfferUsageRow(
    Guid OfferId, string OfferCode, string OfferName, SpecialOfferKind Kind, Guid BillId, int BillNumber, DateTime Date, Guid BillTypeId,
    Guid CustomerId, string CustomerName, decimal BillTotal, int Count, decimal Discount, decimal GiftQuantity);

public sealed record OfferTotalRow(
    Guid OfferId, string OfferCode, string OfferName, SpecialOfferKind Kind, int BillCount, int Count, decimal Discount, decimal GiftQuantity);
