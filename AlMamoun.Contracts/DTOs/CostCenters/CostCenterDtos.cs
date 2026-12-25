namespace AlMamoun.Contracts.DTOs.CostCenters;

/// <summary>في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
public sealed record CostCenterRequest
{
    public string? Code { get; init; }
    public string? Name { get; init; }
    public string? LatinName { get; init; }
    public string? Notes { get; init; }
    /// <summary>درجة السرية المطلوبة لرؤية المركز.</summary>
    public int? Security { get; init; }
    /// <summary>للإضافة فقط. لتغيير الأب بعدها استخدم النقل.</summary>
    public Guid? ParentId { get; init; }
    public CostCenterType? Type { get; init; }
    /// <summary>فروع المركز التجميعي أو التوزيعي. القائمة المرسلة تحل محل القائمة السابقة كلها.</summary>
    public IReadOnlyList<CompositeItemRequest>? Items { get; init; }
    /// <summary>هل يُسمح بتغيير نسب المركز التوزيعي داخل المستند؟</summary>
    public bool? IsChangeableRatio { get; init; }
    /// <summary>قيم الحقول الإضافية. في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    public IReadOnlyList<CustomFieldInput>? CustomFields { get; init; }
}

public sealed record CostCenterResponse(
    Guid Id, string Code, string Name, string LatinName, Guid ParentId, CostCenterType Type, decimal Debit, decimal Credit)
{
    public decimal Balance => Debit - Credit;
}

/// <summary>بطاقة المركز كاملة.</summary>
public sealed record CostCenterDetails(
    Guid Id, int Number, string Code, string Name, string LatinName, string Notes, int Security, Guid ParentId, CostCenterType Type,
    IReadOnlyList<CompositeItemResponse> Items, bool IsChangeableRatio, decimal Debit, decimal Credit,
    IReadOnlyList<CustomFieldValueResponse> CustomFields)
{
    public decimal Balance => Debit - Credit;
}
