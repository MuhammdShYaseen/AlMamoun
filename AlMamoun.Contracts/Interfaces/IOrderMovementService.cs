using AlMamoun.Contracts.DTOs.Orders;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>نقل كميات الطلبيات بين حالاتها، وتوليد فواتيرها.</summary>
public interface IOrderMovementService
{
    /// <summary>ما نُقل من الطلبية، بترتيبه.</summary>
    Task<IReadOnlyList<OrderMovementResponse>> GetListAsync(Guid orderId, CancellationToken ct = default);

    /// <summary>نقل كميات من حالة إلى أخرى، مع الفاتورة أو المناقلة التي تولّدها الحالة الجديدة. يُرفض قبل اكتمال الموافقات.</summary>
    Task<OrderMoveResult> MoveAsync(Guid orderId, OrderMoveRequest request, CancellationToken ct = default);

    /// <summary>طلبيات مادة المفتوحة في كل مستودع، ورصيدها بعدها.</summary>
    /// <param name="unit">null تعطي الوحدة الافتراضية.</param>
    Task<IReadOnlyList<OrderedMaterialRow>> GetMaterialAsync(Guid materialId, MaterialUnit? unit = null, CancellationToken ct = default);

    /// <summary>إصلاح حركات الطلبيات القادمة من ملف قديم: ما فُقدت فاتورته أو نصفه الآخر، وما انتهى دون أن تكتمل كمياته.</summary>
    Task<OrderRepairResult> RepairAsync(CancellationToken ct = default);
}
