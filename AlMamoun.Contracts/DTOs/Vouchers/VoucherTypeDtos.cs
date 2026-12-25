namespace AlMamoun.Contracts.DTOs.Vouchers;

/// <summary>نمط السند. في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
public sealed record VoucherTypeRequest
{

    // ── الاسم والقائمة ────────────────────────────────────────────────────
    public string? Name { get; init; }
    public string? LatinName { get; init; }
    /// <summary>يظهر قبل رقم السند في التقارير.</summary>
    public string? Abbreviation { get; init; }
    public string? LatinAbbreviation { get; init; }
    /// <summary>ترتيب النمط في القائمة.</summary>
    public int? SortNumber { get; init; }
    /// <summary>تصنيف يجمع الأنماط المتشابهة. محفوظ كما في الأصل.</summary>
    public int? EntryGroup { get; init; }
    /// <summary>نوع السند. محفوظ كما في الأصل.</summary>
    public int? EntryType { get; init; }
    /// <summary>الكلمة التي تظهر فوق عمود المدين، مثل "منه".</summary>
    public string? DebitTerm { get; init; }
    /// <summary>الكلمة التي تظهر فوق عمود الدائن، مثل "له".</summary>
    public string? CreditTerm { get; init; }
    /// <summary>اسم القائمة الفرعية التي تجمع عدة أنماط.</summary>
    public string? MenuName { get; init; }
    public string? MenuLatinName { get; init; }
    public int? Color1 { get; init; }
    public int? Color2 { get; init; }

    // ── القيم الافتراضية ──────────────────────────────────────────────────
    /// <summary>الحساب الرئيسي الافتراضي، مثل الصندوق في سند القبض.</summary>
    public Guid? DefaultAccountId { get; init; }
    public Guid? DefaultCurrencyId { get; init; }
    public Guid? DefaultBranchId { get; init; }

    // ── السلوك ────────────────────────────────────────────────────────────
    /// <summary>لكل سطر سطر مقابل على الحساب الرئيسي. وإلا سطر واحد بالمجموع.</summary>
    public bool? Detailed { get; init; }
    /// <summary>يُرحّل قيد السند عند حفظه.</summary>
    public bool? AutoPost { get; init; }
    /// <summary>يسمح باختيار حساب كلفة في أسطر السند.</summary>
    public bool? AcceptCostAccount { get; init; }
    /// <summary>لا يُقبل سطر بلا مركز كلفة.</summary>
    public bool? ForceCostCenter { get; init; }
    /// <summary>يُكتب مركز الكلفة على سطر الحساب الرئيسي أيضاً.</summary>
    public bool? CostForBothAccounts { get; init; }
    /// <summary>تُفصل الضريبة من المبلغ للحسابات التي لها ضريبة.</summary>
    public bool? UsesVat { get; init; }
    /// <summary>تظهر شبكة الحسم في شاشة السند.</summary>
    public bool? ShowDiscountGrid { get; init; }
    /// <summary>يعيد بيان السطر السابق تلقائياً.</summary>
    public bool? RepeatsNotes { get; init; }

    // ── التثبيت وشروط الإدخال: تُحفظ هنا وتنفذها الواجهة ──────────────────
    public bool? FixedAccount { get; init; }
    public bool? FixedCurrency { get; init; }
    public bool? FixedNumber { get; init; }
    public bool? FixedBranch { get; init; }
    public bool? FixedDate { get; init; }
    public bool? UsesStopDate { get; init; }
    public DateTime? StopDate { get; init; }

    /// <summary>أعمدة شاشة السند الظاهرة، بترتيب ظهورها. يلزم اسم الحساب.</summary>
    public IReadOnlyList<EntryColumn>? Columns { get; init; }
    /// <summary>الحقول الإضافية التي تظهر في مستندات النمط. القائمة المرسلة تحل محل السابقة كلها.</summary>
    public IReadOnlyList<Guid>? CustomFieldIds { get; init; }
}

public sealed record VoucherTypeResponse(
    Guid Id, string Name, string LatinName, string Abbreviation, int SortNumber, Guid DefaultAccountId, bool Detailed, bool AutoPost,
    bool ForceCostCenter, bool UsesVat);

/// <summary>بطاقة نمط السند كاملة.</summary>
public sealed record VoucherTypeDetails
{
    public required Guid Id { get; init; }

    // ── الاسم والقائمة ────────────────────────────────────────────────────
    public required string Name { get; init; }
    public required string LatinName { get; init; }
    /// <summary>يظهر قبل رقم السند في التقارير.</summary>
    public required string Abbreviation { get; init; }
    public required string LatinAbbreviation { get; init; }
    /// <summary>ترتيب النمط في القائمة.</summary>
    public required int SortNumber { get; init; }
    /// <summary>تصنيف يجمع الأنماط المتشابهة. محفوظ كما في الأصل.</summary>
    public required int EntryGroup { get; init; }
    /// <summary>نوع السند. محفوظ كما في الأصل.</summary>
    public required int EntryType { get; init; }
    /// <summary>الكلمة التي تظهر فوق عمود المدين، مثل "منه".</summary>
    public required string DebitTerm { get; init; }
    /// <summary>الكلمة التي تظهر فوق عمود الدائن، مثل "له".</summary>
    public required string CreditTerm { get; init; }
    /// <summary>اسم القائمة الفرعية التي تجمع عدة أنماط.</summary>
    public required string MenuName { get; init; }
    public required string MenuLatinName { get; init; }
    public required int Color1 { get; init; }
    public required int Color2 { get; init; }

    // ── القيم الافتراضية ──────────────────────────────────────────────────
    /// <summary>الحساب الرئيسي الافتراضي، مثل الصندوق في سند القبض.</summary>
    public required Guid DefaultAccountId { get; init; }
    public required Guid DefaultCurrencyId { get; init; }
    public required Guid DefaultBranchId { get; init; }

    // ── السلوك ────────────────────────────────────────────────────────────
    /// <summary>لكل سطر سطر مقابل على الحساب الرئيسي. وإلا سطر واحد بالمجموع.</summary>
    public required bool Detailed { get; init; }
    /// <summary>يُرحّل قيد السند عند حفظه.</summary>
    public required bool AutoPost { get; init; }
    /// <summary>يسمح باختيار حساب كلفة في أسطر السند.</summary>
    public required bool AcceptCostAccount { get; init; }
    /// <summary>لا يُقبل سطر بلا مركز كلفة.</summary>
    public required bool ForceCostCenter { get; init; }
    /// <summary>يُكتب مركز الكلفة على سطر الحساب الرئيسي أيضاً.</summary>
    public required bool CostForBothAccounts { get; init; }
    /// <summary>تُفصل الضريبة من المبلغ للحسابات التي لها ضريبة.</summary>
    public required bool UsesVat { get; init; }
    /// <summary>تظهر شبكة الحسم في شاشة السند.</summary>
    public required bool ShowDiscountGrid { get; init; }
    /// <summary>يعيد بيان السطر السابق تلقائياً.</summary>
    public required bool RepeatsNotes { get; init; }

    // ── التثبيت وشروط الإدخال: تُحفظ هنا وتنفذها الواجهة ──────────────────
    public required bool FixedAccount { get; init; }
    public required bool FixedCurrency { get; init; }
    public required bool FixedNumber { get; init; }
    public required bool FixedBranch { get; init; }
    public required bool FixedDate { get; init; }
    public required bool UsesStopDate { get; init; }
    public required DateTime StopDate { get; init; }

    public required IReadOnlyList<EntryColumn> Columns { get; init; }
    /// <summary>الحقول الإضافية التي تظهر في مستندات النمط، بترتيبها.</summary>
    public IReadOnlyList<Guid> CustomFieldIds { get; init; } = [];
}
