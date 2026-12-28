using AlMamoun.Contracts.DTOs.Orders;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>الجدول الزمني للطلبيات، وما تأخر منها.</summary>
public interface IOrderScheduleService
{
    /// <summary>مراحل الطلبية بترتيبها، أو قائمة فارغة إذا لم يكن لها جدول.</summary>
    Task<IReadOnlyList<OrderStageResponse>> GetAsync(Guid orderId, CancellationToken ct = default);

    /// <summary>استبدال الجدول. الطلبية بعده تمر بحالاته وحدها، وتلزم فيه الحالة الأولى والأخيرة. القائمة الفارغة تلغيه.</summary>
    Task SetAsync(Guid orderId, IReadOnlyList<OrderStageRequest> stages, CancellationToken ct = default);

    /// <summary>حساب ما تأخر من الطلبيات المفتوحة وحفظه للمستخدم، الأكثر تأخراً أولاً.</summary>
    Task<IReadOnlyList<OrderDelayRow>> CalculateDelaysAsync(OrderDelayRequest request, CancellationToken ct = default);

    /// <summary>نتيجة آخر حساب.</summary>
    Task<IReadOnlyList<OrderDelayRow>> GetDelaysAsync(CancellationToken ct = default);
}
