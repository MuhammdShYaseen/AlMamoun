using AlMamoun.Contracts.DTOs.Orders;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>أنماط الطلبيات. كل نمط هو نمط فاتورة لا يحرّك المستودع ولا الحسابات، له حالات ووثائق.</summary>
public interface IOrderTypeService
{
    /// <summary>الأنماط بترتيبها.</summary>
    /// <param name="direction">null تعيد أنماط الجهتين.</param>
    Task<IReadOnlyList<OrderTypeResponse>> GetAllAsync(OrderDirection? direction = null, CancellationToken ct = default);

    /// <summary>بطاقة نمط كاملة مع حالاته ووثائقه.</summary>
    Task<OrderTypeDetails> GetAsync(Guid id, CancellationToken ct = default);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    Task<Guid> CreateAsync(OrderTypeRequest request, CancellationToken ct = default);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو. لا تُزال حالة فيها كميات من طلبيات النمط.</summary>
    Task UpdateAsync(Guid id, OrderTypeRequest request, CancellationToken ct = default);

    /// <summary>حذف النمط مع حالاته ووثائقه. يُرفض إذا كانت له طلبيات.</summary>
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
