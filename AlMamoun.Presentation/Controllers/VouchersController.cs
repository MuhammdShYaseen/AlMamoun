using AlMamoun.Contracts.Common;
using AlMamoun.Contracts.DTOs.Security;
using AlMamoun.Contracts.DTOs.Vouchers;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>سندات القبض والدفع واليومية.</summary>
[ApiController, Screen]
[Route("api/vouchers")]
public sealed class VouchersController(IVoucherService service) : ControllerBase
{
    /// <summary>قائمة السندات المطابقة للشروط، الأحدث أولاً.</summary>
    [HttpGet]
    public Task<PagedResult<VoucherResponse>> GetList([FromQuery] VoucherFilter filter,
        int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        service.GetListAsync(filter, page, pageSize, ct);

    /// <summary>سند واحد. أسطره في قيده: journal-entries/by-document.</summary>
    [HttpGet("{id:guid}")]
    public Task<VoucherResponse> Get(Guid id, CancellationToken ct) =>
        service.GetAsync(id, ct);

    /// <summary>إضافة سند مع قيده.</summary>
    [HttpPost]
    public Task<SaveResult> Create(VoucherRequest request, CancellationToken ct) =>
        service.CreateAsync(request, ct);

    /// <summary>استبدال محتوى السند، مع بقاء رقمه ونمطه.</summary>
    [HttpPut("{id:guid}")]
    public Task<SaveResult> Update(Guid id, VoucherRequest request, CancellationToken ct) =>
        service.UpdateAsync(id, request, ct);

    /// <summary>حذف السند مع قيده.</summary>
    [HttpDelete("{id:guid}")]
    public Task Delete(Guid id, CancellationToken ct) =>
        service.DeleteAsync(id, ct);

    /// <summary>تغيير سرية سندات نمط في مدة، ومعها قيودها إذا طُلب. تعيد عدد ما تغيّر.</summary>
    [HttpPut("security")]
    public Task<int> SetSecurity(DocumentSecurityRequest request, CancellationToken ct) => service.SetSecurityAsync(request, ct);
}
