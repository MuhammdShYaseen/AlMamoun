using AlMamoun.Contracts.DTOs.Payments;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>شروط الدفع: متى تستحق الفاتورة الآجلة، وحسم التعجيل.</summary>
[ApiController, Screen(PermissionSubject.PaymentTerms)]
[Route("api/payment-terms")]
public sealed class PaymentTermsController(IPaymentTermService service) : ControllerBase
{
    /// <summary>شرط الدفع لزبون أو لنمط فاتورة، أو استحقاق فاتورة.</summary>
    [HttpGet("{owner}/{ownerId:guid}")]
    public Task<PaymentTermResponse> Get(PaymentTermOwner owner, Guid ownerId, CancellationToken ct) =>
        service.GetAsync(owner, ownerId, ct);

    /// <summary>إضافة الشرط أو تعديله: الحقل الذي لا يُرسل يبقى كما هو. شرط الزبون والنمط يأخذه ما يُضاف بعده من فواتير.</summary>
    [HttpPut("{owner}/{ownerId:guid}")]
    public Task Set(PaymentTermOwner owner, Guid ownerId, PaymentTermRequest request, CancellationToken ct) =>
        service.SetAsync(owner, ownerId, request, ct);

    /// <summary>حذف الشرط. الفواتير السابقة تحتفظ باستحقاقها.</summary>
    [HttpDelete("{owner}/{ownerId:guid}")]
    public Task Delete(PaymentTermOwner owner, Guid ownerId, CancellationToken ct) =>
        service.DeleteAsync(owner, ownerId, ct);
}
