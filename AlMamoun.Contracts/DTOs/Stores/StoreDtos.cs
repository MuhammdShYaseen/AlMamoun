namespace AlMamoun.Contracts.DTOs.Stores;

/// <summary>في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
public sealed record StoreRequest
{
    public string? Code { get; init; }
    public string? Name { get; init; }
    public string? LatinName { get; init; }
    /// <summary>للإضافة فقط. لتغيير الأب بعدها استخدم النقل.</summary>
    public Guid? ParentId { get; init; }
    public StoreKind? Kind { get; init; }
    /// <summary>المستودعات التي يجمعها المستودع التجميعي. القائمة المرسلة تحل محل القائمة السابقة كلها.</summary>
    public IReadOnlyList<Guid>? ItemIds { get; init; }
    public Guid? AccountId { get; init; }
    public string? Keeper { get; init; }
    public string? Address { get; init; }
    public string? Notes { get; init; }
    public decimal? StorageCapacity { get; init; }
    public bool? IsActive { get; init; }
    /// <summary>درجة السرية المطلوبة لرؤية المستودع.</summary>
    public int? Security { get; init; }
    /// <summary>قيم الحقول الإضافية. في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    public IReadOnlyList<CustomFieldInput>? CustomFields { get; init; }
}

public sealed record StoreResponse(
    Guid Id, string Code, string Name, string LatinName, Guid ParentId, StoreKind Kind, bool IsActive, string Keeper, string Address, string Notes);

/// <summary>بطاقة المستودع كاملة.</summary>
public sealed record StoreDetails(
    Guid Id, int Number, string Code, string Name, string LatinName, Guid ParentId, StoreKind Kind, IReadOnlyList<CompositeItemResponse> Items,
    Guid AccountId, string Keeper, string Address, string Notes, decimal StorageCapacity, bool IsActive, int Security,
    IReadOnlyList<CustomFieldValueResponse> CustomFields);
