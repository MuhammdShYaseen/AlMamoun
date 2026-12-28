using System.ComponentModel.DataAnnotations;

namespace AlMamoun.Contracts.DTOs.Files;

public sealed record FileGroupRequest
{
    [MaxLength(128)]
    public string? Name { get; init; }
    [MaxLength(128)]
    public string? LatinName { get; init; }
    [MaxLength(2000)]
    public string? Description { get; init; }
    [MaxLength(2000)]
    public string? LatinDescription { get; init; }
    /// <summary>القائمة تحل محل السابقة كلها. الملف الحالي يدخل في الدمج ولو لم يكن فيها.</summary>
    public IReadOnlyList<FileGroupItemDto>? Files { get; init; }
}

public sealed record FileGroupItemDto
{
    /// <summary>من api/linked-files.</summary>
    public required int LinkedFileId { get; init; }
    /// <summary>
    /// لا تُحسب فواتير بضاعة أول المدة من هذا الملف. لا يلزم لسنة أنشأها تدوير السنة: مستنداتها الافتتاحية معروفة وتُستبعد وحدها.
    /// </summary>
    public bool ExcludeFirstPeriodBills { get; init; }
    /// <summary>قيود لا تُحسب من هذا الملف، كقيد افتتاحي كُتب يدوياً.</summary>
    public IReadOnlyList<Guid> ExcludedEntryIds { get; init; } = [];
}

public sealed record FileGroupResponse(
    Guid Id, string Name, string LatinName, string Description, string LatinDescription, IReadOnlyList<FileGroupItemDto> Files);

/// <summary>دمج ملفات مجموعة في قاعدة واحدة للقراءة فقط. ملفات المجموعة تُقرأ فقط ولا تتغير.</summary>
public sealed record MergeFilesRequest
{
    /// <summary>اسم قاعدة الدمج. حروف وأرقام و _ فقط.</summary>
    public required string DatabaseName { get; init; }
    /// <summary>يحل محل دمج سابق بالاسم نفسه، ليأخذ ما استجد في الملفات. لا يحذف أبداً قاعدة ليست نتيجة دمج من هذا الملف.</summary>
    public bool Replace { get; init; }
    /// <summary>بطاقة الأنماط المقابلة، إذا اختلفت أنماط الملفات.</summary>
    public Guid? ContraTypeCardId { get; init; }
}

/// <summary>ما أُخذ من ملف واحد.</summary>
/// <param name="Cards">بطاقات ليست في الملف الحالي.</param>
public sealed record MergedFileRow(string DatabaseName, int Entries, int Bills, int Cards);

/// <param name="ExcludedDocuments">المستندات الافتتاحية التي استُبعدت حتى لا يُحسب الرصيد مرتين.</param>
public sealed record MergeFilesResult(
    string DatabaseName, DateTime PeriodStart, DateTime PeriodEnd, IReadOnlyList<MergedFileRow> Files, int ExcludedDocuments, IReadOnlyList<DomainWarning> Warnings);

public sealed record ContraTypeCardRequest
{
    [MaxLength(250)]
    public string? Name { get; init; }
    /// <summary>القائمة تحل محل السابقة كلها.</summary>
    public IReadOnlyList<ContraTypeItemDto>? Items { get; init; }
}

public sealed record ContraTypeItemDto
{
    /// <summary>النمط في الملف المرتبط، من api/linked-files/{id}/types.</summary>
    public required Guid TypeId { get; init; }
    /// <summary>النمط الذي يقابله في هذا الملف.</summary>
    public required Guid ContraTypeId { get; init; }
    /// <summary>يُحفظ مع البطاقة، ولا يستعمله الدمج.</summary>
    public Guid ContraCustomerId { get; init; }
    /// <summary>يُحفظ مع البطاقة، ولا يستعمله الدمج.</summary>
    public Guid ContraStoreId { get; init; }
}

public sealed record ContraTypeCardResponse(Guid Id, string Name, IReadOnlyList<ContraTypeItemDto> Items);
