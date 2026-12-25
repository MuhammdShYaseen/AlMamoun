namespace AlMamoun.Contracts.DTOs.Branches;

/// <summary>في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
public sealed record DepartmentRequest
{
    public string? Code { get; init; }
    public string? Name { get; init; }
    public string? LatinName { get; init; }
    /// <summary>للإضافة فقط. لتغيير الأب بعدها استخدم النقل.</summary>
    public Guid? ParentId { get; init; }
    /// <summary>فرع القسم. إذا لم يُرسل عند الإضافة وكانت الفروع تعمل، يأخذ الفرع الافتراضي.</summary>
    public Guid? BranchId { get; init; }
    /// <summary>رقم طابعة طلبات القسم في نقاط البيع. ‎-1 يعني بلا طابعة، وهو الافتراضي.</summary>
    public int? PrinterId { get; init; }
    public string? Notes { get; init; }
    /// <summary>مجموعات مواد القسم. القائمة المرسلة تحل محل القائمة السابقة كلها.</summary>
    public IReadOnlyList<Guid>? MaterialGroupIds { get; init; }
    /// <summary>درجة السرية المطلوبة لرؤية القسم.</summary>
    public int? Security { get; init; }
}

public sealed record DepartmentResponse(
    Guid Id, int Number, string Code, string Name, string LatinName, Guid ParentId, Guid BranchId, int PrinterId, string Notes);

/// <summary>بطاقة القسم كاملة.</summary>
public sealed record DepartmentDetails(
    Guid Id, int Number, string Code, string Name, string LatinName, Guid ParentId, Guid BranchId, int PrinterId, string Notes, int Security,
    IReadOnlyList<DepartmentGroupResponse> MaterialGroups);

public sealed record DepartmentGroupResponse(Guid Id, string Code, string Name);
