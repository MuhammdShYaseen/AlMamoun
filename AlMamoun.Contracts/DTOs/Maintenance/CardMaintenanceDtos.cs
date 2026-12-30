namespace AlMamoun.Contracts.DTOs.Maintenance;

/// <summary>إعادة ترميز ما تحت حساب: رمز كل حساب هو رمز أبيه وبعده ترتيبه. رمز الحساب نفسه لا يتغير.</summary>
public sealed record AccountCodesRequest
{
    public required Guid AccountId { get; init; }
}

/// <summary>إعادة ترميز مواد مجموعة: رمز المادة هو رمز مجموعتها وبعده ترتيبها.</summary>
public sealed record MaterialCodesRequest
{
    public required Guid GroupId { get; init; }
    /// <summary>بداية الرموز بدل رمز المجموعة.</summary>
    public string? Prefix { get; init; }
    /// <summary>أقل عدد لأرقام الترتيب، ويُكمل بأصفار.</summary>
    public int MinDigits { get; init; }
    /// <summary>الترتيب حسب الاسم، وإلا فحسب رقم البطاقة.</summary>
    public bool OrdersByName { get; init; }
    /// <summary>المجموعات الفرعية وموادها أيضاً. تأتي المجموعات في الترتيب بعد المواد.</summary>
    public bool IncludesSubgroups { get; init; } = true;
}

/// <param name="IsGroup">مجموعة مواد لا مادة.</param>
/// <param name="NewCode">تُضاف إليه * إذا كان مستعملاً في بطاقة أخرى.</param>
public sealed record CodeChange(Guid Id, bool IsGroup, string Name, string OldCode, string NewCode);

public record UnusedCardsFilter
{
    public required IReadOnlyList<UnusedCardKind> Kinds { get; init; }
    /// <summary>ملف سنة سابقة مرتبط: البطاقة المستعملة فيه لا تُعدّ غير مستعملة. يلزم في ملف سنة جديدة لم تكثر حركاته بعد.</summary>
    public int? PreviousFileId { get; init; }
}

public sealed record UnusedCard(UnusedCardKind Kind, Guid Id, string Code, string Name);

/// <summary>اعرض القائمة أولاً. لا يمكن التراجع عن الحذف.</summary>
public sealed record DeleteUnusedCardsRequest : UnusedCardsFilter
{
    /// <summary>بطاقات محددة من القائمة. إذا لم تُرسل فكل ما في القائمة.</summary>
    public IReadOnlyList<Guid>? Ids { get; init; }
}

public sealed record KeptCard(UnusedCardKind Kind, Guid Id, string Code, string Name, string Reason);

/// <param name="Kept">بطاقات طُلب حذفها وبقيت، وسبب كل منها.</param>
public sealed record DeleteUnusedCardsResult(IReadOnlyList<UnusedCard> Deleted, IReadOnlyList<KeptCard> Kept);
