using AlMamoun.Contracts.DTOs.Payments;

namespace AlMamoun.Contracts.Interfaces;

/// <summary>شروط الدفع: متى تستحق الفاتورة الآجلة، وحسم التعجيل.</summary>
public interface IPaymentTermService
{
    /// <summary>شرط الدفع لزبون أو لنمط فاتورة، أو استحقاق فاتورة.</summary>
    Task<PaymentTermResponse> GetAsync(PaymentTermOwner owner, Guid ownerId, CancellationToken ct = default);

    /// <summary>إضافة الشرط أو تعديله: الحقل الذي لا يُرسل يبقى كما هو. شرط الزبون والنمط يأخذه ما يُضاف بعده من فواتير.</summary>
    Task SetAsync(PaymentTermOwner owner, Guid ownerId, PaymentTermRequest request, CancellationToken ct = default);

    /// <summary>حذف الشرط. الفواتير السابقة تحتفظ باستحقاقها.</summary>
    Task DeleteAsync(PaymentTermOwner owner, Guid ownerId, CancellationToken ct = default);
}
