using AlMamoun.Contracts.DTOs.Orders;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>من ينوب عن مستخدم آخر في الموافقة على الطلبيات.</summary>
public interface IOrderAlternativeUserService
{
    /// <param name="userId">بطاقات مستخدم، أصيلاً أو بديلاً. null تعيد الكل.</param>
    Task<IReadOnlyList<OrderAlternativeUserResponse>> GetAllAsync(Guid? userId = null, CancellationToken ct = default);

    /// <summary>إضافة. تعيد معرّف السجل الجديد. لكل مستخدم وبديله بطاقة واحدة.</summary>
    Task<Guid> CreateAsync(OrderAlternativeUserRequest request, CancellationToken ct = default);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    Task UpdateAsync(Guid id, OrderAlternativeUserRequest request, CancellationToken ct = default);

    /// <summary>يُرفض إذا وافق البديل بالبطاقة على طلبية. أوقفها بدل ذلك.</summary>
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
