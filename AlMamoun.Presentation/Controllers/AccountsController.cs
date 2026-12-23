using AlMamoun.Contracts.Common;
using AlMamoun.Contracts.DTOs.Accounts;
using AlMamoun.Contracts.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>شجرة الحسابات.</summary>
[ApiController]
[Route("api/accounts")]
public sealed class AccountsController(IAccountService service) : ControllerBase
{
    /// <summary>قائمة الحسابات مرتبة حسب الرمز.</summary>
    [HttpGet]
    public Task<PagedResult<AccountResponse>> GetList(string? search = null, Guid? parentId = null, int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        service.GetListAsync(search, parentId, page, pageSize, ct);

    /// <summary>حساب واحد مع رصيده.</summary>
    [HttpGet("{id:guid}")]
    public Task<AccountResponse> Get(Guid id, CancellationToken ct) =>
        service.GetAsync(id, ct);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    [HttpPost]
    public Task<Guid> Create(AccountRequest request, CancellationToken ct) =>
        service.CreateAsync(request, ct);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    [HttpPut("{id:guid}")]
    public Task Update(Guid id, AccountRequest request, CancellationToken ct) =>
        service.UpdateAsync(id, request, ct);

    /// <summary>نقل تحت أب آخر. اتركه فارغاً ليصبح جذراً.</summary>
    [HttpPost("{id:guid}/move")]
    public Task Move(Guid id, Guid newParentId, CancellationToken ct) =>
        service.MoveAsync(id, newParentId, ct);

    /// <summary>حذف. يُرفض إذا كان السجل مستخدماً.</summary>
    [HttpDelete("{id:guid}")]
    public Task Delete(Guid id, CancellationToken ct) =>
        service.DeleteAsync(id, ct);
}
