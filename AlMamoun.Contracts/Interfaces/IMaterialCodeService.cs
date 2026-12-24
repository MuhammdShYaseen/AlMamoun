using AlMamoun.Contracts.DTOs.Materials;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>رموز قيم خصائص المواد، ومنها يتولد رمز المادة.</summary>
public interface IMaterialCodeService
{
    /// <summary>الرموز، كلها أو رموز خاصية واحدة.</summary>
    Task<IReadOnlyList<MaterialCodeResponse>> GetListAsync(MaterialCodingField? field = null, CancellationToken ct = default);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    Task<Guid> CreateAsync(MaterialCodeRequest request, CancellationToken ct = default);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    Task UpdateAsync(Guid id, MaterialCodeRequest request, CancellationToken ct = default);

    /// <summary>حذف. رموز المواد المولّدة سابقاً لا تتغير.</summary>
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
