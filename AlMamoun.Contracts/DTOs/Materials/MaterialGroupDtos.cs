namespace AlMamoun.Contracts.DTOs.Materials;

/// <summary>في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
public sealed record MaterialGroupRequest
{
    public string? Code { get; init; }
    public string? Name { get; init; }
    public string? LatinName { get; init; }
    /// <summary>للإضافة فقط. لتغيير الأب بعدها استخدم النقل.</summary>
    public Guid? ParentId { get; init; }
    public decimal? VatRatio { get; init; }
    public string? Notes { get; init; }
    public MaterialGroupKind? Kind { get; init; }
    /// <summary>مواد المجموعة التجميعية. القائمة المرسلة تحل محل القائمة السابقة كلها.</summary>
    public IReadOnlyList<Guid>? MaterialIds { get; init; }
    /// <summary>درجة السرية المطلوبة لرؤية المجموعة.</summary>
    public int? Security { get; init; }
    /// <summary>حسابات مواد المجموعة لكل نمط فاتورة. القائمة المرسلة تحل محل السابقة كلها.</summary>
    public IReadOnlyList<BillTypeAccounts>? Accounts { get; init; }
}

public sealed record MaterialGroupResponse(
    Guid Id, string Code, string Name, string LatinName, Guid ParentId, MaterialGroupKind Kind, decimal VatRatio);

/// <summary>بطاقة المجموعة كاملة.</summary>
public sealed record MaterialGroupDetails(
    Guid Id, int Number, string Code, string Name, string LatinName, Guid ParentId, MaterialGroupKind Kind, decimal VatRatio, string Notes,
    int Security, IReadOnlyList<MaterialMatch> Materials, IReadOnlyList<BillTypeAccounts> Accounts);
