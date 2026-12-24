namespace AlMamoun.Contracts.DTOs.Branches;

/// <summary>في التعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
public sealed record BranchRequest
{
    public string? Code { get; init; }
    public string? Name { get; init; }
    public string? LatinName { get; init; }
    /// <summary>للإضافة فقط. لتغيير الأب بعدها استخدم النقل.</summary>
    public Guid? ParentId { get; init; }
    public string? Phone1 { get; init; }
    public string? Phone2 { get; init; }
    public string? Address { get; init; }
    public string? Notes { get; init; }
    public string? Prefix { get; init; }
    /// <summary>درجة السرية المطلوبة لرؤية الفرع.</summary>
    public int? Security { get; init; }
}

/// <param name="IsMain">تحته فروع، فلا تُربط به مستندات ولا بطاقات.</param>
public sealed record BranchResponse(Guid Id, int Number, string Code, string Name, string LatinName, Guid ParentId, bool IsMain);

/// <summary>بطاقة الفرع كاملة.</summary>
public sealed record BranchDetails(
    Guid Id, int Number, string Code, string Name, string LatinName, Guid ParentId, bool IsMain,
    string Phone1, string Phone2, string Address, string Notes, string Prefix, int Security);

/// <summary>بطاقات تُربط بالفرع وبطاقات يُلغى ربطها. ما لم يُذكر يبقى كما هو.</summary>
public sealed record BranchCardsRequest
{
    public required BranchCardKind Kind { get; init; }
    public IReadOnlyList<Guid> Added { get; init; } = [];
    public IReadOnlyList<Guid> Removed { get; init; } = [];
}

/// <param name="ParentId">البطاقة الأم في الشجرة، وللمادة مجموعتها.</param>
public sealed record BranchCardResponse(Guid Id, Guid ParentId, string Code, string Name, bool IsLinked);
