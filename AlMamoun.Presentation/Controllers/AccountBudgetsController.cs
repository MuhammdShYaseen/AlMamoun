using AlMamoun.Contracts.DTOs.Budgets;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>الموازنات التقديرية للحسابات ومراكز الكلفة.</summary>
[ApiController, Screen(PermissionSubject.Budgets)]
[Route("api/account-budgets")]
public sealed class AccountBudgetsController(IAccountBudgetService service) : ControllerBase
{
    /// <summary>الموازنات مرتبة برمز الحساب. accountId لحساب وما تحته.</summary>
    [HttpGet]
    public Task<IReadOnlyList<AccountBudgetSummary>> GetList(
        [FromQuery] Guid? accountId, [FromQuery] Guid? costCenterId, [FromQuery] Guid? periodId, CancellationToken ct) =>
        service.GetListAsync(accountId, costCenterId, periodId, ct);

    [HttpGet("{id:guid}")]
    public Task<AccountBudgetDetails> Get(Guid id, CancellationToken ct) =>
        service.GetAsync(id, ct);

    /// <summary>إضافة. تعيد معرّف السجل الجديد. لكل حساب موازنة واحدة.</summary>
    [HttpPost]
    public Task<Guid> Create(AccountBudgetRequest request, CancellationToken ct) =>
        service.CreateAsync(request, ct);

    /// <summary>تعديل: ما لا يُرسل يبقى كما هو، وقائمة القيم المرسلة تحل محل السابقة.</summary>
    [HttpPut("{id:guid}")]
    public Task Update(Guid id, AccountBudgetRequest request, CancellationToken ct) =>
        service.UpdateAsync(id, request, ct);

    [HttpDelete("{id:guid}")]
    public Task Delete(Guid id, CancellationToken ct) =>
        service.DeleteAsync(id, ct);

    /// <summary>استيراد بالرموز. يُستورد ما صح من الأسطر، والرد فيه ما حدث لكل سطر.</summary>
    [HttpPost("import")]
    public Task<IReadOnlyList<BudgetImportResult>> Import(BudgetImportRequest request, CancellationToken ct) =>
        service.ImportAsync(request, ct);

    /// <summary>هل تتجاوز حركة لم تُسجّل بعد الموازنة أو سقف الحساب؟ لا يحفظ شيئاً.</summary>
    [HttpPost("check"), Screen]
    public Task<BudgetCheckResponse> Check(BudgetCheckRequest request, CancellationToken ct) =>
        service.CheckAsync(request, ct);

    /// <summary>فحص فاتورة أو طلبية محفوظة.</summary>
    [HttpGet("check/bills/{billId:guid}"), Screen]
    public Task<BudgetCheckResponse> CheckBill(Guid billId, [FromQuery] bool? includePending, CancellationToken ct) =>
        service.CheckBillAsync(billId, includePending ?? false, ct);

    /// <summary>فحص قيد محفوظ، مرحّلاً كان أو غير مرحّل.</summary>
    [HttpGet("check/entries/{entryId:guid}"), Screen]
    public Task<BudgetCheckResponse> CheckEntry(Guid entryId, [FromQuery] bool? includePending, CancellationToken ct) =>
        service.CheckEntryAsync(entryId, includePending ?? false, ct);

    /// <summary>مراكز الكلفة بالترتيب المحفوظ لعرض الموازنات.</summary>
    [HttpGet("cost-centers")]
    public Task<IReadOnlyList<BudgetCostCenter>> GetCostCenterOrder(CancellationToken ct) =>
        service.GetCostCenterOrderAsync(ct);

    /// <summary>القائمة المرسلة تحل محل الترتيب السابق كله.</summary>
    [HttpPut("cost-centers")]
    public Task SetCostCenterOrder(IReadOnlyList<Guid> costCenterIds, CancellationToken ct) =>
        service.SetCostCenterOrderAsync(costCenterIds, ct);
}
