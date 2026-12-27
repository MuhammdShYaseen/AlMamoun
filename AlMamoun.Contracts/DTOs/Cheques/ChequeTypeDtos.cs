namespace AlMamoun.Contracts.DTOs.Cheques;

/// <summary>نمط الأوراق المالية. في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
public sealed record ChequeTypeRequest
{
    // ── الاسم والقائمة ────────────────────────────────────────────────────
    public string? Name { get; init; }
    public string? LatinName { get; init; }
    /// <summary>يظهر قبل رقم الورقة في التقارير.</summary>
    public string? Abbreviation { get; init; }
    public string? LatinAbbreviation { get; init; }
    /// <summary>ترتيب النمط في القائمة.</summary>
    public int? SortNumber { get; init; }
    /// <summary>تصنيف يجمع الأنماط المتشابهة. محفوظ كما في الأصل.</summary>
    public int? NoteGroup { get; init; }
    /// <summary>نوع الورقة. محفوظ كما في الأصل.</summary>
    public int? NoteType { get; init; }
    /// <summary>اسم القائمة الفرعية التي تجمع عدة أنماط.</summary>
    public string? MenuName { get; init; }
    public string? MenuLatinName { get; init; }
    /// <summary>محفوظ كما في الأصل، ولا يمنع استعمال النمط.</summary>
    public bool? IsActive { get; init; }

    // ── العمليات المسموحة ─────────────────────────────────────────────────
    /// <summary>يستعمل لأوراق القبض.</summary>
    public bool? IsReceivable { get; init; }
    /// <summary>يستعمل لأوراق الدفع.</summary>
    public bool? IsPayable { get; init; }
    /// <summary>يسمح بالقبض أو الدفع المباشر، كاملاً أو على دفعات.</summary>
    public bool? CanSettle { get; init; }
    /// <summary>يسمح بالإرسال إلى البنك للتحصيل.</summary>
    public bool? CanCollect { get; init; }
    /// <summary>يسمح بالتظهير إلى حساب آخر.</summary>
    public bool? CanEndorse { get; init; }
    /// <summary>يسمح بالخصم لدى البنك.</summary>
    public bool? CanDiscount { get; init; }
    /// <summary>محفوظ كما في الأصل. إعادة الورقة إلى صاحبها مسموحة دائماً.</summary>
    public bool? CanReturn { get; init; }
    /// <summary>أوراقه منتهية عند إدخالها: تبدأ مقبوضة أو مدفوعة، ولا عمليات عليها.</summary>
    public bool? CanFinish { get; init; }
    /// <summary>تُنقل أوراقه المفتوحة إلى ملف السنة الجديدة.</summary>
    public bool? CarriesToNextYear { get; init; }

    // ── القيود ────────────────────────────────────────────────────────────
    /// <summary>هل تولّد العمليات قيوداً؟ إرساله يغيّر معه خيارات قيد كل عملية، إلا ما أُرسل منها.</summary>
    public bool? GeneratesEntries { get; init; }
    /// <summary>يُولَّد قيد الورقة عند إدخالها. وإلا يولّده المستخدم لاحقاً.</summary>
    public bool? AutoEntry { get; init; }
    /// <summary>تُرحّل القيود عند توليدها.</summary>
    public bool? AutoPost { get; init; }
    /// <summary>ورقة الدفع يولّد قيدها عند تسليمها لا عند إصدارها.</summary>
    public bool? GenerateEntryOnDelivery { get; init; }
    /// <summary>قيد القبض أو الدفع.</summary>
    public bool? GeneratesSettlementEntry { get; init; }
    /// <summary>قيود التحصيل.</summary>
    public bool? GeneratesCollectionEntry { get; init; }
    /// <summary>قيود التظهير.</summary>
    public bool? GeneratesEndorsementEntry { get; init; }
    /// <summary>قيود الخصم.</summary>
    public bool? GeneratesDiscountEntry { get; init; }
    /// <summary>قيد إعادة الورقة إلى صاحبها.</summary>
    public bool? GeneratesReturnEntry { get; init; }
    /// <summary>لا يُولَّد قيد الورقة إلا بطلب المستخدم.</summary>
    public bool? ManualEntry { get; init; }
    /// <summary>قيد القبض أو الدفع لا يولَّد مع العملية، بل بطلب المستخدم بعدها.</summary>
    public bool? ManualSettleEntry { get; init; }
    /// <summary>قيود التحصيل بطلب المستخدم.</summary>
    public bool? ManualCollectionEntry { get; init; }
    /// <summary>قيود التظهير بطلب المستخدم.</summary>
    public bool? ManualEndorsementEntry { get; init; }
    /// <summary>قيود الخصم بطلب المستخدم.</summary>
    public bool? ManualDiscountEntry { get; init; }

    // ── الحسابات الافتراضية ───────────────────────────────────────────────
    /// <summary>أوراق القبض</summary>
    public Guid? ReceivableAccountId { get; init; }
    /// <summary>أوراق الدفع</summary>
    public Guid? PayableAccountId { get; init; }
    /// <summary>البنك أو الصندوق الذي يقبض أو يدفع</summary>
    public Guid? CashAccountId { get; init; }
    /// <summary>أوراق برسم التحصيل</summary>
    public Guid? CollectionAccountId { get; init; }
    /// <summary>أوراق مظهّرة</summary>
    public Guid? EndorsementAccountId { get; init; }
    /// <summary>أوراق مرسلة للخصم</summary>
    public Guid? UnderDiscountAccountId { get; init; }
    /// <summary>أوراق مخصومة</summary>
    public Guid? DiscountAccountId { get; init; }
    /// <summary>عمولات البنك</summary>
    public Guid? CommissionAccountId { get; init; }
    /// <summary>مصاريف الأوراق</summary>
    public Guid? ChargeAccountId { get; init; }
    /// <summary>فروقات أسعار الصرف</summary>
    public Guid? ExchangeRatesAccountId { get; init; }

    // ── قيم الورقة الجديدة إذا لم تُرسل معها ──────────────────────────────
    /// <summary>مركز كلفة طرف الزبون أو المورد.</summary>
    public Guid? CostCenterId { get; init; }
    /// <summary>مركز كلفة طرف المحفظة.</summary>
    public Guid? PortfolioCostCenterId { get; init; }
    /// <summary>المصرف.</summary>
    public Guid? BankId { get; init; }
    /// <summary>نسبة التحصيل. محفوظة كما في الأصل.</summary>
    public decimal? CollectionRatio { get; init; }

    // ── شروط الإدخال ──────────────────────────────────────────────────────
    /// <summary>لا تُقبل ورقة بلا مركز كلفة.</summary>
    public bool? ForceCostCenter { get; init; }
    /// <summary>لا تُقبل ورقة بلا مصرف.</summary>
    public bool? ForceBank { get; init; }
    /// <summary>لا تُقبل محفظة ولا حساب بدل حسابات النمط.</summary>
    public bool? ForceDefaultAccounts { get; init; }

    // ── البيان والطباعة ───────────────────────────────────────────────────
    /// <summary>يُكتب بيان الورقة آلياً: صاحبها ورقمها واستحقاقها ومصرفها، وبعده ما كتبه المستخدم.</summary>
    public bool? AutoGenerateNote { get; init; }
    /// <summary>مثله لبيان طرف المحفظة.</summary>
    public bool? AutoGenerateContraNote { get; init; }
    /// <summary>للواجهة: يعيد بيان الورقة السابقة تلقائياً.</summary>
    public bool? RepeatsNotes { get; init; }
    /// <summary>للواجهة: طباعة الورقة بعد إضافتها.</summary>
    public bool? PrintAfterAdd { get; init; }
    /// <summary>للواجهة: طباعة الورقة بعد تحصيلها.</summary>
    public bool? PrintAfterCollect { get; init; }
}

/// <summary>بطاقة نمط الأوراق المالية كاملة.</summary>
public sealed record ChequeTypeDetails
{
    public required Guid Id { get; init; }

    // ── الاسم والقائمة ────────────────────────────────────────────────────
    public required string Name { get; init; }
    public required string LatinName { get; init; }
    /// <summary>يظهر قبل رقم الورقة في التقارير.</summary>
    public required string Abbreviation { get; init; }
    public required string LatinAbbreviation { get; init; }
    /// <summary>ترتيب النمط في القائمة.</summary>
    public required int SortNumber { get; init; }
    /// <summary>تصنيف يجمع الأنماط المتشابهة. محفوظ كما في الأصل.</summary>
    public required int NoteGroup { get; init; }
    /// <summary>نوع الورقة. محفوظ كما في الأصل.</summary>
    public required int NoteType { get; init; }
    /// <summary>اسم القائمة الفرعية التي تجمع عدة أنماط.</summary>
    public required string MenuName { get; init; }
    public required string MenuLatinName { get; init; }
    /// <summary>محفوظ كما في الأصل، ولا يمنع استعمال النمط.</summary>
    public required bool IsActive { get; init; }

    // ── العمليات المسموحة ─────────────────────────────────────────────────
    /// <summary>يستعمل لأوراق القبض.</summary>
    public required bool IsReceivable { get; init; }
    /// <summary>يستعمل لأوراق الدفع.</summary>
    public required bool IsPayable { get; init; }
    /// <summary>يسمح بالقبض أو الدفع المباشر، كاملاً أو على دفعات.</summary>
    public required bool CanSettle { get; init; }
    /// <summary>يسمح بالإرسال إلى البنك للتحصيل.</summary>
    public required bool CanCollect { get; init; }
    /// <summary>يسمح بالتظهير إلى حساب آخر.</summary>
    public required bool CanEndorse { get; init; }
    /// <summary>يسمح بالخصم لدى البنك.</summary>
    public required bool CanDiscount { get; init; }
    /// <summary>محفوظ كما في الأصل. إعادة الورقة إلى صاحبها مسموحة دائماً.</summary>
    public required bool CanReturn { get; init; }
    /// <summary>أوراقه منتهية عند إدخالها: تبدأ مقبوضة أو مدفوعة، ولا عمليات عليها.</summary>
    public required bool CanFinish { get; init; }
    /// <summary>تُنقل أوراقه المفتوحة إلى ملف السنة الجديدة.</summary>
    public required bool CarriesToNextYear { get; init; }

    // ── القيود ────────────────────────────────────────────────────────────
    /// <summary>هل تولّد العمليات قيوداً؟ إرساله يغيّر معه خيارات قيد كل عملية، إلا ما أُرسل منها.</summary>
    public required bool GeneratesEntries { get; init; }
    /// <summary>يُولَّد قيد الورقة عند إدخالها. وإلا يولّده المستخدم لاحقاً.</summary>
    public required bool AutoEntry { get; init; }
    /// <summary>تُرحّل القيود عند توليدها.</summary>
    public required bool AutoPost { get; init; }
    /// <summary>ورقة الدفع يولّد قيدها عند تسليمها لا عند إصدارها.</summary>
    public required bool GenerateEntryOnDelivery { get; init; }
    /// <summary>قيد القبض أو الدفع.</summary>
    public required bool GeneratesSettlementEntry { get; init; }
    /// <summary>قيود التحصيل.</summary>
    public required bool GeneratesCollectionEntry { get; init; }
    /// <summary>قيود التظهير.</summary>
    public required bool GeneratesEndorsementEntry { get; init; }
    /// <summary>قيود الخصم.</summary>
    public required bool GeneratesDiscountEntry { get; init; }
    /// <summary>قيد إعادة الورقة إلى صاحبها.</summary>
    public required bool GeneratesReturnEntry { get; init; }
    /// <summary>لا يُولَّد قيد الورقة إلا بطلب المستخدم.</summary>
    public required bool ManualEntry { get; init; }
    /// <summary>قيد القبض أو الدفع لا يولَّد مع العملية، بل بطلب المستخدم بعدها.</summary>
    public required bool ManualSettleEntry { get; init; }
    /// <summary>قيود التحصيل بطلب المستخدم.</summary>
    public required bool ManualCollectionEntry { get; init; }
    /// <summary>قيود التظهير بطلب المستخدم.</summary>
    public required bool ManualEndorsementEntry { get; init; }
    /// <summary>قيود الخصم بطلب المستخدم.</summary>
    public required bool ManualDiscountEntry { get; init; }

    // ── الحسابات الافتراضية ───────────────────────────────────────────────
    /// <summary>أوراق القبض</summary>
    public required Guid ReceivableAccountId { get; init; }
    /// <summary>أوراق الدفع</summary>
    public required Guid PayableAccountId { get; init; }
    /// <summary>البنك أو الصندوق الذي يقبض أو يدفع</summary>
    public required Guid CashAccountId { get; init; }
    /// <summary>أوراق برسم التحصيل</summary>
    public required Guid CollectionAccountId { get; init; }
    /// <summary>أوراق مظهّرة</summary>
    public required Guid EndorsementAccountId { get; init; }
    /// <summary>أوراق مرسلة للخصم</summary>
    public required Guid UnderDiscountAccountId { get; init; }
    /// <summary>أوراق مخصومة</summary>
    public required Guid DiscountAccountId { get; init; }
    /// <summary>عمولات البنك</summary>
    public required Guid CommissionAccountId { get; init; }
    /// <summary>مصاريف الأوراق</summary>
    public required Guid ChargeAccountId { get; init; }
    /// <summary>فروقات أسعار الصرف</summary>
    public required Guid ExchangeRatesAccountId { get; init; }

    // ── قيم الورقة الجديدة إذا لم تُرسل معها ──────────────────────────────
    /// <summary>مركز كلفة طرف الزبون أو المورد.</summary>
    public required Guid CostCenterId { get; init; }
    /// <summary>مركز كلفة طرف المحفظة.</summary>
    public required Guid PortfolioCostCenterId { get; init; }
    /// <summary>المصرف.</summary>
    public required Guid BankId { get; init; }
    /// <summary>نسبة التحصيل. محفوظة كما في الأصل.</summary>
    public required decimal CollectionRatio { get; init; }

    // ── شروط الإدخال ──────────────────────────────────────────────────────
    /// <summary>لا تُقبل ورقة بلا مركز كلفة.</summary>
    public required bool ForceCostCenter { get; init; }
    /// <summary>لا تُقبل ورقة بلا مصرف.</summary>
    public required bool ForceBank { get; init; }
    /// <summary>لا تُقبل محفظة ولا حساب بدل حسابات النمط.</summary>
    public required bool ForceDefaultAccounts { get; init; }

    // ── البيان والطباعة ───────────────────────────────────────────────────
    /// <summary>يُكتب بيان الورقة آلياً: صاحبها ورقمها واستحقاقها ومصرفها، وبعده ما كتبه المستخدم.</summary>
    public required bool AutoGenerateNote { get; init; }
    /// <summary>مثله لبيان طرف المحفظة.</summary>
    public required bool AutoGenerateContraNote { get; init; }
    /// <summary>للواجهة: يعيد بيان الورقة السابقة تلقائياً.</summary>
    public required bool RepeatsNotes { get; init; }
    /// <summary>للواجهة: طباعة الورقة بعد إضافتها.</summary>
    public required bool PrintAfterAdd { get; init; }
    /// <summary>للواجهة: طباعة الورقة بعد تحصيلها.</summary>
    public required bool PrintAfterCollect { get; init; }
}

public sealed record ChequeTypeResponse(
    Guid Id, string Name, string LatinName, bool IsReceivable, bool IsPayable, bool CanCollect, bool CanEndorse, bool CanDiscount, bool AutoPost);
