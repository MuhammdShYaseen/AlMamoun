using AlMamoun.Contracts.DTOs.Maintenance;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>صيانة البيانات.</summary>
[ApiController, Screen(PermissionSubject.Maintenance)]
[Route("api/maintenance")]
public sealed class MaintenanceController(IMaintenanceService service) : ControllerBase
{
    /// <summary>فحص الأرصدة: يعرض الحسابات ومراكز الكلفة التي رصيدها لا يطابق القيود، ولا يغيّر شيئاً.</summary>
    [HttpGet("balances")]
    public Task<BalanceCheck> CheckBalances(CancellationToken ct) =>
        service.CheckBalancesAsync(ct);

    /// <summary>إعادة حساب الأرصدة من القيود المرحّلة. يعيد ما صُحّح.</summary>
    [HttpPost("balances/rebuild"), Screen(PermissionSubject.Maintenance, PermissionOperation.Modify)]
    public Task<BalanceCheck> RebuildBalances(CancellationToken ct) =>
        service.RebuildBalancesAsync(ct);

    /// <summary>إعادة ترقيم القيود أو السندات أو الفواتير أو الأوراق المالية من تاريخ محدد. خذ نسخة احتياطية قبلها، فلا يمكن التراجع عنها.</summary>
    [HttpPost("renumber"), Screen(PermissionSubject.Maintenance, PermissionOperation.Modify)]
    public Task<RenumberResult> Renumber(RenumberRequest request, CancellationToken ct) =>
        service.RenumberAsync(request, ct);

    /// <summary>الأرقام الناقصة في كل نمط. typeIds=00000000-0000-0000-0000-000000000000 للقيود.</summary>
    [HttpGet("missing-numbers")]
    public Task<IReadOnlyList<MissingNumbers>> GetMissingNumbers([FromQuery] Guid[]? typeIds, int from = 1, CancellationToken ct = default) =>
        service.GetMissingNumbersAsync(typeIds, from, ct);

    /// <summary>ملء الحساب المقابل الفارغ في كل القيود. يعيد عدد الأسطر التي مُلئت.</summary>
    [HttpPost("contra-accounts"), Screen(PermissionSubject.Maintenance, PermissionOperation.Modify)]
    public Task<int> AssignContraAccounts(CancellationToken ct) =>
        service.AssignContraAccountsAsync(ct);
}
