using AlMamoun.Contracts.DTOs.Accounts;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>إعداد القوائم المالية: البنود، والحسابات التصحيحية، وتصنيف الحسابات.</summary>
[ApiController, Screen(PermissionSubject.FinancialReports)]
[Route("api/financial-statements")]
public sealed class FinancialStatementsController(IFinancialStatementService service) : ControllerBase
{
    /// <summary>الأسطر التي تُصنّف فيها الحسابات. رقم السطر يوضع في incomeType في بطاقة الحساب.</summary>
    [HttpGet("lines"), Screen]
    public Task<IReadOnlyList<StatementLineResponse>> GetLines(CancellationToken ct) =>
        service.GetLinesAsync(ct);

    [HttpGet("sections")]
    public Task<IReadOnlyList<StatementSectionResponse>> GetSections(CancellationToken ct) =>
        service.GetSectionsAsync(ct);

    /// <summary>إضافة بند. تعيد معرّفه.</summary>
    [HttpPost("sections")]
    public Task<Guid> CreateSection(StatementSectionRequest request, CancellationToken ct) =>
        service.CreateSectionAsync(request, ct);

    /// <summary>تعديل: ما لا يُرسل يبقى كما هو.</summary>
    [HttpPut("sections/{id:guid}")]
    public Task UpdateSection(Guid id, StatementSectionRequest request, CancellationToken ct) =>
        service.UpdateSectionAsync(id, request, ct);

    /// <summary>حذف. يُرفض ما دامت في البند حسابات.</summary>
    [HttpDelete("sections/{id:guid}")]
    public Task DeleteSection(Guid id, CancellationToken ct) =>
        service.DeleteSectionAsync(id, ct);

    /// <summary>الحسابات التصحيحية في قائمة التدفقات النقدية، مثل الاهتلاك.</summary>
    [HttpGet("corrective-accounts")]
    public Task<IReadOnlyList<CorrectiveAccountResponse>> GetCorrectiveAccounts(CancellationToken ct) =>
        service.GetCorrectiveAccountsAsync(ct);

    /// <summary>القائمة المرسلة تحل محل السابقة كلها.</summary>
    [HttpPut("corrective-accounts")]
    public Task SetCorrectiveAccounts(IReadOnlyList<CorrectiveAccountRequest> requested, CancellationToken ct) =>
        service.SetCorrectiveAccountsAsync(requested, ct);

    /// <summary>الحسابات التي لن تظهر في القوائم، والسبب.</summary>
    [HttpGet("unclassified-accounts")]
    public Task<IReadOnlyList<UnclassifiedAccount>> GetUnclassified([FromQuery] bool? withBalanceOnly, CancellationToken ct) =>
        service.GetUnclassifiedAsync(withBalanceOnly ?? false, ct);

    /// <summary>ينسخ تصنيف الحساب وحسابه الختامي إلى كل ما تحته. يعيد عدد الحسابات.</summary>
    [HttpPost("accounts/{accountId:guid}/apply-to-descendants"), Screen(PermissionSubject.FinancialReports, PermissionOperation.Modify)]
    public Task<int> ApplyToDescendants(Guid accountId, CancellationToken ct) =>
        service.ApplyToDescendantsAsync(accountId, ct);
}
