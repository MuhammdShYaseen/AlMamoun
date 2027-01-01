using AlMamoun.Contracts.Common;
using AlMamoun.Contracts.DTOs.Accounts;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Kernel.Primitives;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>شجرة الحسابات.</summary>
[ApiController, Screen]
[Route("api/accounts")]
public sealed class AccountsController(IAccountService service) : ControllerBase
{
    /// <summary>قائمة الحسابات مرتبة حسب الرمز.</summary>
    [HttpGet]
    public Task<PagedResult<AccountResponse>> GetList(
        string? search = null, Guid? parentId = null, AccountType? type = null, int page = 1, int pageSize = 100, CancellationToken ct = default) =>
        service.GetListAsync(search, parentId, type, page, pageSize, ct);

    /// <summary>بطاقة حساب واحد كاملة.</summary>
    [HttpGet("{id:guid}")]
    public Task<AccountDetails> Get(Guid id, CancellationToken ct) =>
        service.GetAsync(id, ct);

    /// <summary>الحساب وكل ما يدخل في رصيده: أبناؤه بكل مستوياتهم، وفروعه إذا كان تجميعياً.</summary>
    [HttpGet("{id:guid}/descendants")]
    public Task<IReadOnlyList<AccountNode>> GetDescendants(Guid id, CancellationToken ct) =>
        service.GetDescendantsAsync(id, ct);

    /// <summary>الرمز المقترح لحساب جديد تحت هذا الأب.</summary>
    [HttpGet("next-code")]
    public Task<string> GetNextCode(Guid? parentId = null, CancellationToken ct = default) =>
        service.GetNextCodeAsync(parentId, ct);

    /// <summary>هل يتجاوز الحساب سقفه إذا سُجّل عليه هذا المبلغ؟ القائمة الفارغة تعني أنه ضمن السقف.</summary>
    [HttpGet("{id:guid}/limit-check")]
    public Task<IReadOnlyList<DomainWarning>> CheckLimit(Guid id, decimal debit = 0, decimal credit = 0, CancellationToken ct = default) =>
        service.CheckLimitAsync(id, debit, credit, ct);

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
