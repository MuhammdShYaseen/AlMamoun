using AlMamoun.Contracts.DTOs.Files;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>مجموعات الملفات، ودمج كل منها في قاعدة واحدة تعمل عليها كل التقارير.</summary>
public interface IFileGroupService
{
    Task<IReadOnlyList<FileGroupResponse>> GetAllAsync(CancellationToken ct = default);
    Task<FileGroupResponse> GetAsync(Guid id, CancellationToken ct = default);
    Task<Guid> CreateAsync(FileGroupRequest request, CancellationToken ct = default);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    Task UpdateAsync(Guid id, FileGroupRequest request, CancellationToken ct = default);
    Task DeleteAsync(Guid id, CancellationToken ct = default);

    /// <summary>
    /// ينشئ قاعدة فيها الملف الحالي وملفات المجموعة معاً. البطاقة الواحدة تُعرف بمعرّفها ثم برمزها، والأحدث هو المعتمد.
    /// ما يُسجّل في الملفات بعد الدمج لا يظهر فيها حتى يُعاد الدمج.
    /// </summary>
    Task<MergeFilesResult> MergeAsync(Guid id, MergeFilesRequest request, CancellationToken ct = default);
}
