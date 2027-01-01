using AlMamoun.Contracts.DTOs.Cheques;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>محافظ الأوراق المالية.</summary>
[ApiController, Screen(PermissionSubject.DocumentTypes)]
[Route("api/cheque-portfolios")]
public sealed class ChequePortfoliosController(IChequePortfolioService service) : ControllerBase
{
    /// <summary>كل المحافظ.</summary>
    [HttpGet]
    public Task<IReadOnlyList<ChequePortfolioResponse>> GetAll(CancellationToken ct) =>
        service.GetAllAsync(ct);

    /// <summary>بطاقة واحدة.</summary>
    [HttpGet("{id:guid}")]
    public Task<ChequePortfolioResponse> Get(Guid id, CancellationToken ct) =>
        service.GetAsync(id, ct);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    [HttpPost]
    public Task<Guid> Create(ChequePortfolioRequest request, CancellationToken ct) =>
        service.CreateAsync(request, ct);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    [HttpPut("{id:guid}")]
    public Task Update(Guid id, ChequePortfolioRequest request, CancellationToken ct) =>
        service.UpdateAsync(id, request, ct);

    /// <summary>حذف. يُرفض إذا كان السجل مستخدماً.</summary>
    [HttpDelete("{id:guid}")]
    public Task Delete(Guid id, CancellationToken ct) =>
        service.DeleteAsync(id, ct);
}
