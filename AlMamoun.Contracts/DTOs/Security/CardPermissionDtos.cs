namespace AlMamoun.Contracts.DTOs.Security;

/// <param name="ParentId">الأب، أو مجموعة المادة.</param>
/// <param name="IsAllowed">هل تظهر البطاقة للمستخدم؟ درجته وفروعه تُفحص فوق ذلك.</param>
public sealed record CardPermissionResponse(Guid Id, Guid ParentId, string Code, string Name, bool IsAllowed);

public sealed record CardPermissionsRequest
{
    /// <summary>الحسابات أو مراكز الكلفة أو المواد أو المجموعات أو المستودعات.</summary>
    public BranchCardKind Kind { get; init; }
    public IReadOnlyList<Guid> Allowed { get; init; } = [];
    public IReadOnlyList<Guid> Hidden { get; init; } = [];
    /// <summary>يشمل كل ما تحت البطاقات المرسلة، ومواد المجموعات. ما أُرسل بنفسه يغلب.</summary>
    public bool WithChildren { get; init; }
}
