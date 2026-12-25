namespace AlMamoun.Contracts.DTOs.Settings;

/// <summary>في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
public sealed record TypeGroupRequest
{
    public string? Code { get; init; }
    public string? Name { get; init; }
    public string? LatinName { get; init; }
    /// <summary>للإضافة فقط. لتغيير الأب بعدها استخدم النقل.</summary>
    public Guid? ParentId { get; init; }
    /// <summary>أنماط الفواتير والسندات والأوراق المالية في المجموعة. القائمة المرسلة تحل محل القائمة السابقة كلها.</summary>
    public IReadOnlyList<Guid>? TypeIds { get; init; }
    /// <summary>درجة السرية المطلوبة لرؤية المجموعة.</summary>
    public int? Security { get; init; }
}

/// <param name="Types">أنماط المجموعة نفسها، دون أنماط المجموعات التي تحتها.</param>
public sealed record TypeGroupResponse(
    Guid Id, int Number, string Code, string Name, string LatinName, Guid ParentId, TypeGroupKind Kind, int Security,
    IReadOnlyList<TypeGroupItemResponse> Types);

public sealed record TypeGroupItemResponse(Guid Id, TypeGroupItemKind Kind, string Name);
