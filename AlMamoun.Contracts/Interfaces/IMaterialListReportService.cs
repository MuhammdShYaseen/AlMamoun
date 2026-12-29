using AlMamoun.Contracts.DTOs.Reports;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>قوائم من بطاقات المواد.</summary>
public interface IMaterialListReportService
{
    /// <summary>شجرة المجموعات، ومعها موادها.</summary>
    Task<IReadOnlyList<MaterialTreeRow>> GetTreeAsync(Guid? groupId = null, bool withMaterials = true, CancellationToken ct = default);

    /// <summary>المواد المضافة في مدة.</summary>
    Task<IReadOnlyList<NewMaterialRow>> GetNewAsync(DateTime from, DateTime to, CancellationToken ct = default);

    /// <summary>المواد المجمّعة ومكوّناتها، وما يمكن تجميعه من الموجود.</summary>
    Task<IReadOnlyList<AssembledMaterialRow>> GetAssembledAsync(Guid? materialId = null, Guid? groupId = null, Guid? conditionId = null, CancellationToken ct = default);

    /// <summary>بطاقات المواد البديلة. الأرخص أولاً، أو الأكثر كمية.</summary>
    /// <param name="materialId">البطاقات التي فيها هذه المادة.</param>
    Task<IReadOnlyList<AlternativeMaterialsRow>> GetAlternativesAsync(Guid? materialId = null, bool byQuantity = false, CancellationToken ct = default);
}
