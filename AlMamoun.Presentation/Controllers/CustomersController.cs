using AlMamoun.Contracts.Common;
using AlMamoun.Contracts.DTOs.Customers;
using AlMamoun.Contracts.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>الزبائن والموردون.</summary>
[ApiController]
[Route("api/customers")]
public sealed class CustomersController(ICustomerService service) : ControllerBase
{
    /// <summary>قائمة الزبائن مع أرصدتهم. البحث في الاسم والهاتف.</summary>
    [HttpGet]
    public Task<PagedResult<CustomerResponse>> GetList(string? search = null, int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        service.GetListAsync(search, page, pageSize, ct);

    /// <summary>زبون واحد.</summary>
    [HttpGet("{id:guid}")]
    public Task<CustomerResponse> Get(Guid id, CancellationToken ct) =>
        service.GetAsync(id, ct);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    [HttpPost]
    public Task<Guid> Create(CustomerRequest request, CancellationToken ct) =>
        service.CreateAsync(request, ct);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    [HttpPut("{id:guid}")]
    public Task Update(Guid id, CustomerRequest request, CancellationToken ct) =>
        service.UpdateAsync(id, request, ct);

    /// <summary>حذف. يُرفض إذا كان السجل مستخدماً.</summary>
    [HttpDelete("{id:guid}")]
    public Task Delete(Guid id, CancellationToken ct) =>
        service.DeleteAsync(id, ct);
}
