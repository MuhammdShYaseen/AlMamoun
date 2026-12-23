using AlMamoun.Contracts.DTOs.Materials;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>بطاقات المواد. الكمية والسعر الوسطي وآخر سعر يغيّرها ترحيل الفواتير فقط.</summary>
public interface IMaterialService
{
    /// <summary>مادة واحدة مع كميتها وسعرها الوسطي.</summary>
    Task<MaterialResponse> GetAsync(Guid id, CancellationToken ct = default);

    /// <param name="search">جزء من الرمز أو الاسم، أو الباركود كاملاً.</param>
    Task<PagedResult<MaterialResponse>> GetListAsync(
        string? search = null, Guid? groupId = null, int page = 1, int pageSize = 100, CancellationToken ct = default);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    Task<Guid> CreateAsync(MaterialRequest request, CancellationToken ct = default);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    Task UpdateAsync(Guid id, MaterialRequest request, CancellationToken ct = default);

    /// <summary>حذف. يُرفض إذا كان السجل مستخدماً.</summary>
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
