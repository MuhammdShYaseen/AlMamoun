using AlMamoun.Contracts.DTOs.Files;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>ملفات السنوات الأخرى على السيرفر نفسه: ربطها، ونقل البطاقات منها، وفتحها للقراءة.</summary>
public interface ILinkedFileService
{
    /// <summary>كل قواعد البرنامج على السيرفر.</summary>
    Task<IReadOnlyList<FileDatabaseResponse>> GetDatabasesAsync(CancellationToken ct = default);

    Task<IReadOnlyList<LinkedFileResponse>> GetListAsync(CancellationToken ct = default);

    /// <summary>ربط ملف. لا يغيّر في قاعدته شيئاً. ملف السنة الجديدة يُربط بسابقه وحده.</summary>
    Task<LinkedFileResponse> LinkAsync(LinkedFileRequest request, CancellationToken ct = default);

    /// <summary>تعديل اسمه أو ترتيبه: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    Task UpdateAsync(int id, LinkedFileRequest request, CancellationToken ct = default);

    /// <summary>إلغاء الربط. قاعدة الملف تبقى كما هي. يُرفض إذا كان الملف في مجموعة.</summary>
    Task UnlinkAsync(int id, CancellationToken ct = default);

    /// <summary>البطاقات التي في الملف المرتبط وليست هنا.</summary>
    Task<IReadOnlyList<LinkedCardResponse>> GetMissingCardsAsync(int id, LinkedCardKind kind, CancellationToken ct = default);

    /// <summary>ينقل البطاقات الناقصة إلى هذا الملف، دون أرصدة ولا كميات. الملف المرتبط يُقرأ فقط.</summary>
    Task<TransferCardsResult> TransferCardsAsync(int id, TransferCardsRequest request, CancellationToken ct = default);

    /// <summary>أنماط الملف المرتبط، لتحديد الأنماط المقابلة.</summary>
    Task<IReadOnlyList<LinkedTypeResponse>> GetTypesAsync(int id, CancellationToken ct = default);

    /// <summary>
    /// يحوّل قراءة هذا الطلب إلى ملف مرتبط، أو إلى قاعدة دمج أُنشئت من هذا الملف. غيرهما يُرفض.
    /// </summary>
    Task OpenAsync(string databaseName, CancellationToken ct = default);

    /// <summary>ينشئ قاعدة مستقلة لفرع واحد. القاعدة الحالية لا تتغير.</summary>
    Task<BranchFileResult> CreateBranchFileAsync(BranchFileRequest request, CancellationToken ct = default);
}
