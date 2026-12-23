using AlMamoun.Contracts.DTOs.Bills;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>أنماط الفواتير: مبيعات، مشتريات، مرتجعات...</summary>
public interface IBillTypeService
{
    /// <summary>كل الأنماط.</summary>
    Task<IReadOnlyList<BillTypeResponse>> GetAllAsync(CancellationToken ct = default);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    Task<Guid> CreateAsync(BillTypeRequest request, CancellationToken ct = default);

    /// <summary>التعديل يؤثر في الفواتير الجديدة فقط، ولا يعيد توليد قيود الفواتير السابقة.</summary>
    Task UpdateAsync(Guid id, BillTypeRequest request, CancellationToken ct = default);

    /// <summary>حذف. يُرفض إذا كان السجل مستخدماً.</summary>
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
