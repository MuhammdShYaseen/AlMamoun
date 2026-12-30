using AlMamoun.Contracts.DTOs.Files;

namespace AlMamoun.Application.Files;

/// <summary>قاعدة ملف على السيرفر.</summary>
/// <param name="PeriodStart">كما هو في خياراتها، بصيغته النصية.</param>
/// <param name="MergedFrom">القاعدة التي أُنشئ منها الدمج، أو فارغ إذا لم تكن قاعدة دمج.</param>
public sealed record FileDatabase(
    int Id, string Name, string Title, string Version, string? PeriodStart, string? PeriodEnd, LinkedFileState State, string MergedFrom);

/// <param name="IsContinuation">سنة لاحقة لملف في المجموعة: مستنداتها الافتتاحية لا تُحسب.</param>
public sealed record MergeSource(
    string Name, bool IsContinuation, bool IsPrepared, bool ExcludeFirstPeriodBills, IReadOnlyCollection<Guid> ExcludedEntries);

/// <param name="Base">الملف الحالي: بطاقاته وإعداداته هي المعتمدة.</param>
/// <param name="Others">من الأحدث إلى الأقدم.</param>
/// <param name="Types">نمط في ملف آخر، والنمط الذي يقابله في الملف الحالي.</param>
public sealed record MergePlan(
    string Target, bool Replace, DateTime Start, DateTime End, MergeSource Base, IReadOnlyList<MergeSource> Others, IReadOnlyDictionary<Guid, Guid> Types);

/// <param name="WithoutOpenings">سنوات لاحقة لا تُعرف مستنداتها الافتتاحية، ولم يُستبعد منها شيء.</param>
/// <param name="LostSettlements">دفعات في سنة لاحقة سدّدت رصيداً افتتاحياً لا يُعرف أصله.</param>
public sealed record MergeReport(IReadOnlyList<MergedFileRow> Files, int Excluded, IReadOnlyList<string> WithoutOpenings, int LostSettlements);

/// <summary>قواعد الملفات الأخرى على السيرفر. تنفذه طبقة الـ Infrastructure.</summary>
public interface IFileDatabases
{
    /// <summary>القاعدة التي يعمل عليها البرنامج.</summary>
    string Current { get; }

    Task<IReadOnlyList<FileDatabase>> GetListAsync(CancellationToken ct);

    /// <summary>قاعدة ملف واحدة، أو null إذا لم توجد.</summary>
    Task<FileDatabase?> FindAsync(string database, CancellationToken ct);

    /// <summary>يحوّل اتصال هذا الطلب كله إلى قاعدة أخرى.</summary>
    void Switch(string database);

    Task<IReadOnlyList<LinkedCardResponse>> GetMissingCardsAsync(string database, LinkedCardKind kind, CancellationToken ct);
    Task<TransferCardsResult> TransferCardsAsync(string database, TransferCardsRequest request, CancellationToken ct);
    Task<IReadOnlyList<LinkedTypeResponse>> GetTypesAsync(string database, CancellationToken ct);

    /// <summary>المستعمل من هذه البطاقات في ملف آخر.</summary>
    Task<IReadOnlyCollection<Guid>> FindUsedCardsAsync(string database, UnusedCardKind kind, IReadOnlyCollection<Guid> ids, CancellationToken ct);

    Task<MergeReport> MergeAsync(MergePlan plan, CancellationToken ct);

    /// <param name="ownsUnassigned">المستندات والبطاقات التي بلا فرع له.</param>
    Task<BranchFileResult> CreateForBranchAsync(string target, Guid branchId, long mask, bool ownsUnassigned, CancellationToken ct);
}
