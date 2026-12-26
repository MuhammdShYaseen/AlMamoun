using AlMamoun.Contracts.DTOs.Bills;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>أنماط فواتير التجميع. كل نمط هو نمطا فاتورتين، إخراج المكوّنات وإدخال المادة المجمّعة، ونمط بيع اختياري.</summary>
public interface IAssemblyBillTypeService
{
    /// <summary>كل الأنماط.</summary>
    Task<IReadOnlyList<AssemblyBillTypeResponse>> GetAllAsync(CancellationToken ct = default);

    /// <summary>نمط واحد مع كل خيارات فاتورتيه.</summary>
    Task<AssemblyBillTypeDetails> GetAsync(Guid id, CancellationToken ct = default);

    /// <summary>إضافة نمط مع نمطي فاتورتيه. تعيد معرّف السجل الجديد.</summary>
    Task<Guid> CreateAsync(AssemblyBillTypeRequest request, CancellationToken ct = default);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    Task UpdateAsync(Guid id, AssemblyBillTypeRequest request, CancellationToken ct = default);

    /// <summary>حذف النمط مع نمطي فاتورتيه، ويبقى نمط البيع. يُرفض إذا استُعمل في فاتورة تجميع.</summary>
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
