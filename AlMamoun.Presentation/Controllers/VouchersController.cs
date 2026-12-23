using AlMamoun.Contracts.Common;
using AlMamoun.Contracts.DTOs.Vouchers;
using AlMamoun.Contracts.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>سندات القبض والدفع واليومية.</summary>
[ApiController]
[Route("api/vouchers")]
public sealed class VouchersController(IVoucherService service) : ControllerBase
{
    /// <summary>قائمة السندات، الأحدث أولاً.</summary>
    [HttpGet]
    public Task<PagedResult<VoucherResponse>> GetList(Guid? typeId = null, DateTime? from = null, DateTime? to = null,
        int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        service.GetListAsync(typeId, from, to, page, pageSize, ct);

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
}
