namespace AlMamoun.Contracts.DTOs.Accounts;

/// <summary>في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
public sealed record AccountRequest
{
    /// <summary>إذا لم يُرسل في الإضافة يأخذ الحساب الرمز التالي تحت أبيه.</summary>
    public string? Code { get; init; }
    public string? Name { get; init; }
    public string? LatinName { get; init; }
    public string? Notes { get; init; }
    /// <summary>درجة السرية المطلوبة لرؤية الحساب.</summary>
    public int? Security { get; init; }
    /// <summary>للإضافة فقط. لتغيير الأب بعدها استخدم النقل.</summary>
    public Guid? ParentId { get; init; }
    public AccountType? Type { get; init; }
    /// <summary>الحساب الختامي الذي يصب فيه. إذا لم يُرسل في الإضافة فهو الحساب الختامي للأب.</summary>
    public Guid? FinalAccountId { get; init; }
    public Guid? CurrencyId { get; init; }
    public decimal? CurrencyRate { get; init; }

    /// <summary>فروع الحساب التجميعي أو التوزيعي. القائمة المرسلة تحل محل القائمة السابقة كلها.</summary>
    public IReadOnlyList<CompositeItemRequest>? Items { get; init; }
    /// <summary>هل يُسمح بتغيير نسب الحساب التوزيعي داخل المستند؟</summary>
    public bool? IsChangeableRatio { get; init; }

    public BalanceLimitSide? BalanceLimitSide { get; init; }
    public decimal? BalanceLimit { get; init; }
    /// <summary>هل تُحسب الشيكات التي لم تُقبض ولم تُدفع ضمن سقف الرصيد؟</summary>
    public bool? ConsiderChecksInBudget { get; init; }

    /// <summary>هل يلزم مركز كلفة لكل سطر قيد على الحساب؟</summary>
    public bool? ForceCostCenter { get; init; }
    /// <summary>المركز الذي يوضع آلياً إذا كان إلزامياً ولم يُحدد في السطر.</summary>
    public Guid? CostCenterId { get; init; }

    public bool? IsUsingAddedValue { get; init; }
    public Guid? AddedValueAccountId { get; init; }
    /// <summary>نسبة ضريبة القيمة المضافة الافتراضية.</summary>
    public decimal? DefaultAddedValue { get; init; }
    public bool? IsDefaultAddedValueFixed { get; init; }

    /// <summary>
    /// للحساب الختامي: القائمة التي يمثلها (1 الدخل، 2 حقوق الملكية، 3 المركز المالي). ولغيره: رقم سطره فيها، من financial-statements/lines.
    /// إذا لم يُرسل في الإضافة يأخذ الحساب موقع أبيه وبنده.
    /// </summary>
    public int? IncomeType { get; init; }
    /// <summary>إذا لم يُرسل يتبع السطر.</summary>
    public CashFlowActivity? CashFlowActivity { get; init; }
    /// <summary>بند الحساب في القوائم المالية. Guid.Empty يزيله.</summary>
    public Guid? BalanceSheetSectionId { get; init; }
    /// <summary>هل يُنقل الحساب إلى أجهزة المندوبين؟</summary>
    public bool? IsSync { get; init; }
}

/// <summary>الحساب كما يظهر في القوائم. الأرصدة بالعملة الأساسية، ورصيد الأب يشمل أبناءه.</summary>
public sealed record AccountResponse(
    Guid Id, string Code, string Name, string LatinName, Guid ParentId, AccountType Type, Guid FinalAccountId,
    int ChildrenCount, decimal Debit, decimal Credit, string Notes)
{
    /// <summary>موجب للمدين وسالب للدائن.</summary>
    public decimal Balance => Debit - Credit;
}

/// <summary>حساب ضمن مجموعة، مع بعده عن الحساب المطلوب.</summary>
public sealed record AccountNode(int Level, AccountResponse Account);

/// <summary>بطاقة الحساب كاملة. معاني الحقول في AccountRequest.</summary>
public sealed record AccountDetails
{
    public required Guid Id { get; init; }
    public required int Number { get; init; }
    public required string Code { get; init; }
    public required string Name { get; init; }
    public required string LatinName { get; init; }
    public required string Notes { get; init; }
    public required int Security { get; init; }
    public required DateTime CreatedDate { get; init; }
    public required Guid ParentId { get; init; }
    public required AccountType Type { get; init; }
    public required Guid FinalAccountId { get; init; }
    public required Guid CurrencyId { get; init; }
    public required decimal CurrencyRate { get; init; }
    public required IReadOnlyList<CompositeItemResponse> Items { get; init; }
    public required bool IsChangeableRatio { get; init; }
    public required BalanceLimitSide BalanceLimitSide { get; init; }
    public required decimal BalanceLimit { get; init; }
    public required bool ConsiderChecksInBudget { get; init; }
    public required bool ForceCostCenter { get; init; }
    public required Guid CostCenterId { get; init; }
    public required bool IsUsingAddedValue { get; init; }
    public required Guid AddedValueAccountId { get; init; }
    public required decimal DefaultAddedValue { get; init; }
    public required bool IsDefaultAddedValueFixed { get; init; }
    public required int IncomeType { get; init; }
    public required CashFlowActivity CashFlowActivity { get; init; }
    public required Guid BalanceSheetSectionId { get; init; }
    public required bool IsSync { get; init; }
    public required int ChildrenCount { get; init; }
    public required decimal Debit { get; init; }
    public required decimal Credit { get; init; }
    public decimal Balance => Debit - Credit;
}
