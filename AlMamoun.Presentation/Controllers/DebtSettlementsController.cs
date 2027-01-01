using AlMamoun.Contracts.DTOs.Payments;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>ربط الدفعات بالديون: ما سُدّد من كل فاتورة وما بقي.</summary>
[ApiController, Screen(PermissionSubject.DebtSettlements)]
[Route("api/debt-settlements")]
public sealed class DebtSettlementsController(IDebtSettlementService service) : ControllerBase
{
    /// <summary>ديون الحساب أو دفعاته، وما بقي من كل منها، الأقدم أولاً.</summary>
    [HttpGet("lines")]
    public Task<IReadOnlyList<DebtLineResponse>> GetLines([FromQuery] DebtLineFilter filter, CancellationToken ct) =>
        service.GetLinesAsync(filter, ct);

    /// <summary>ما رُبط بسطر، ديناً كان أو دفعة.</summary>
    [HttpGet("lines/{lineId:guid}")]
    public Task<IReadOnlyList<SettlementResponse>> GetByLine(Guid lineId, CancellationToken ct) =>
        service.GetByLineAsync(lineId, ct);

    /// <summary>دفعات فاتورة وما بقي منها.</summary>
    [HttpGet("bills/{billId:guid}")]
    public Task<BillPaymentsResponse> GetByBill(Guid billId, CancellationToken ct) =>
        service.GetByBillAsync(billId, ct);

    /// <summary>يربط دفعة بدين. تعيد معرّف الربط.</summary>
    [HttpPost]
    public Task<Guid> Create(SettlementRequest request, CancellationToken ct) =>
        service.CreateAsync(request, ct);

    /// <summary>يربط آلياً: أقدم دين بأقدم دفعة، لكل حساب وحده.</summary>
    [HttpPost("auto")]
    public Task<AutoSettlementResult> SettleAutomatically(AutoSettlementRequest request, CancellationToken ct) =>
        service.SettleAutomaticallyAsync(request, ct);

    /// <summary>يفك ربطاً واحداً. القيدان لا يتغيران.</summary>
    [HttpDelete("{id:guid}")]
    public Task Delete(Guid id, CancellationToken ct) =>
        service.DeleteAsync(id, ct);

    /// <summary>يفك ربط الفاتورة بكل المستندات الأخرى. تعيد عدد ما فُك.</summary>
    [HttpDelete("bills/{billId:guid}")]
    public Task<int> DeleteByBill(Guid billId, CancellationToken ct) =>
        service.DeleteByBillAsync(billId, ct);

    /// <summary>يفك ربط كل أسطر الحساب في جهة واحدة، دون ما تحته. تعيد عدد ما فُك.</summary>
    /// <param name="isDebit">true للأسطر المدينة، و false للدائنة.</param>
    /// <param name="costCenterId">المركز وما تحته.</param>
    [HttpDelete("accounts/{accountId:guid}")]
    public Task<int> DeleteByAccount(Guid accountId, [BindRequired] bool isDebit, Guid? costCenterId = null, CancellationToken ct = default) =>
        service.DeleteByAccountAsync(accountId, isDebit, costCenterId, ct);
}
