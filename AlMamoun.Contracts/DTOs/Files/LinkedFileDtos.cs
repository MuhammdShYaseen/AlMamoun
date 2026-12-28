using System.ComponentModel.DataAnnotations;

namespace AlMamoun.Contracts.DTOs.Files;

/// <summary>قاعدة ملف على السيرفر نفسه.</summary>
/// <param name="Title">اسم الملف كما يعرفه البرنامج الأصلي، وقد يكون فارغاً.</param>
/// <param name="IsCurrent">القاعدة التي يعمل عليها البرنامج الآن.</param>
/// <param name="IsMerged">نتيجة دمج: للقراءة فقط.</param>
public sealed record FileDatabaseResponse(
    string DatabaseName, string Title, string Version, DateTime? PeriodStart, DateTime? PeriodEnd, LinkedFileState State, bool IsCurrent, bool IsLinked, bool IsMerged);

/// <summary>ربط ملف سنة أخرى، أو تعديل بطاقته.</summary>
public sealed record LinkedFileRequest
{
    /// <summary>يلزم عند الربط، ولا يتغير بعده.</summary>
    [MaxLength(100)]
    public string? DatabaseName { get; init; }
    /// <summary>إذا لم يُرسل فهو اسم الملف، وإلا فاسم القاعدة.</summary>
    [MaxLength(100)]
    public string? Name { get; init; }
    [MaxLength(100)]
    public string? LatinName { get; init; }
    /// <summary>ترتيبه في القائمة.</summary>
    public int? Number { get; init; }
}

/// <param name="Id">رقم الربط، وليس رقم القاعدة الحالي على السيرفر: يبقى بعد استعادتها.</param>
public sealed record LinkedFileResponse(
    int Id, int Number, string DatabaseName, string Name, string LatinName, DateTime? PeriodStart, DateTime? PeriodEnd, LinkedFileState State, bool IsCurrent);

/// <summary>بطاقة في الملف المرتبط، لا يوجد في هذا الملف معرّفها ولا رمزها.</summary>
/// <param name="Code">للزبون فارغ: لا رمز له، ويُقارن اسمه.</param>
public sealed record LinkedCardResponse(LinkedCardKind Kind, Guid Id, string Code, string Name);

/// <summary>نقل بطاقات من الملف المرتبط إلى هذا الملف.</summary>
public sealed record TransferCardsRequest
{
    [MinLength(1)]
    public required IReadOnlyList<LinkedCardKind> Kinds { get; init; }
    /// <summary>بطاقات بعينها من هذه الأنواع. إذا لم تُرسل فكل الناقص.</summary>
    public IReadOnlyList<Guid>? CardIds { get; init; }
}

/// <summary>ما أُضيف، ومعه ما احتاجته البطاقات المطلوبة: الآباء، وحساب الزبون، ومجموعة المادة.</summary>
public sealed record TransferCardsResult(int Accounts, int CostCenters, int Customers, int MaterialGroups, int Materials, int Stores, int Currencies);

/// <param name="ExistsHere">في هذا الملف نمط بالمعرّف نفسه، فلا يحتاج إلى نمط مقابل.</param>
public sealed record LinkedTypeResponse(LinkedTypeKind Kind, Guid Id, string Name, bool ExistsHere);

/// <summary>قاعدة مستقلة لفرع واحد: فيها مستنداته وبطاقاته وحدها.</summary>
public sealed record BranchFileRequest
{
    /// <summary>اسم القاعدة الجديدة. حروف وأرقام و _ فقط.</summary>
    public required string DatabaseName { get; init; }
    public required Guid BranchId { get; init; }
}

/// <param name="Removed">مستندات الفروع الأخرى التي لم تبق في القاعدة الجديدة.</param>
public sealed record BranchFileResult(string DatabaseName, int Entries, int Bills, int Removed);
