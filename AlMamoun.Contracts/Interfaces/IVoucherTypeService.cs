using AlMamoun.Contracts.DTOs.Vouchers;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>أنماط السندات: قبض، دفع، يومية...</summary>
public interface IVoucherTypeService
{
    /// <summary>كل الأنماط.</summary>
    Task<IReadOnlyList<VoucherTypeResponse>> GetAllAsync(CancellationToken ct = default);

    /// <summary>بطاقة نمط كاملة.</summary>
    Task<VoucherTypeDetails> GetAsync(Guid id, CancellationToken ct = default);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    Task<Guid> CreateAsync(VoucherTypeRequest request, CancellationToken ct = default);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    Task UpdateAsync(Guid id, VoucherTypeRequest request, CancellationToken ct = default);

    /// <summary>حذف. يُرفض إذا كان السجل مستخدماً.</summary>
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
