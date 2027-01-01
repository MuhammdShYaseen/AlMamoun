using AlMamoun.Contracts.DTOs.Accounts;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>مطابقة الحسابات: الرصيد الذي وافق عليه صاحب الحساب حتى تاريخ، وهل بقي كما هو.</summary>
[ApiController, Screen(PermissionSubject.AccountReconciliations)]
[Route("api/account-reconciliations")]
public sealed class AccountReconciliationsController(IAccountReconciliationService service) : ControllerBase
{
    /// <summary>المطابقات مع الرصيد الحالي لكل منها، الأقدم أولاً.</summary>
    [HttpGet]
    public Task<IReadOnlyList<ReconciliationResponse>> GetList([FromQuery] ReconciliationFilter filter, CancellationToken ct) =>
        service.GetListAsync(filter, ct);

    [HttpGet("{id:guid}")]
    public Task<ReconciliationResponse> Get(Guid id, CancellationToken ct) =>
        service.GetAsync(id, ct);

    /// <summary>الحسابات التي طوبقت في مدة أو لم تُطابَق، مع آخر مطابقة والرصيد الحالي.</summary>
    [HttpGet("status")]
    public Task<IReadOnlyList<ReconciliationStatusRow>> GetStatus([FromQuery] ReconciliationStatusFilter filter, CancellationToken ct) =>
        service.GetStatusAsync(filter, ct);

    /// <summary>يسجل مطابقة. تعيد معرّفها.</summary>
    [HttpPost]
    public Task<Guid> Create(ReconciliationRequest request, CancellationToken ct) =>
        service.CreateAsync(request, ct);

    [HttpPut("{id:guid}")]
    public Task Update(Guid id, ReconciliationUpdateRequest request, CancellationToken ct) =>
        service.UpdateAsync(id, request, ct);

    [HttpDelete("{id:guid}")]
    public Task Delete(Guid id, CancellationToken ct) =>
        service.DeleteAsync(id, ct);
}
