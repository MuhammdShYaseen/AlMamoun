using AlMamoun.Contracts.DTOs.Orders;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>حالات الطلبيات. لكل من طلبيات البيع والشراء حالاتها وترتيبها.</summary>
public interface IOrderStateService
{
    /// <summary>الحالات بترتيبها.</summary>
    /// <param name="direction">null تعيد حالات الجهتين.</param>
    Task<IReadOnlyList<OrderStateResponse>> GetAllAsync(OrderDirection? direction = null, CancellationToken ct = default);

    Task<OrderStateResponse> GetAsync(Guid id, CancellationToken ct = default);

    /// <summary>إضافة حالة بعد آخر حالات جهتها. تعيد معرّف السجل الجديد.</summary>
    Task<Guid> CreateAsync(OrderStateRequest request, CancellationToken ct = default);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    Task UpdateAsync(Guid id, OrderStateRequest request, CancellationToken ct = default);

    /// <summary>إعادة ترتيب حالات الجهة، ومعها الحالات في كل نمط.</summary>
    Task SetSequenceAsync(OrderStateSequenceRequest request, CancellationToken ct = default);

    /// <summary>يُرفض إذا كانت الحالة في نمط أو طلبية.</summary>
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
