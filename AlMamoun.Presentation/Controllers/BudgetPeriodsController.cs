using AlMamoun.Contracts.DTOs.Budgets;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>شجرة الفترات، للموازنات وأهداف المواد وعروض الميزانية.</summary>
[ApiController, Screen(PermissionSubject.Budgets)]
[Route("api/budget-periods")]
public sealed class BudgetPeriodsController(IBudgetPeriodService service) : ControllerBase
{
    /// <summary>كل فترة بعد التي فوقها. parentId لفترة وما تحتها، وleavesOnly لما ليس تحته فترات.</summary>
    [HttpGet]
    public Task<IReadOnlyList<BudgetPeriodResponse>> GetList(
        [FromQuery] Guid? parentId, [FromQuery] bool? leavesOnly, [FromQuery] bool? descending, CancellationToken ct) =>
        service.GetListAsync(parentId, leavesOnly ?? false, descending ?? false, ct);

    [HttpGet("{id:guid}")]
    public Task<BudgetPeriodDetails> Get(Guid id, CancellationToken ct) =>
        service.GetAsync(id, ct);

    /// <summary>إضافة. تعيد معرّف السجل الجديد.</summary>
    [HttpPost]
    public Task<Guid> Create(BudgetPeriodRequest request, CancellationToken ct) =>
        service.CreateAsync(request, ct);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    [HttpPut("{id:guid}")]
    public Task Update(Guid id, BudgetPeriodRequest request, CancellationToken ct) =>
        service.UpdateAsync(id, request, ct);

    /// <summary>حذف. يُرفض إذا كانت تحتها فترات أو كانت مستعملة.</summary>
    [HttpDelete("{id:guid}")]
    public Task Delete(Guid id, CancellationToken ct) =>
        service.DeleteAsync(id, ct);
}
