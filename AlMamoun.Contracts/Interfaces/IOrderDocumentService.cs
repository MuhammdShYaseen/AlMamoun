using AlMamoun.Contracts.DTOs.Orders;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>الوثائق التي قد تُطلب مع الطلبيات، مثل بوليصة الشحن أو شهادة المنشأ.</summary>
public interface IOrderDocumentService
{
    Task<IReadOnlyList<OrderDocumentResponse>> GetAllAsync(CancellationToken ct = default);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    Task<Guid> CreateAsync(OrderDocumentRequest request, CancellationToken ct = default);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    Task UpdateAsync(Guid id, OrderDocumentRequest request, CancellationToken ct = default);

    /// <summary>يُرفض إذا كانت الوثيقة مطلوبة في نمط أو أُنجزت في طلبية.</summary>
    Task DeleteAsync(Guid id, CancellationToken ct = default);
}
