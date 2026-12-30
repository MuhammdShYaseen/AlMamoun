using AlMamoun.Contracts.DTOs.Reports;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>أعمار البضاعة.</summary>
public interface IMaterialAgeService
{
    /// <summary>الموجود من كل مادة موزعاً على فترات حسب تاريخ شرائه.</summary>
    Task<IReadOnlyList<MaterialAgeRow>> GetAsync(MaterialAgesFilter filter, CancellationToken ct = default);
}
