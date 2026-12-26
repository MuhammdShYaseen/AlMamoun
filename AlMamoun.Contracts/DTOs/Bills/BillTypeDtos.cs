namespace AlMamoun.Contracts.DTOs.Bills;

/// <summary>في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
public sealed record BillTypeRequest
{
    /// <summary>للإضافة فقط: يحدد الاتجاه والأعمدة والألوان، وهل تؤثر الفاتورة في الكلفة والربح وآخر سعر.</summary>
    public BillKind Kind { get; init; } = BillKind.Sale;

    // ── الاسم والقائمة ────────────────────────────────────────────────────
    public string? Name { get; init; }
    public string? LatinName { get; init; }
    /// <summary>يظهر قبل رقم الفاتورة في القيود والتقارير.</summary>
    public string? Abbreviation { get; init; }
    public string? LatinAbbreviation { get; init; }
    /// <summary>ترتيب النمط في القائمة. ثابت في أنماط النظام.</summary>
    public int? SortNumber { get; init; }
    /// <summary>بين فواتير اليوم الواحد: الأكبر يُعدّ الأحدث عند تحديد آخر سعر.</summary>
    public int? PostingPriority { get; init; }
    /// <summary>اسم القائمة الفرعية التي تجمع عدة أنماط.</summary>
    public string? MenuName { get; init; }
    public string? MenuLatinName { get; init; }
    public int? Color1 { get; init; }
    public int? Color2 { get; init; }

    // ── القيم الافتراضية ──────────────────────────────────────────────────
    public Guid? StoreId { get; init; }
    public Guid? CostCenterId { get; init; }
    public Guid? CurrencyId { get; init; }
    public Guid? BranchId { get; init; }
    /// <summary>السعر الذي يؤخذ للقلم إذا لم يُرسل سعره.</summary>
    public EntryPriceSource? DefaultPrice { get; init; }
    /// <summary>السعر الذي تُقيّم به كلفة المواد في قيد الجرد المستمر.</summary>
    public EntryPriceSource? CostPrice { get; init; }
    /// <summary>السعر الذي تُقيّم به الهدايا في القيد. None لا يولّد لها قيداً.</summary>
    public EntryPriceSource? BonusPrice { get; init; }

    // ── الحسابات ──────────────────────────────────────────────────────────
    /// <summary>المبيعات أو المشتريات</summary>
    public Guid? MaterialAccountId { get; init; }
    /// <summary>الصندوق</summary>
    public Guid? CashAccountId { get; init; }
    public Guid? DiscountAccountId { get; init; }
    public Guid? ExtraAccountId { get; init; }
    public Guid? VatAccountId { get; init; }
    /// <summary>يلزم في الجرد المستمر.</summary>
    public Guid? CostAccountId { get; init; }
    /// <summary>يلزم في الجرد المستمر.</summary>
    public Guid? StockAccountId { get; init; }
    public Guid? BonusAccountId { get; init; }
    public Guid? BonusContraAccountId { get; init; }

    /// <summary>لنمط المبيعات: نمط المرتجع الذي يُولّد من فواتيره. Guid.Empty يلغي الربط.</summary>
    public Guid? ReturnTypeId { get; init; }

    // ── الأثر على الأسعار والكلفة والأرباح ────────────────────────────────
    /// <summary>يغيّر السعر الوسطي للمادة.</summary>
    public bool? AffectsCostPrice { get; init; }
    public bool? AffectsLastPrice { get; init; }
    public bool? AffectsCustomerPrice { get; init; }
    public bool? AffectsProfit { get; init; }
    public bool? DiscountAffectsCost { get; init; }
    public bool? ExtraAffectsCost { get; init; }
    public bool? VatAffectsCost { get; init; }
    public bool? DiscountAffectsProfit { get; init; }
    public bool? ExtraAffectsProfit { get; init; }
    public bool? VatAffectsProfit { get; init; }
    /// <summary>الهدايا تُحسب مبيعات بسعر البيع، ثم تُحمّل على حساب الهدايا.</summary>
    public bool? ConsideredGiftsOfSales { get; init; }

    // ── الضريبة ───────────────────────────────────────────────────────────
    public VatSystem? VatSystem { get; init; }
    /// <summary>تُحسب الضريبة على القيمة قبل الحسم.</summary>
    public bool? TaxBeforeDiscount { get; init; }
    /// <summary>تُحسب الضريبة على القيمة قبل الإضافة.</summary>
    public bool? TaxBeforeExtra { get; init; }
    /// <summary>في نظام TTC: فرق الضريبة الناتج عن الحسم يبقى في حساب المبيعات.</summary>
    public bool? IncludeTaxDifferenceOnSales { get; init; }
    /// <summary>يطبّق ضرائب المبيعات المحددة في SalesTaxes.</summary>
    public bool? UseSalesTax { get; init; }
    public bool? ApplySalesTaxOnGifts { get; init; }

    // ── الترحيل والقيد ────────────────────────────────────────────────────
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
    /// <summary>يكتب اسم المادة على سطر الزبون بدل بيان الفاتورة.</summary>
    public bool? ItemNotesOnCustomerLine { get; init; }
    public bool? ExtraToCash { get; init; }
    /// <summary>جرد مستمر: يولّد قيد الكلفة والمخزون مع كل فاتورة.</summary>
    public bool? ContinuousInventory { get; init; }
    /// <summary>هل يُكتب مركز الكلفة على أسطر المواد؟</summary>
    public bool? CostToItems { get; init; }
    /// <summary>هل يُكتب مركز الكلفة على سطر الزبون؟</summary>
    public bool? CostToCustomer { get; init; }

    // ── شروط الإدخال ──────────────────────────────────────────────────────
    /// <summary>لا تُقبل فاتورة بلا مركز كلفة في رأسها أو في كل أقلامها.</summary>
    public bool? RequiresCostCenter { get; init; }
    /// <summary>للفاتورة شروط دفع وتاريخ استحقاق، ويظهر استحقاقها في التنبيهات.</summary>
    public bool? HasPaymentTerms { get; init; }

    // ── خيارات شاشة الفاتورة: تُحفظ هنا وتنفذها الواجهة ───────────────────
    /// <summary>يطلب من المستخدم اختيار طريقة الدفع.</summary>
    public bool? RequiresPaymentMethod { get; init; }
    public bool? RequiresDate { get; init; }
    public bool? RequiresCustomer { get; init; }
    public bool? IsCashBill { get; init; }
    public bool? HasFixedDefaults { get; init; }
    public bool? NoExpiredDate { get; init; }
    public bool? UsesStopDate { get; init; }
    public DateTime? StopDate { get; init; }
    public bool? UsesStopDays { get; init; }
    public int? StopDaysCount { get; init; }
    public int? PurchaseMaxLimit { get; init; }
    /// <summary>نسبة حسم الفاتورة تُحسب من مجموعها قبل حسم الأقلام.</summary>
    public bool? TotalDiscountIgnoresItemDiscounts { get; init; }
    /// <summary>نسبة إضافة الفاتورة تُحسب من مجموعها قبل إضافة الأقلام.</summary>
    public bool? TotalExtraIgnoresItemExtras { get; init; }
    public bool? RepeatsNotes { get; init; }
    public bool? ShowsItemsCount { get; init; }
    /// <summary>الإدخال بقارئ الباركود.</summary>
    public bool? IsBarcodeBill { get; init; }
    public bool? IsPosBill { get; init; }
    public bool? PrintsReceipt { get; init; }
    public bool? HidesCostCenter { get; init; }
    public bool? HidesClass { get; init; }
    public bool? HidesVendor { get; init; }
    public bool? HidesSalesman { get; init; }

    /// <summary>أعمدة جدول المواد الظاهرة، بترتيب ظهورها. يلزم اسم المادة أو رمزها.</summary>
    public IReadOnlyList<BillColumn>? Columns { get; init; }
    /// <summary>ضرائب المبيعات. القائمة المرسلة تحل محل القائمة السابقة كلها.</summary>
    public IReadOnlyList<BillTypeSalesTaxItem>? SalesTaxes { get; init; }
    /// <summary>نسب توزيع خاصة بالنمط، إذا كان حساب المواد فيه توزيعياً ويسمح بتغيير نسبه.</summary>
    public IReadOnlyList<DocumentDistribution>? Distributions { get; init; }
    /// <summary>الحقول الإضافية التي تظهر في مستندات النمط. القائمة المرسلة تحل محل السابقة كلها.</summary>
    public IReadOnlyList<Guid>? CustomFieldIds { get; init; }
}

public sealed record BillTypeSalesTaxItem
{
    public required string Name { get; init; }
    /// <summary>true نسبة مئوية من قيمة القلم، و false مبلغ ثابت على الفاتورة.</summary>
    public bool IsPercent { get; init; } = true;
    public required decimal Value { get; init; }
    public required Guid AccountId { get; init; }
    /// <summary>ضريبة يقتطعها الزبون من قيمة الفاتورة بدل أن تضاف عليه.</summary>
    public bool IsWithheld { get; init; }
}

public sealed record BillTypeResponse(
    Guid Id, string Name, string LatinName, string Abbreviation, BillTypeGroup Group, BillKind Kind, int SortNumber, string MenuName,
    string MenuLatinName, int Color1, int Color2, bool IsInput, VatSystem VatSystem, Guid StoreId, Guid MaterialAccountId, Guid CashAccountId,
    bool ContinuousInventory, bool AutoPost, bool AutoEntry, bool AutoEntryPost, bool NoPost, bool NoEntry);

/// <summary>بطاقة النمط كاملة.</summary>
public sealed record BillTypeDetails
{
    public required Guid Id { get; init; }
    public required BillTypeGroup Group { get; init; }
    public required BillKind Kind { get; init; }
    public required bool IsInput { get; init; }

    // ── الاسم والقائمة ────────────────────────────────────────────────────
    public required string Name { get; init; }
    public required string LatinName { get; init; }
    /// <summary>يظهر قبل رقم الفاتورة في القيود والتقارير.</summary>
    public required string Abbreviation { get; init; }
    public required string LatinAbbreviation { get; init; }
    /// <summary>ترتيب النمط في القائمة. ثابت في أنماط النظام.</summary>
    public required int SortNumber { get; init; }
    /// <summary>بين فواتير اليوم الواحد: الأكبر يُعدّ الأحدث عند تحديد آخر سعر.</summary>
    public required int PostingPriority { get; init; }
    /// <summary>اسم القائمة الفرعية التي تجمع عدة أنماط.</summary>
    public required string MenuName { get; init; }
    public required string MenuLatinName { get; init; }
    public required int Color1 { get; init; }
    public required int Color2 { get; init; }

    // ── القيم الافتراضية ──────────────────────────────────────────────────
    public required Guid StoreId { get; init; }
    public required Guid CostCenterId { get; init; }
    public required Guid CurrencyId { get; init; }
    public required Guid BranchId { get; init; }
    /// <summary>السعر الذي يؤخذ للقلم إذا لم يُرسل سعره.</summary>
    public required EntryPriceSource DefaultPrice { get; init; }
    /// <summary>السعر الذي تُقيّم به كلفة المواد في قيد الجرد المستمر.</summary>
    public required EntryPriceSource CostPrice { get; init; }
    /// <summary>السعر الذي تُقيّم به الهدايا في القيد. None لا يولّد لها قيداً.</summary>
    public required EntryPriceSource BonusPrice { get; init; }

    // ── الحسابات ──────────────────────────────────────────────────────────
    /// <summary>المبيعات أو المشتريات</summary>
    public required Guid MaterialAccountId { get; init; }
    /// <summary>الصندوق</summary>
    public required Guid CashAccountId { get; init; }
    public required Guid DiscountAccountId { get; init; }
    public required Guid ExtraAccountId { get; init; }
    public required Guid VatAccountId { get; init; }
    /// <summary>يلزم في الجرد المستمر.</summary>
    public required Guid CostAccountId { get; init; }
    /// <summary>يلزم في الجرد المستمر.</summary>
    public required Guid StockAccountId { get; init; }
    public required Guid BonusAccountId { get; init; }
    public required Guid BonusContraAccountId { get; init; }

    // ── الأثر على الأسعار والكلفة والأرباح ────────────────────────────────
    /// <summary>يغيّر السعر الوسطي للمادة.</summary>
    public required bool AffectsCostPrice { get; init; }
    public required bool AffectsLastPrice { get; init; }
    public required bool AffectsCustomerPrice { get; init; }
    public required bool AffectsProfit { get; init; }
    public required bool DiscountAffectsCost { get; init; }
    public required bool ExtraAffectsCost { get; init; }
    public required bool VatAffectsCost { get; init; }
    public required bool DiscountAffectsProfit { get; init; }
    public required bool ExtraAffectsProfit { get; init; }
    public required bool VatAffectsProfit { get; init; }
    /// <summary>الهدايا تُحسب مبيعات بسعر البيع، ثم تُحمّل على حساب الهدايا.</summary>
    public required bool ConsideredGiftsOfSales { get; init; }

    // ── الضريبة ───────────────────────────────────────────────────────────
    public required VatSystem VatSystem { get; init; }
    /// <summary>تُحسب الضريبة على القيمة قبل الحسم.</summary>
    public required bool TaxBeforeDiscount { get; init; }
    /// <summary>تُحسب الضريبة على القيمة قبل الإضافة.</summary>
    public required bool TaxBeforeExtra { get; init; }
    /// <summary>في نظام TTC: فرق الضريبة الناتج عن الحسم يبقى في حساب المبيعات.</summary>
    public required bool IncludeTaxDifferenceOnSales { get; init; }
    /// <summary>يطبّق ضرائب المبيعات المحددة في SalesTaxes.</summary>
    public required bool UseSalesTax { get; init; }
    public required bool ApplySalesTaxOnGifts { get; init; }

    // ── الترحيل والقيد ────────────────────────────────────────────────────
    /// <summary>هل تُرحّل الفاتورة إلى المستودعات عند حفظها؟</summary>
    public required bool AutoPost { get; init; }
    /// <summary>هل يُولّد قيدها عند حفظها؟</summary>
    public required bool AutoEntry { get; init; }
    /// <summary>هل يُرحّل قيدها عند توليده؟</summary>
    public required bool AutoEntryPost { get; init; }
    /// <summary>لا ترحّل إلى المستودعات أبداً، مثل عرض السعر.</summary>
    public required bool NoPost { get; init; }
    /// <summary>لا تولّد قيداً أبداً.</summary>
    public required bool NoEntry { get; init; }
    /// <summary>قيد مختصر: سطر واحد لكل حساب.</summary>
    public required bool ShortEntry { get; init; }
    /// <summary>يكتب اسم المادة على سطر الزبون بدل بيان الفاتورة.</summary>
    public required bool ItemNotesOnCustomerLine { get; init; }
    public required bool ExtraToCash { get; init; }
    /// <summary>جرد مستمر: يولّد قيد الكلفة والمخزون مع كل فاتورة.</summary>
    public required bool ContinuousInventory { get; init; }
    /// <summary>هل يُكتب مركز الكلفة على أسطر المواد؟</summary>
    public required bool CostToItems { get; init; }
    /// <summary>هل يُكتب مركز الكلفة على سطر الزبون؟</summary>
    public required bool CostToCustomer { get; init; }

    // ── شروط الإدخال ──────────────────────────────────────────────────────
    /// <summary>لا تُقبل فاتورة بلا مركز كلفة في رأسها أو في كل أقلامها.</summary>
    public required bool RequiresCostCenter { get; init; }
    /// <summary>للفاتورة شروط دفع وتاريخ استحقاق، ويظهر استحقاقها في التنبيهات.</summary>
    public required bool HasPaymentTerms { get; init; }

    // ── خيارات شاشة الفاتورة: تُحفظ هنا وتنفذها الواجهة ───────────────────
    /// <summary>يطلب من المستخدم اختيار طريقة الدفع.</summary>
    public required bool RequiresPaymentMethod { get; init; }
    public required bool RequiresDate { get; init; }
    public required bool RequiresCustomer { get; init; }
    public required bool IsCashBill { get; init; }
    public required bool HasFixedDefaults { get; init; }
    public required bool NoExpiredDate { get; init; }
    public required bool UsesStopDate { get; init; }
    public required DateTime StopDate { get; init; }
    public required bool UsesStopDays { get; init; }
    public required int StopDaysCount { get; init; }
    public required int PurchaseMaxLimit { get; init; }
    /// <summary>نسبة حسم الفاتورة تُحسب من مجموعها قبل حسم الأقلام.</summary>
    public required bool TotalDiscountIgnoresItemDiscounts { get; init; }
    /// <summary>نسبة إضافة الفاتورة تُحسب من مجموعها قبل إضافة الأقلام.</summary>
    public required bool TotalExtraIgnoresItemExtras { get; init; }
    public required bool RepeatsNotes { get; init; }
    public required bool ShowsItemsCount { get; init; }
    /// <summary>الإدخال بقارئ الباركود.</summary>
    public required bool IsBarcodeBill { get; init; }
    public required bool IsPosBill { get; init; }
    public required bool PrintsReceipt { get; init; }
    public required bool HidesCostCenter { get; init; }
    public required bool HidesClass { get; init; }
    public required bool HidesVendor { get; init; }
    public required bool HidesSalesman { get; init; }

    public required IReadOnlyList<BillColumn> Columns { get; init; }
    public required IReadOnlyList<BillTypeSalesTaxItem> SalesTaxes { get; init; }
    public required IReadOnlyList<DocumentDistribution> Distributions { get; init; }
    /// <summary>الحقول الإضافية التي تظهر في مستندات النمط، بترتيبها.</summary>
    public IReadOnlyList<Guid> CustomFieldIds { get; init; } = [];
    /// <summary>نمط المرتجع المرتبط بنمط المبيعات، أو Guid.Empty.</summary>
    public Guid ReturnTypeId { get; init; }
}
