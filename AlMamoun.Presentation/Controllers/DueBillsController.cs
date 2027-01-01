using AlMamoun.Contracts.Common;
using AlMamoun.Contracts.DTOs.Payments;
using AlMamoun.Contracts.Interfaces;
using AlMamoun.Kernel.Enums;
using AlMamoun.Presentation.Security;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc;

namespace AlMamoun.Presentation.Controllers;

/// <summary>استحقاق الفواتير الآجلة وتنبيهاتها.</summary>
[ApiController, Screen(PermissionSubject.PaymentTerms)]
[Route("api/due-bills")]
public sealed class DueBillsController(IDueBillService service) : ControllerBase
{
    /// <summary>الفواتير الآجلة واستحقاقاتها وما بقي منها، الأقرب استحقاقاً أولاً.</summary>
    [HttpGet]
    public Task<IReadOnlyList<DueBillRow>> GetList([FromQuery] DueBillFilter filter, CancellationToken ct) =>
        service.GetListAsync(filter, ct);

    /// <summary>مجاميع القائمة نفسها حسب الزبون أو التاريخ أو مركز الكلفة أو المندوب أو البائع.</summary>
    [HttpGet("summary")]
    public Task<IReadOnlyList<DueBillGroup>> GetSummary([FromQuery] DueBillFilter filter, [BindRequired] DueBillGrouping groupBy, CancellationToken ct) =>
        service.GetSummaryAsync(filter, groupBy, ct);

    /// <summary>الفواتير التي حل موعد التنبيه إليها، من الأنماط المفعّل تنبيهها.</summary>
    [HttpGet("alerts")]
    public Task<IReadOnlyList<DueBillRow>> GetAlerts(CancellationToken ct) =>
        service.GetAlertsAsync(ct);

    /// <summary>إعداد التنبيه للأنماط التي تستعمل شروط الدفع.</summary>
    [HttpGet("alerts/settings")]
    public Task<IReadOnlyList<DueAlertResponse>> GetAlertSettings([FromQuery] bool? ofOrders, CancellationToken ct) =>
        service.GetAlertSettingsAsync(ofOrders ?? false, ct);

    /// <summary>تعديل: الحقل الذي لا يُرسل يبقى كما هو.</summary>
    [HttpPut("alerts/settings/{billTypeId:guid}")]
    public Task SetAlert(Guid billTypeId, DueAlertRequest request, CancellationToken ct) =>
        service.SetAlertAsync(billTypeId, request, ct);

    /// <summary>إضافة استحقاق افتتاحي مع قيده. تعيد معرّف القيد ورقمه.</summary>
    [HttpPost("opening")]
    public Task<SaveResult> CreateOpening(OpeningDueRequest request, CancellationToken ct) =>
        service.CreateOpeningAsync(request, ct);

    /// <summary>استبدال استحقاق افتتاحي وقيده. رقم القيد ودفعاته تبقى، ومعرّفه يتغير.</summary>
    [HttpPut("opening/{id:guid}")]
    public Task<SaveResult> UpdateOpening(Guid id, OpeningDueRequest request, CancellationToken ct) =>
        service.UpdateOpeningAsync(id, request, ct);

    /// <summary>حذف استحقاق افتتاحي مع قيده.</summary>
    [HttpDelete("opening/{id:guid}")]
    public Task DeleteOpening(Guid id, CancellationToken ct) =>
        service.DeleteOpeningAsync(id, ct);
}
